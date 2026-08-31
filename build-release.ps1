# PowerShell script to build and package MostaqlJobHunter Windows Service Release

$ErrorActionPreference = "Stop"

Write-Host "========================================" -ForegroundColor Cyan
Write-Host " Building MostaqlJobHunter Release..." -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan

$rootDir = $PSScriptRoot
$projectDir = Join-Path $rootDir "MostaqlJobHunter"
$publishDir = Join-Path $rootDir "publish"
$releaseDir = Join-Path $rootDir "release"
$issPath = Join-Path $rootDir "innosetup\setup.iss"

# 1. Clean previous publish & release folders if exist
if (Test-Path $publishDir) {
    Write-Host "Cleaning publish directory: $publishDir" -ForegroundColor Yellow
    Remove-Item -Path $publishDir -Recurse -Force
}
if (-not (Test-Path $releaseDir)) {
    New-Item -ItemType Directory -Path $releaseDir | Out-Null
}

# 2. Publish .NET 10 project as self-contained win-x64
Write-Host "Publishing .NET project (Release, win-x64, self-contained)..." -ForegroundColor Green
dotnet publish "$projectDir\MostaqlJobHunter.csproj" `
    -c Release `
    -r win-x64 `
    --self-contained true `
    -p:PublishSingleFile=false `
    -o "$publishDir"

if ($LASTEXITCODE -ne 0) {
    Write-Error "dotnet publish failed!"
    exit 1
}

# 3. Locate Inno Setup Compiler (ISCC)
$isccPath = $null
$possiblePaths = @(
    "C:\Program Files (x86)\Inno Setup 6\ISCC.exe",
    "C:\Program Files\Inno Setup 6\ISCC.exe",
    (Get-Command iscc -ErrorAction SilentlyContinue | Select-Object -ExpandProperty Source)
)

foreach ($path in $possiblePaths) {
    if ($path -and (Test-Path $path)) {
        $isccPath = $path
        break
    }
}

if (-not $isccPath) {
    Write-Error "Inno Setup Compiler (ISCC.exe) was not found. Please install Inno Setup 6."
    exit 1
}

Write-Host "Using Inno Setup Compiler: $isccPath" -ForegroundColor Green

# 4. Compile Installer
Write-Host "Compiling Inno Setup Installer..." -ForegroundColor Green
& "$isccPath" "$issPath"

if ($LASTEXITCODE -ne 0) {
    Write-Error "Inno Setup compilation failed!"
    exit 1
}

Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host " Build & Release Complete Successfully!" -ForegroundColor Cyan
$setupExe = Join-Path $releaseDir "MostaqlJobHunterSetup.exe"
if (Test-Path $setupExe) {
    $sizeMB = [math]::Round(((Get-Item $setupExe).Length / 1MB), 2)
    Write-Host " Installer Output: $setupExe ($sizeMB MB)" -ForegroundColor Green
}
Write-Host "========================================" -ForegroundColor Cyan
