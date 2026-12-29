param([switch]$Test,[switch]$Package,[switch]$WindowTest)
$ErrorActionPreference='Stop'
Push-Location -LiteralPath $PSScriptRoot
try {
    $compiler=Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
    if(!(Test-Path -LiteralPath $compiler)){$compiler=Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe'}
    $options=@('/nologo','/codepage:65001','/optimize+','/warn:4','/r:System.Drawing.dll','/r:System.Windows.Forms.dll','/r:System.Web.Extensions.dll','/win32icon:assets\StardewAnimal.ico')
    $files=@(Get-ChildItem -LiteralPath src -Filter '*.cs' | ForEach-Object FullName)
    $res=@(Get-ChildItem -LiteralPath assets -File | Where-Object { $_.Extension -in '.png','.wav','.ico','.ttf' } | ForEach-Object {"/resource:$($_.FullName),$($_.Name)"})
    if ($Test -or $WindowTest) {
        [void][IO.Directory]::CreateDirectory((Join-Path $PSScriptRoot 'preview'))
        $testFiles=@(Get-ChildItem -LiteralPath tests -Filter '*.cs' | ForEach-Object FullName)
        & $compiler @options @res /target:exe /main:StardewAnimal.Tests /out:tests\Checks.exe @files @testFiles
        if($LASTEXITCODE -ne 0){throw 'Could not compile tests'}
        if ($WindowTest){& .\tests\Checks.exe --window} else {& .\tests\Checks.exe}
        if($LASTEXITCODE -ne 0){throw 'Checks failed'}
        if (!$Package){return}
    }
    & $compiler @options @res /target:winexe /out:StardewAnimal.exe @files
    if($LASTEXITCODE -ne 0){throw 'Could not compile StardewAnimal'}
    if($Package){
        $dist=Join-Path $PSScriptRoot 'dist'
        [void][IO.Directory]::CreateDirectory($dist)
        # Keep both offline guides, without references to the repository's preview images.
        $packageFiles=@('StardewAnimal.exe')
        foreach ($name in 'README.md','README.en.md') {
            $guide=Get-Content -LiteralPath $name -Encoding UTF8 -Raw
            $guide=$guide -replace '(?s)<p align="center">\s*<img src="preview/.*?</p>\s*',''
            $copy=Join-Path $dist $name
            [IO.File]::WriteAllText($copy,$guide,[Text.UTF8Encoding]::new($false))
            $packageFiles+=$copy
        }
        Compress-Archive -LiteralPath $packageFiles -DestinationPath 'dist\StardewAnimal-Windows.zip' -Force
    }
} finally {Pop-Location}
