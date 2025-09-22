# Ensure script stops on errors
$ErrorActionPreference = "Stop"

Write-Host "===== Starting Project Setup =====" -ForegroundColor Cyan

# 1. Check if .NET 8 SDK is installed
$dotnetVersion = & dotnet --version 2>$null

if (!$dotnetVersion) {
    Write-Host ".NET SDK not found. Please install .NET 8 from https://dotnet.microsoft.com/en-us/download/dotnet/8.0" -ForegroundColor Red
    exit
} else {
    Write-Host ".NET SDK detected: $dotnetVersion" -ForegroundColor Green
}

# 2. Restore NuGet packages
Write-Host "Restoring NuGet packages..." -ForegroundColor Cyan
dotnet restore

# 3. Install EF Core tools globally (if not installed)
$efInstalled = & dotnet tool list -g | Select-String "dotnet-ef"
if (!$efInstalled) {
    Write-Host "Installing EF Core CLI tools globally..." -ForegroundColor Cyan
    dotnet tool install --global dotnet-ef
} else {
    Write-Host "EF Core CLI tools already installed." -ForegroundColor Green
}

# 4. Update all NuGet packages defined in .csproj
Write-Host "Ensuring all project packages are installed..." -ForegroundColor Cyan
dotnet restore

# 5. Optional: Apply EF Core migrations (if any)
# Uncomment the next line if your project has migrations
# dotnet ef database update

Write-Host "===== Setup Completed Successfully! =====" -ForegroundColor Green
Write-Host "You can now run the project using 'dotnet run'" -ForegroundColor Yellow
