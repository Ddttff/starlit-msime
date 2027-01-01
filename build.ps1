$ErrorActionPreference = 'Stop'
Push-Location -LiteralPath $PSScriptRoot
try {
    $compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
    $id = 'jiqi-night-starlit-v2'
    New-Item -ItemType Directory -Force -Path .build, dist | Out-Null
    & $compiler /nologo /codepage:65001 /platform:x64 /optimize+ /r:System.Drawing.dll /out:.build\Starlit.exe src\Build.cs src\Midnight.cs src\Starlit.cs
    if ($LASTEXITCODE -ne 0) { throw 'Compilation failed' }
    & .\.build\Starlit.exe
    if ($LASTEXITCODE -ne 0) { throw 'Rendering failed' }

    # Package only the five files needed at runtime.
    Add-Type -AssemblyName System.IO.Compression.FileSystem
    $outPath = Join-Path $PSScriptRoot "dist\$id.zip"
    $tmp = Join-Path $PSScriptRoot ('.build\' + [guid]::NewGuid().ToString('N') + '.zip')
    $zip = [IO.Compression.ZipFile]::Open($tmp, [IO.Compression.ZipArchiveMode]::Create)
    try {
        foreach ($part in 'skin.toml','assets/head.png','assets/hair.png','assets/tail.png','assets/midnight.png') {
            $file = Join-Path $PSScriptRoot "skin/$id/$part"
            [void][IO.Compression.ZipFileExtensions]::CreateEntryFromFile($zip,$file,"$id/$part")
        }
    } finally { $zip.Dispose() }
    Move-Item -LiteralPath $tmp -Destination $outPath -Force
    Write-Output $outPath
} finally { Pop-Location }
