# Renders every diagram in diagrams.html to a PNG (2x resolution, for printing in the project book).
# Usage:  powershell -ExecutionPolicy Bypass -File Docs\diagrams\render.ps1
$ErrorActionPreference = 'Stop'
$here = Split-Path -Parent $MyInvocation.MyCommand.Path
$chrome = @(
    "$env:ProgramFiles\Google\Chrome\Application\chrome.exe",
    "${env:ProgramFiles(x86)}\Microsoft\Edge\Application\msedge.exe"
) | Where-Object { Test-Path $_ } | Select-Object -First 1
if (-not $chrome) { throw 'Chrome or Edge is needed to render the diagrams.' }
$ErrorActionPreference = 'Continue'   # Chrome writes harmless warnings to stderr

# name = width x height (must match the w/h of each diagram in diagrams.html)
$diagrams = [ordered]@{
    'screen-flow'         = '1120,820'
    'flow-register'       = '900,900'
    'flow-login'          = '900,800'
    'flow-add-rating'     = '900,900'
    'flow-recommendation' = '960,1000'
    'erd'                 = '1200,420'
    'architecture'        = '1200,640'
    'uml-model-services'  = '1280,940'
    'uml-viewmodels'      = '1300,960'
}

$page = 'file:///' + ((Join-Path $here 'diagrams.html') -replace '\\', '/')
$profileDir = Join-Path $env:TEMP 'myrestaurant-diagram-render'
foreach ($name in $diagrams.Keys) {
    $out = Join-Path $here "$name.png"
    & $chrome --headless=new --disable-gpu --hide-scrollbars --force-device-scale-factor=2 `
        "--user-data-dir=$profileDir" "--window-size=$($diagrams[$name])" `
        "--screenshot=$out" "$page#$name" 2>$null | Out-Null
    Write-Output "$name.png"
}
