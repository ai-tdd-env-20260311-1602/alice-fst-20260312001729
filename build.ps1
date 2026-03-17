# Private Build Script
Write-Host "Starting private build..." -ForegroundColor Cyan

# Check if files exist
Write-Host "Validating required files exist..." -ForegroundColor Yellow
$files = @("index.html", "tooltip.js", "styles.css")
$missingFiles = @()

foreach ($file in $files) {
    if (-not (Test-Path $file)) {
        $missingFiles += $file
    }
}

if ($missingFiles.Count -gt 0) {
    Write-Host "Missing files: $($missingFiles -join ', ')" -ForegroundColor Red
    exit 1
}

# Validate HTML syntax (basic checks)
Write-Host "Validating HTML..." -ForegroundColor Yellow
$html = Get-Content index.html -Raw
if (-not ($html -match "<!DOCTYPE html")) {
    Write-Host "HTML: Missing DOCTYPE declaration" -ForegroundColor Red
    exit 1
}
if (-not ($html -match '<button[^>]*id="submitBtn"')) {
    Write-Host "HTML: Missing submit button with id 'submitBtn'" -ForegroundColor Red
    exit 1
}
if (-not ($html -match 'aria-describedby="submitTooltip"')) {
    Write-Host "HTML: Missing aria-describedby attribute on submit button" -ForegroundColor Red
    exit 1
}
if (-not ($html -match '<div[^>]*id="submitTooltip"[^>]*class="tooltip"')) {
    Write-Host "HTML: Missing tooltip div with id 'submitTooltip'" -ForegroundColor Red
    exit 1
}
if (-not ($html -match "Click to submit your changes")) {
    Write-Host "HTML: Missing tooltip text 'Click to submit your changes'" -ForegroundColor Red
    exit 1
}
Write-Host "HTML validation passed" -ForegroundColor Green

# Validate JavaScript
Write-Host "Validating JavaScript..." -ForegroundColor Yellow
$js = Get-Content tooltip.js -Raw
if (-not ($js -match "DOMContentLoaded")) {
    Write-Host "JavaScript: Missing DOMContentLoaded event listener" -ForegroundColor Red
    exit 1
}
if (-not ($js -match "getElementById\('submitBtn'\)")) {
    Write-Host "JavaScript: Missing submitBtn element selection" -ForegroundColor Red
    exit 1
}
if (-not ($js -match "getElementById\('submitTooltip'\)")) {
    Write-Host "JavaScript: Missing submitTooltip element selection" -ForegroundColor Red
    exit 1
}
if (-not ($js -match "mouseenter") -or -not ($js -match "mouseleave")) {
    Write-Host "JavaScript: Missing mouse event listeners" -ForegroundColor Red
    exit 1
}
if (-not ($js -match "focus") -or -not ($js -match "blur")) {
    Write-Host "JavaScript: Missing focus/blur event listeners" -ForegroundColor Red
    exit 1
}
if (-not ($js -match "visible")) {
    Write-Host "JavaScript: Missing 'visible' class toggle" -ForegroundColor Red
    exit 1
}
Write-Host "JavaScript validation passed" -ForegroundColor Green

# Validate CSS
Write-Host "Validating CSS..." -ForegroundColor Yellow
$css = Get-Content styles.css -Raw
if (-not ($css -match "\.tooltip")) {
    Write-Host "CSS: Missing .tooltip selector" -ForegroundColor Red
    exit 1
}
if (-not ($css -match "\.visible")) {
    Write-Host "CSS: Missing .visible selector" -ForegroundColor Red
    exit 1
}
if (-not ($css -match "\.submit-button")) {
    Write-Host "CSS: Missing .submit-button selector" -ForegroundColor Red
    exit 1
}
if (-not ($css -match "background-color.*#333") -and -not ($css -match "background-color.*#333")) {
    Write-Host "CSS: Tooltip background color might not be set correctly" -ForegroundColor Yellow
}
Write-Host "CSS validation passed" -ForegroundColor Green

# Validate accessibility attributes
Write-Host "Validating accessibility attributes..." -ForegroundColor Yellow
if (-not ($html -match 'role="tooltip"')) {
    Write-Host "Accessibility: Tooltip missing role='tooltip'" -ForegroundColor Red
    exit 1
}
Write-Host "Accessibility validation passed" -ForegroundColor Green

Write-Host "Private build completed successfully!" -ForegroundColor Green
exit 0
