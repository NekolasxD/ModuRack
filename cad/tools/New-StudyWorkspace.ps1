# Copy only generator inputs. Generated parts already exist in a normal checkout.
[CmdletBinding()]
param()

$ErrorActionPreference = 'Stop'
$cad = Split-Path -Parent $PSScriptRoot
$inputs = @(
    '00_master/MR-0000-MASTER.SLDPRT'
    '01_core/MR-1001-CORE-FRAME.SLDPRT'
    'library/profiles/RATRACK/I-Type/MR-4040-I8.SLDLFP'
    'tools/Rack.cs'
    'tools/Study.cs'
    'tools/Linked.cs'
    'tools/Supports.cs'
    'tools/Stock.cs'
)
foreach ($file in $inputs) {
    $source = Get-Item -LiteralPath (Join-Path $cad $file)
    if ($source.Extension -ne '.cs' -and $source.Length -lt 1024) {
        throw "Missing native input $file. Run git lfs pull and git lfs fsck."
    }
}

$workspace = Join-Path $cad ('_scratch/build-' + [guid]::NewGuid().ToString('N').Substring(0, 10))
New-Item -ItemType Directory -Path $workspace | Out-Null
foreach ($file in $inputs) {
    $destination = Join-Path $workspace "cad/$file"
    New-Item -ItemType Directory -Force -Path (Split-Path -Parent $destination) | Out-Null
    Copy-Item -LiteralPath (Join-Path $cad $file) -Destination $destination
}
$workspace
