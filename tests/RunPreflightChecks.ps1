param(
    [string]$ProjectRoot = ".",
    [string]$ModInstallPath,
    [switch]$BuildOnly
)

$ErrorActionPreference = "Stop"
Set-Location $ProjectRoot

Write-Host "== Crafting System preflight checks ==" -ForegroundColor Cyan

Write-Host "[1/6] Build (Release)..." -ForegroundColor Yellow
$buildArguments = @("build", "CraftingSystem.csproj", "-c", "Release")
if ($ModInstallPath) { $buildArguments += "-p:ModInstallPath=$ModInstallPath" }
dotnet @buildArguments | Out-Host
if ($LASTEXITCODE -ne 0) { throw "Build failed with exit code $LASTEXITCODE." }
if ($BuildOnly) { return }

Write-Host "[2/6] Validate enchantment and quiver pricing JSON..." -ForegroundColor Yellow
Get-Content "ModConfig/CustomEnchants.json" -Raw | ConvertFrom-Json | Out-Null
$quiverPricingData = Get-Content "ModConfig/QuiverPricing.json" -Raw -Encoding UTF8 | ConvertFrom-Json

Write-Host "[3/6] Validate ModConfig/Localization.json..." -ForegroundColor Yellow
Get-Content "ModConfig/Localization.json" -Raw -Encoding UTF8 | ConvertFrom-Json | Out-Null

Write-Host "[4/6] Validate JSON formulas..." -ForegroundColor Yellow
python validate_enchantment_formulas.py
if ($LASTEXITCODE -ne 0) { throw "Formula validation failed with exit code $LASTEXITCODE." }

Write-Host "[5/6] Run the formula validator regression test..." -ForegroundColor Yellow
python tests/test_validate_enchantment_formulas.py
if ($LASTEXITCODE -ne 0) { throw "Formula validator regression test failed with exit code $LASTEXITCODE." }

