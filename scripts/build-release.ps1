[CmdletBinding()]
param()

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$appProject = Join-Path $root 'HomeworkCanvas\HomeworkCanvas.csproj'
$launcherProject = Join-Path $root 'HomeworkCanvas.Launcher\HomeworkCanvas.Launcher.csproj'
$appOutput = Join-Path $root 'HomeworkCanvas\publish\app'
$launcherOutput = Join-Path $root 'HomeworkCanvas.Launcher\publish'
$payload = Join-Path $root 'HomeworkCanvas.Launcher\payload.zip'
$artifacts = Join-Path $root 'artifacts'

if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    throw 'dotnet SDK 10 was not found on PATH.'
}

Write-Host '[1/3] Publishing self-contained app...'
if (Test-Path $appOutput) { Remove-Item -Recurse -Force $appOutput }
& dotnet publish $appProject -c Release -r win-x64 --self-contained true -o $appOutput
if ($LASTEXITCODE -ne 0) { throw "App publish failed with exit code $LASTEXITCODE." }

Write-Host '[2/3] Packing payload.zip...'
if (Test-Path $payload) { Remove-Item -Force $payload }
Add-Type -AssemblyName System.IO.Compression.FileSystem
[System.IO.Compression.ZipFile]::CreateFromDirectory(
    $appOutput,
    $payload,
    [System.IO.Compression.CompressionLevel]::Optimal,
    $false)

Write-Host '[3/3] Publishing NativeAOT launcher...'
if (Test-Path $launcherOutput) { Remove-Item -Recurse -Force $launcherOutput }
& dotnet publish $launcherProject -c Release -r win-x64 -p:PublishAot=true -o $launcherOutput
if ($LASTEXITCODE -ne 0) { throw "Launcher publish failed with exit code $LASTEXITCODE." }

New-Item -ItemType Directory -Force $artifacts | Out-Null
$finalExe = Join-Path $artifacts 'HomeworkCanvasLauncher.exe'
Copy-Item (Join-Path $launcherOutput 'HomeworkCanvasLauncher.exe') $finalExe -Force

Write-Host ''
Write-Host "Done: $finalExe"
Write-Host 'Rename it to the app Chinese filename for distribution.'
Write-Host 'Remember to increment PayloadVersion in HomeworkCanvas.Launcher\Program.cs when the payload changes.'
