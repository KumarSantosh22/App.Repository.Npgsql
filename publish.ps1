param(
    [string]$ProjectPath = ".\App.Repository.Npgsql.csproj",
    [string]$OutputDir   = ".\nupkgs",
    [string]$Source      = "https://api.nuget.org/v3/index.json",
    [string]$ApiKey      = $env:NUGET_API_KEY
)

$ErrorActionPreference = "Stop"

if ([string]::IsNullOrWhiteSpace($ApiKey)) {
    Write-Error "NuGet API key not provided. Pass -ApiKey or set the NUGET_API_KEY environment variable."
    exit 1
}

# 1. Clean previous package output so stale versions aren't pushed
if (Test-Path $OutputDir) {
    Remove-Item "$OutputDir\*.nupkg" -Force -ErrorAction SilentlyContinue
    Remove-Item "$OutputDir\*.snupkg" -Force -ErrorAction SilentlyContinue
}

# 2. Build and pack in Release mode
Write-Host "Packing $ProjectPath..." -ForegroundColor Cyan
dotnet pack $ProjectPath -c Release -o $OutputDir
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

# 3. Push the generated .nupkg (and .snupkg if present)
$packages = Get-ChildItem -Path $OutputDir -Filter "*.nupkg"
if ($packages.Count -eq 0) {
    Write-Error "No .nupkg files found in $OutputDir."
    exit 1
}

foreach ($pkg in $packages) {
    Write-Host "Pushing $($pkg.Name)..." -ForegroundColor Cyan
    dotnet nuget push $pkg.FullName `
        --api-key $ApiKey `
        --source $Source `
        --skip-duplicate

    if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
}

Write-Host "Done! Package published successfully." -ForegroundColor Green