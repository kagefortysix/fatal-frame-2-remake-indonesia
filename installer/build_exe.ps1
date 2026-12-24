$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$instDir = $PSScriptRoot
$assets = Join-Path $instDir 'assets'
$outDir = Join-Path $root 'build'
New-Item -ItemType Directory -Force -Path $outDir | Out-Null

$csc = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$outExe = Join-Path $outDir 'FF2R-BahasaIndonesia-Installer-v1.0.0.exe'

& $csc `
    /nologo `
    /target:winexe `
    /optimize+ `
    /platform:anycpu `
    /win32icon:"$assets\app.ico" `
    /win32manifest:"$instDir\app.manifest" `
    /resource:"$assets\poster.jpg,poster.jpg" `
    /resource:"$assets\mod_payload.zip,mod_payload.zip" `
    /r:System.dll `
    /r:System.Drawing.dll `
    /r:System.Windows.Forms.dll `
    /r:System.IO.Compression.dll `
    /r:System.IO.Compression.FileSystem.dll `
    /out:"$outExe" `
    "$instDir\Program.cs"

if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
$item = Get-Item -LiteralPath $outExe
Write-Host "Built successfully: $($item.FullName) ($('{0:N0}' -f $item.Length) bytes)"
