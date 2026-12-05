<#
.SYNOPSIS
    Regenerates WOTR-code/, the decompiled C# reference of the game assemblies the mod builds against.

.DESCRIPTION
    Decompiles the game with ilspycmd, whose version is pinned in dotnet-tools.json at the repository
    root (run "dotnet tool restore" once per machine). Output: one folder per assembly, one file per
    type, nested by namespace.

    The output is the game publisher's code. It is a read-only reference for writing patches:
    it is never compiled (WOTR-code\** is excluded in CraftingSystem.csproj) and never committed
    (the folder is listed in .gitignore; the script refuses to run if it is not).

    That .gitignore rule also keeps the reference out of repository-wide searches, while a search
    aimed at the folder itself still works. Do not add a .gitignore inside the output: it would make
    the reference invisible to search tools.

    Run it again after every game update, and before trusting a signature you only remember.

.PARAMETER ManagedPath
    The game's Wrath_Data\Managed folder. Defaults to <WrathPath> from UserConfig.props.

.PARAMETER OutputPath
    Output folder, relative to the repository root. Defaults to WOTR-code.

.EXAMPLE
    .\tests\Decompile-GameReference.ps1
    .\tests\Decompile-GameReference.ps1 -ManagedPath "D:\Steam\steamapps\common\Pathfinder Second Adventure\Wrath_Data\Managed"
#>
param(
    [string]$ManagedPath,
    [string]$OutputPath = "WOTR-code",
    [string[]]$Assemblies = @(
        'Assembly-CSharp', 'Assembly-CSharp-firstpass',
        'Owlcat.Runtime.Core', 'Owlcat.Runtime.UI', 'Owlcat.Runtime.Visual', 'Owlcat.SharedTypes', 'Owlcat.Runtime.Validation',
        'UnityEngine', 'UnityEngine.CoreModule', 'UnityEngine.UI', 'UnityEngine.IMGUIModule', 'UnityEngine.UIModule',
        'UnityEngine.TextRenderingModule', 'UnityEngine.InputLegacyModule', 'Unity.TextMeshPro', 'UniRx'
    )
)

$ErrorActionPreference = "Stop"
$root = Split-Path $PSScriptRoot -Parent
Set-Location $root

Write-Host "== Game reference decompilation ==" -ForegroundColor Cyan

# 1. Locate the game.
if (-not $ManagedPath -and (Test-Path "UserConfig.props")) {
    $match = Select-String -Path "UserConfig.props" -Pattern '<WrathPath>\s*(.*?)\s*</WrathPath>' | Select-Object -First 1
    if ($match) { $ManagedPath = $match.Matches[0].Groups[1].Value }
}
if (-not $ManagedPath) {
    $ManagedPath = "C:\Program Files (x86)\Steam\steamapps\common\Pathfinder Second Adventure\Wrath_Data\Managed"
}
if (-not (Test-Path (Join-Path $ManagedPath "Assembly-CSharp.dll"))) {
    throw "Assembly-CSharp.dll not found in '$ManagedPath'. Pass -ManagedPath <game>\Wrath_Data\Managed."
}
Write-Host "[1/3] Game assemblies: $ManagedPath" -ForegroundColor Yellow

# 2. Guard rails: the decompiled code must stay out of src/ and out of Git.
$outFull = [IO.Path]::GetFullPath((Join-Path $root $OutputPath))
$srcFull = [IO.Path]::GetFullPath((Join-Path $root "src"))
if ($outFull -eq $srcFull -or $outFull.StartsWith($srcFull + [IO.Path]::DirectorySeparatorChar)) {
    throw "OutputPath must not be inside src\."
}
New-Item -ItemType Directory -Force $outFull | Out-Null
$oldEap = $ErrorActionPreference
$ErrorActionPreference = "Continue"
git check-ignore -q -- $OutputPath
$ignored = ($LASTEXITCODE -eq 0)
$ErrorActionPreference = $oldEap
if (-not $ignored) {
    throw "'$OutputPath' is not ignored by Git. Add it to .gitignore before generating decompiled code."
}

# 3. Tool.
$ErrorActionPreference = "Continue"
dotnet tool restore | Out-Host
$restored = ($LASTEXITCODE -eq 0)
$ErrorActionPreference = $oldEap
if (-not $restored) { throw "dotnet tool restore failed: is ilspycmd listed in dotnet-tools.json?" }

Write-Host "[2/3] Decompiling $($Assemblies.Count) assemblies into $OutputPath\ ..." -ForegroundColor Yellow
$results = @()
foreach ($name in $Assemblies) {
    $dll = Join-Path $ManagedPath "$name.dll"
    if (-not (Test-Path $dll)) {
        Write-Host "   $name : assembly not found, skipped" -ForegroundColor DarkYellow
        continue
    }
    $target = Join-Path $outFull $name
    if (Test-Path $target) { Remove-Item $target -Recurse -Force }
    $watch = [Diagnostics.Stopwatch]::StartNew()

    $ErrorActionPreference = "Continue"
    $lines = @(dotnet ilspycmd --disable-updatecheck --ignore-decompilation-errors -p --nested-directories -r $ManagedPath -o $target $dll 2>&1 | ForEach-Object { "$_" })
    $code = $LASTEXITCODE
    $ErrorActionPreference = $oldEap

    $files = @(Get-ChildItem $target -Recurse -File -Filter *.cs -ErrorAction SilentlyContinue)
    $size = ($files | Measure-Object Length -Sum).Sum
    $failures = @($lines | Where-Object { $_ -match "(?i)\berror\b|exception|failed" }).Count
    $results += [pscustomobject]@{
        Assembly = $name; Files = $files.Count; MB = [math]::Round($size / 1MB, 1)
        Seconds = [math]::Round($watch.Elapsed.TotalSeconds, 1); Failures = $failures; Exit = $code
    }
    Write-Host ("   {0,-30} {1,6} files {2,8:N1} MB {3,7:N1} s   failures: {4}" -f $name, $files.Count, ($size / 1MB), $watch.Elapsed.TotalSeconds, $failures)
}

# 4. Summary and local readme.
Write-Host "[3/3] Summary" -ForegroundColor Yellow
$results | Format-Table Assembly, Files, MB, Seconds, Failures, Exit -AutoSize | Out-Host
$total = ($results | Measure-Object MB -Sum).Sum
$gameVersion = (Get-Item (Join-Path $ManagedPath "Assembly-CSharp.dll")).LastWriteTime.ToString("yyyy-MM-dd")
$readme = @(
    "Decompiled C# reference of Pathfinder: Wrath of the Righteous ($gameVersion build).",
    "Read-only working material for the Crafting System mod: look up types, signatures and game mechanics here.",
    "Never compiled (excluded in CraftingSystem.csproj), never committed (ignored by Git). Game publisher's code: do not copy it into src/ and do not redistribute it.",
    "Regenerate after every game update: .\tests\Decompile-GameReference.ps1"
)
Set-Content -Path (Join-Path $outFull "README.txt") -Value $readme -Encoding UTF8
$failed = @($results | Where-Object { $_.Exit -ne 0 }).Count
Write-Host ("Done: {0} assemblies, {1} files, {2:N1} MB in {3}" -f $results.Count, ($results | Measure-Object Files -Sum).Sum, $total, $outFull) -ForegroundColor Green
if ($failed -gt 0) { Write-Host "$failed assembly(ies) reported decompilation errors: the affected code carries the error text." -ForegroundColor Yellow }
