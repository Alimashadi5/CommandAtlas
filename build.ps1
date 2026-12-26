# SPDX-License-Identifier: GPL-3.0-only
param([switch]$Test)
$ErrorActionPreference = 'Stop'
Push-Location $PSScriptRoot
try {
    $framework = Join-Path $env:windir 'Microsoft.NET\Framework64\v4.0.30319'
    $compiler = Join-Path $framework 'csc.exe'
    $stage = Join-Path 'out' ([guid]::NewGuid().ToString('N'))
    $release = Join-Path $stage 'CommandAtlas'
    New-Item -ItemType Directory -Force $release | Out-Null
    python -I tools/catalog.py $release
    if ($LASTEXITCODE) {throw 'Catalog failed'}
    $flags = @('/nologo','/optimize+','/codepage:65001','/win32icon:src\CommandAtlas.ico',
        "/r:$framework\WPF\PresentationFramework.dll","/r:$framework\WPF\PresentationCore.dll",
        "/r:$framework\WPF\WindowsBase.dll",'/r:System.Xaml.dll','/r:System.Drawing.dll')
    & $compiler @flags /target:winexe "/out:$release\CommandAtlas.exe" src\Atlas.cs
    if ($LASTEXITCODE) {throw 'Compilation failed'}
    if ($Test) {
        $testDir = Join-Path $stage 'test'
        New-Item -ItemType Directory $testDir | Out-Null
        Copy-Item "$release\Commands.db" $testDir
        & $compiler @flags /target:exe /main:Smoke "/out:$testDir\Smoke.exe" src\Atlas.cs tests\Smoke.cs
        if ($LASTEXITCODE) {throw 'Test compilation failed'}
        & "$testDir\Smoke.exe"
        if ($LASTEXITCODE) {throw 'Smoke tests failed'}
    }
    Copy-Item -Path 'LICENSE','THIRD_PARTY.md','docs\Start-Here.txt' -Destination $release
    Copy-Item -Recurse LICENSES $release
    Compress-Archive -Path $release -DestinationPath 'out\CommandAtlas-v1.7.2-Portable.zip' -Force
    Write-Output $stage
} finally {
    Pop-Location
}
