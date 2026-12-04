param(
    [string]$ProjectRoot = "."
)

$ErrorActionPreference = "Stop"
Set-Location $ProjectRoot

Write-Host "== Crafting System preflight checks ==" -ForegroundColor Cyan

Write-Host "[1/4] Build (Release)..." -ForegroundColor Yellow
dotnet build "CraftingSystem.csproj" -c Release | Out-Host
if ($LASTEXITCODE -ne 0) { throw "Build failed with exit code $LASTEXITCODE." }

Write-Host "[2/4] Validate ModConfig/CustomEnchants.json..." -ForegroundColor Yellow
Get-Content "ModConfig/CustomEnchants.json" -Raw | ConvertFrom-Json | Out-Null

Write-Host "[3/4] Validate ModConfig/Localization.json..." -ForegroundColor Yellow
Get-Content "ModConfig/Localization.json" -Raw -Encoding UTF8 | ConvertFrom-Json | Out-Null

Write-Host "[4/4] Validate JSON formulas..." -ForegroundColor Yellow
python validate_enchantment_formulas.py
if ($LASTEXITCODE -ne 0) { throw "Formula validation failed with exit code $LASTEXITCODE." }

Write-Host "Preflight checks: PASS" -ForegroundColor Green