Write-Host "[6/6] Check quiver quotes and saved orders outside the game..." -ForegroundColor Yellow
$quiverBuildProperties = dotnet msbuild "CraftingSystem.csproj" -p:Configuration=Release -getProperty:WrathPath,TargetPath | Out-String
if ($LASTEXITCODE -ne 0) { throw "Could not resolve the paths for the quiver checks." }
$quiverBuildPaths = ($quiverBuildProperties | ConvertFrom-Json).Properties
$quiverConfigPath = (Resolve-Path -LiteralPath 'ModConfig').Path
$quiverAssemblyPath = $quiverBuildPaths.TargetPath
if ($ModInstallPath) {
    $quiverConfigPath = (Resolve-Path -LiteralPath $ModInstallPath).Path
    $quiverAssemblyPath = Join-Path $quiverConfigPath 'CraftingSystem.dll'
}
# Run the checks in a fresh process so reruns load the DLL from the current build.
$quiverCheck = Start-Job -ArgumentList $quiverBuildPaths, $quiverAssemblyPath, $quiverConfigPath, $quiverPricingData -ScriptBlock {
    param($quiverBuildPaths, $quiverAssemblyPath, $quiverConfigPath, $quiverPricingData)
    $ErrorActionPreference = 'Stop'
    $quiverManaged = $quiverBuildPaths.WrathPath
    foreach ($quiverUnityModule in Get-ChildItem -LiteralPath $quiverManaged -Filter 'UnityEngine*.dll') {
        [void][Reflection.Assembly]::Load([IO.File]::ReadAllBytes($quiverUnityModule.FullName))
    }
    foreach ($quiverAssembly in @('Newtonsoft.Json.dll', 'UnityModManager/UnityModManager.dll', 'Owlcat.Runtime.Core.dll',
            'Owlcat.Runtime.Validation.dll', 'Owlcat.Runtime.Visual.dll', 'Owlcat.SharedTypes.dll',
            'Assembly-CSharp-firstpass.dll', 'Assembly-CSharp.dll')) {
        [void][Reflection.Assembly]::Load([IO.File]::ReadAllBytes((Join-Path $quiverManaged $quiverAssembly)))
    }
    [void][Reflection.Assembly]::Load([IO.File]::ReadAllBytes($quiverAssemblyPath))

    $quiverStatic = [Reflection.BindingFlags]'NonPublic,Static'
    $quiverInstance = [Reflection.BindingFlags]'NonPublic,Instance'
    [CraftingSystem.CraftingSettings]::Instance = [CraftingSystem.CraftingSettings]::new()
    [CraftingSystem.QuiverPricing].GetMethod('Load', $quiverStatic).Invoke($null, @($quiverConfigPath))
    $quiverTestRecipes = [CraftingSystem.QuiverRecipe[]]@(
        foreach ($quiverEffect in $quiverPricingData.Effects.PSObject.Properties.Name) {
            $quiverPrice = [CraftingSystem.QuiverPricing]::GetEffect($quiverEffect)
            [CraftingSystem.QuiverRecipe]::new($quiverEffect, '', '', $quiverPrice.UnitPrice, $quiverPrice.MaxCapacity,
                $null, $null, $null, $quiverPrice.DifficultyClass, [Kingmaker.Blueprints.BlueprintGuid]::Empty, 'Mod', $null, $null, $false)
        }
        foreach ($quiverLevel in $quiverPricingData.Spells.Levels.Level) {
            $quiverPrice = [CraftingSystem.QuiverPricing]::GetSpell($quiverLevel, 'Major', 'Area', 'InstantOrRound', 'Limited', $true, $true, $true, $null)
            [CraftingSystem.QuiverRecipe]::new("spell-$quiverLevel", '', '', $quiverPrice.UnitPrice, $quiverPrice.MaxCapacity,
                $null, $quiverLevel, $quiverPrice.CasterLevel, $quiverPrice.DifficultyClass, [Kingmaker.Blueprints.BlueprintGuid]::Empty,
                $null, ($quiverLevel -ne 0), $true, ($quiverLevel -eq 1))
        }
    )
    [CraftingSystem.QuiverCrafting]::RegisterCatalog([Func[System.Collections.Generic.IEnumerable[CraftingSystem.QuiverRecipe]]] { return ,$quiverTestRecipes })

    $quiverCatalog = [CraftingSystem.QuiverCrafting]::GetRecipes()
    $quiverWeapon = $quiverCatalog | Where-Object Id -eq 'ColdIron'
    $quiverSupport = $quiverCatalog | Where-Object Id -eq 'spell-0'
    $quiverAffinity = $quiverCatalog | Where-Object Id -eq 'spell-1'
    $quiverMixed = $quiverCatalog | Where-Object Id -eq 'spell-2'
    $quiverUnknown = [CraftingSystem.QuiverRecipe]::new('missing-spell', '', '', 1, 50, $null, 1, $null, $null,
        [Kingmaker.Blueprints.BlueprintGuid]::Empty, $null, $null, $null, $false)
    if ($quiverWeapon.CanTargetEnemies -ne $true -or $quiverWeapon.CanTargetAllies -ne $false -or $quiverWeapon.EnemyRequiresNegativeAffinity -or
        $quiverSupport.CanTargetEnemies -ne $false -or $quiverSupport.CanTargetAllies -ne $true -or $quiverSupport.EnemyRequiresNegativeAffinity -or
        $quiverAffinity.CanTargetEnemies -ne $true -or $quiverAffinity.CanTargetAllies -ne $true -or !$quiverAffinity.EnemyRequiresNegativeAffinity -or
        $quiverMixed.CanTargetEnemies -ne $true -or $quiverMixed.CanTargetAllies -ne $true -or $quiverMixed.EnemyRequiresNegativeAffinity -or
        $null -ne $quiverUnknown.CanTargetEnemies -or $null -ne $quiverUnknown.CanTargetAllies -or $quiverUnknown.EnemyRequiresNegativeAffinity) {
        throw 'Quiver targeting metadata was lost or inferred for an unavailable spell recipe.'
    }

    $quiverRestMultiplier = if ($null -ne $quiverPricingData.RestQuotaMultiplier) {
        $quiverPricingData.RestQuotaMultiplier
    } else { $quiverPricingData.RestRefillMultiplier }
    foreach ($quiverRecipe in $quiverTestRecipes) {
        $quiverBasePrice = $quiverPricingData.BasePrice + 50 * $quiverPricingData.CapacityPrice + 50 * $quiverRecipe.UnitPrice
        foreach ($quiverRefill in @($false, $true)) {
            $quiverQuote = [CraftingSystem.QuiverCrafting]::QuoteCreation($quiverRecipe.Id, 50, $quiverRefill)
            $quiverExpectedPrice = $quiverBasePrice + [int]$quiverRefill * 50 * $quiverRecipe.UnitPrice * $quiverRestMultiplier
            if ($quiverRecipe.MaxCapacity -ne 50 -or !$quiverQuote.IsValid -or $quiverQuote.Quantity -ne 50 -or $quiverQuote.Price -ne $quiverExpectedPrice) {
                throw "Invalid full quiver quote for recipe $($quiverRecipe.Id)."
            }
        }
        if ([CraftingSystem.QuiverCrafting]::QuoteCreation($quiverRecipe.Id, 51, $false).ErrorKey -ne 'd9_err_limits') {
            throw "Quiver capacity limit was bypassed for recipe $($quiverRecipe.Id)."
        }
    }

    $quiverLegacyJson = '{"GoldPaid":129,"Quiver":{"RecipeId":"ColdIron","Capacity":20,"RestQuota":2,"Quantity":7,"FixedPrice":108,"UnitPrice":3,"Multiplier":1}}'
    $quiverLegacy = [Newtonsoft.Json.JsonConvert]::DeserializeObject($quiverLegacyJson, [CraftingSystem.CraftingProject])
    # Use the production delivery initializer without starting Unity or constructing a game entity.
    $quiverItem = [Runtime.Serialization.FormatterServices]::GetUninitializedObject([Kingmaker.Items.ItemEntityUsable])
    $quiverPart = [CraftingSystem.QuiverItemPart]::new()
    $quiverInitialize = [CraftingSystem.QuiverWork].GetMethod('InitializeItem', $quiverInstance)
    $quiverApplyService = [CraftingSystem.QuiverWork].GetMethod('ApplyService', $quiverInstance)
    $quiverRest = [CraftingSystem.QuiverItemPart].GetMethod('RefillAfterRest', $quiverInstance)
    $quiverStateConstructor = [CraftingSystem.QuiverState].GetConstructors($quiverInstance)[0]
    $quiverQuoteMethod = [CraftingSystem.QuiverCrafting].GetMethod('Quote', $quiverStatic)
    $quiverWorkProperty = [CraftingSystem.QuiverQuote].GetProperty('Work', $quiverInstance)
    $quiverLegacyRecipe = ($quiverTestRecipes | Where-Object Id -eq 'ColdIron').PSObject.BaseObject
    $quiverFireRecipe = ($quiverTestRecipes | Where-Object Id -eq 'Fire').PSObject.BaseObject

    function Get-TestQuiverServiceQuote($recipe, [int]$capacity, [bool]$restRefill, [int]$quantity, [bool]$fill = $false) {
        $state = $quiverStateConstructor.Invoke(@($quiverItem, $quiverPart))
        return $quiverQuoteMethod.Invoke($null, @($recipe.PSObject.BaseObject, $quiverItem, $state, $capacity, $restRefill, $quantity, $fill))
    }

    function Invoke-TestQuiverService($quote) {
        if (!$quote.IsValid) { throw "Invalid quiver service: $($quote.ErrorKey)." }
        $work = $quiverWorkProperty.GetValue($quote.PSObject.BaseObject)
        $savedWork = [Newtonsoft.Json.JsonConvert]::SerializeObject($work)
        $restoredWork = [Newtonsoft.Json.JsonConvert]::DeserializeObject($savedWork, [CraftingSystem.QuiverWork])
        return $quiverApplyService.Invoke($restoredWork, @($quiverItem, $quiverPart, $quote.Price))
    }

    $quiverSavedItemJson = '{"RecipeId":"ColdIron","Capacity":50,"RestQuota":20}'
    $quiverSavedPart = [Newtonsoft.Json.JsonConvert]::DeserializeObject($quiverSavedItemJson, [CraftingSystem.QuiverItemPart])
    $quiverItem.Charges = 3
    $quiverRest.Invoke($quiverSavedPart, @($quiverItem))
    $quiverSavedState = $quiverStateConstructor.Invoke(@($quiverItem, $quiverSavedPart))
    if ($quiverSavedState.Charges -ne 3 -or $quiverSavedState.Capacity -ne 50 -or $quiverSavedState.RestRefill -or
        $quiverSavedState.LegacyRestCreditSlots -ne 20) {
        throw "A quiver loaded from an old save did not preserve its stock or legacy credit."
    }

    $quiverInitialize.Invoke($quiverLegacy.Quiver, @($quiverItem, $quiverPart))
    $quiverRest.Invoke($quiverPart, @($quiverItem))
    $quiverLegacyState = $quiverStateConstructor.Invoke(@($quiverItem, $quiverPart))
    if ($quiverItem.Charges -ne 7 -or $quiverLegacyState.Capacity -ne 20 -or $quiverLegacyState.RestRefill -or
        $quiverLegacyState.LegacyRestCreditSlots -ne 2 -or $quiverLegacy.GoldPaid -ne 129) {
        throw "Delivery changed the stock or terms of a paid quiver order."
    }

    $quiverLegacyLot = Get-TestQuiverServiceQuote $quiverLegacyRecipe 20 $false 1
    if ($quiverLegacyLot.Price -ne $quiverLegacyRecipe.UnitPrice -or (Invoke-TestQuiverService $quiverLegacyLot) -ne 0) {
        throw "Legacy credit changed the price of an ordinary lot."
    }
    $quiverCreditQuote = Get-TestQuiverServiceQuote $quiverLegacyRecipe 20 $true 0
    if ($quiverCreditQuote.Price -ne 18 * $quiverRestMultiplier * $quiverLegacyRecipe.UnitPrice -or
        (Invoke-TestQuiverService $quiverCreditQuote) -ne 0 -or $quiverItem.Charges -ne 8) {
        throw "Legacy credit or stock was mishandled when purchasing rest refills."
    }
    $quiverRest.Invoke($quiverPart, @($quiverItem))
    if ($quiverItem.Charges -ne 20 -or $quiverStateConstructor.Invoke(@($quiverItem, $quiverPart)).LegacyRestCreditSlots -ne 0) {
        throw "Purchased rest refill did not fill the quiver or clear the credit."
    }

    $quiverInitialize.Invoke($quiverLegacy.Quiver, @($quiverItem, $quiverPart))
    $quiverCombined = Get-TestQuiverServiceQuote $quiverLegacyRecipe 30 $true 0
    if ($quiverCombined.Price -ne (10 * $quiverPricingData.CapacityPrice + 28 * $quiverRestMultiplier * $quiverLegacyRecipe.UnitPrice) -or
        (Invoke-TestQuiverService $quiverCombined) -ne 0 -or $quiverItem.Charges -ne 7 -or $quiverPart.Capacity -ne 30) {
        throw "A combined rest refill purchase and extension did not use the legacy credit exactly once."
    }
    $quiverRest.Invoke($quiverPart, @($quiverItem))
    if ($quiverItem.Charges -ne 30) { throw "The combined purchase did not unlock the full capacity at rest." }

    $quiverLegacyServiceJson = '{"GoldPaid":83,"Quiver":{"RecipeId":"ColdIron","Capacity":30,"RestQuota":4,"Quantity":5,"FixedPrice":68,"UnitPrice":3,"Multiplier":1}}'
    $quiverLegacyService = [Newtonsoft.Json.JsonConvert]::DeserializeObject($quiverLegacyServiceJson, [CraftingSystem.CraftingProject])
    $quiverInitialize.Invoke($quiverLegacy.Quiver, @($quiverItem, $quiverPart))
    $quiverLegacyRefund = $quiverApplyService.Invoke($quiverLegacyService.Quiver, @($quiverItem, $quiverPart, $quiverLegacyService.GoldPaid))
    $quiverRest.Invoke($quiverPart, @($quiverItem))
    $quiverLegacyState = $quiverStateConstructor.Invoke(@($quiverItem, $quiverPart))
    if ($quiverLegacyRefund -ne 0 -or $quiverItem.Charges -ne 12 -or $quiverLegacyState.Capacity -ne 30 -or
        $quiverLegacyState.RestRefill -or $quiverLegacyState.LegacyRestCreditSlots -ne 4) {
        throw "Delivery changed the terms of a paid legacy service."
    }

    $quiverLegacyFull = [Newtonsoft.Json.JsonConvert]::DeserializeObject('{"Capacity":20,"RestQuota":20,"Quantity":7}', [CraftingSystem.QuiverWork])
    $quiverInitialize.Invoke($quiverLegacyFull, @($quiverItem, $quiverPart))
    $quiverLegacyState = $quiverStateConstructor.Invoke(@($quiverItem, $quiverPart))
    if (!$quiverLegacyState.RestRefill -or $quiverLegacyState.LegacyRestCreditSlots -ne 0 -or $quiverItem.Charges -ne 7) {
        throw "A legacy full quota must become rechargeable immediately while preserving the stock."
    }
    $quiverRest.Invoke($quiverPart, @($quiverItem))
    if ($quiverItem.Charges -ne 20) { throw "A legacy full quota did not refill at rest." }

    $quiverStart = [CraftingSystem.QuiverCrafting]::QuoteCreation('Fire', 20, $false)
    $quiverInitialize.Invoke($quiverWorkProperty.GetValue($quiverStart), @($quiverItem, $quiverPart))
    $quiverRight = Get-TestQuiverServiceQuote $quiverFireRecipe 20 $true 0
    [void](Invoke-TestQuiverService $quiverRight)
    $quiverExtension = Get-TestQuiverServiceQuote $quiverFireRecipe 50 $true 0
    $quiverOverLimit = Get-TestQuiverServiceQuote $quiverFireRecipe 51 $true 0
    $quiverDisable = Get-TestQuiverServiceQuote $quiverFireRecipe 20 $false 0
    if ($quiverExtension.Price -ne 30 * ($quiverPricingData.CapacityPrice + $quiverRestMultiplier * $quiverFireRecipe.UnitPrice) -or
        $quiverExtension.Quantity -ne 0 -or $quiverOverLimit.ErrorKey -ne 'd9_err_limits' -or $quiverDisable.ErrorKey -ne 'd9_err_limits') {
        throw "Invalid recharge extension or limits."
    }
    [void](Invoke-TestQuiverService $quiverExtension)
    if ($quiverItem.Charges -ne 20 -or $quiverPart.Capacity -ne 50) { throw "An extension filled its additional places." }
    $quiverLot = Get-TestQuiverServiceQuote $quiverFireRecipe 50 $true 0 $true
    $quiverFull = [CraftingSystem.QuiverCrafting]::QuoteCreation('Fire', 50, $true)
    if ($quiverLot.Quantity -ne 30 -or $quiverLot.Price -ne 30 * $quiverFireRecipe.UnitPrice -or
        $quiverFull.Price -ne ($quiverStart.Price + $quiverRight.Price + $quiverExtension.Price + $quiverLot.Price)) {
        throw "Split purchases do not match the direct purchase or changed the ordinary lot price."
    }
    $quiverRest.Invoke($quiverPart, @($quiverItem))
    if ($quiverItem.Charges -ne 50 -or (Invoke-TestQuiverService $quiverLot) -ne $quiverLot.Price) {
        throw "A full rest refill did not cover newly added places or refund an already filled lot."
    }

    $quiverNewQuote = [CraftingSystem.QuiverCrafting]::QuoteCreation('ColdIron', 50, $false)
    $quiverNewWork = [CraftingSystem.QuiverQuote].GetProperty('Work', $quiverInstance).GetValue($quiverNewQuote)
    $quiverInitialize.Invoke($quiverNewWork, @($quiverItem, $quiverPart))
    if ($quiverItem.Charges -ne 50 -or $quiverPart.Capacity -ne 50) { throw "A new quiver was not delivered full." }
    if ([CraftingSystem.QuiverCrafting]::QuoteCreation('ColdIron', 1, $true).Quantity -ne 1 -or
        [CraftingSystem.QuiverCrafting]::QuoteCreation('ColdIron', 0, $false).ErrorKey -ne 'd9_err_limits') {
        throw "Invalid minimum quiver capacity."
    }

    # Check the agreed JSON key in isolation, regardless of which spelling the package carries.
    $quiverContractPath = [IO.Path]::Combine([IO.Path]::GetTempPath(), 'wotr-d9-pricing-' + [guid]::NewGuid().ToString('N'))
    [void][IO.Directory]::CreateDirectory($quiverContractPath)
    $quiverContractFile = Join-Path $quiverContractPath 'QuiverPricing.json'
    try {
        $quiverContract = [Newtonsoft.Json.Linq.JObject]::Parse([IO.File]::ReadAllText((Join-Path $quiverConfigPath 'QuiverPricing.json')))
        [void]$quiverContract.Remove('RestRefillMultiplier')
        $quiverContract['RestQuotaMultiplier'] = [Newtonsoft.Json.Linq.JValue]::new([long]8)
        [IO.File]::WriteAllText($quiverContractFile, $quiverContract.ToString())
        [CraftingSystem.QuiverPricing].GetMethod('Load', $quiverStatic).Invoke($null, @($quiverContractPath))
        $quiverContractEffect = [CraftingSystem.QuiverPricing]::GetEffect('ColdIron')
        $quiverContractSpell = [CraftingSystem.QuiverPricing]::GetSpell(1, 'Major', 'Area', 'InstantOrRound', 'Limited', $true, $true, $true, $null)
        $quiverContractQuote = [CraftingSystem.QuiverCrafting]::QuoteCreation('ColdIron', 50, $true)
        if ($quiverContractEffect.UnitPrice -ne $quiverLegacyRecipe.UnitPrice -or $quiverContractEffect.MaxCapacity -ne 50 -or
            $quiverContractSpell.UnitPrice -le 0 -or $quiverContractSpell.MaxCapacity -ne 50 -or
            !$quiverContractSpell.CasterLevel -or !$quiverContractSpell.DifficultyClass -or !$quiverContractQuote.IsValid -or
            $quiverContractQuote.Price -ne ($quiverPricingData.BasePrice + 50 * $quiverPricingData.CapacityPrice + 50 * (1 + 8) * $quiverLegacyRecipe.UnitPrice)) {
            throw "The quiver price reader did not honor the RestQuotaMultiplier contract."
        }
    } finally {
        [IO.File]::Delete($quiverContractFile)
        [IO.Directory]::Delete($quiverContractPath)
    }

    Write-Host "Quiver checks: $($quiverTestRecipes.Count) priced recipes, targeting metadata, pricing key, limits, full delivery, rest refill, credit, combined and split purchases, lots and legacy orders passed."
}
Receive-Job -Job $quiverCheck -Wait -AutoRemoveJob
Write-Host "Preflight checks: PASS" -ForegroundColor Green
