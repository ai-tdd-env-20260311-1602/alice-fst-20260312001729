# Private Build Script
Write-Host "Starting private build..." -ForegroundColor Cyan

# Restore packages
Write-Host "Restoring packages..." -ForegroundColor Yellow
dotnet restore Connect4.sln
if ($LASTEXITCODE -ne 0) {
    Write-Host "Restore failed!" -ForegroundColor Red
    exit 1
}

# Build solution
Write-Host "Building solution..." -ForegroundColor Yellow
dotnet build Connect4.sln --no-restore
if ($LASTEXITCODE -ne 0) {
    Write-Host "Build failed!" -ForegroundColor Red
    exit 1
}

# Run tests
Write-Host "Running tests..." -ForegroundColor Yellow
dotnet test Connect4.sln --no-build --verbosity normal
if ($LASTEXITCODE -ne 0) {
    Write-Host "Tests failed!" -ForegroundColor Red
    exit 1
}

Write-Host "Private build completed successfully!" -ForegroundColor Green
