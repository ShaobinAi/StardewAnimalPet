# Windows PowerShell 5.1 or PowerShell 7 on Windows, with .NET Framework 4.x.
# .\build.ps1 -CheckSource   Compile and run core tests without local assets.
# .\build.ps1                 Build the portable executable.
# .\build.ps1 -Test -Package  Run checks, refresh previews and create a ZIP.
# .\build.ps1 -WindowTest     Run the interactive desktop tests.
[CmdletBinding(DefaultParameterSetName='Local')]
param(
    [Parameter(ParameterSetName='Local')][switch]$Test,
    [Parameter(ParameterSetName='Local')][switch]$Package,
    [Parameter(ParameterSetName='Local')][switch]$WindowTest,
    [Parameter(Mandatory=$true,ParameterSetName='Source')][switch]$CheckSource
)
$ErrorActionPreference='Stop'
Push-Location -LiteralPath $PSScriptRoot
try {
    $compiler=Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
    if(!(Test-Path -LiteralPath $compiler)){$compiler=Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe'}
    if(!(Test-Path -LiteralPath $compiler)){throw 'The .NET Framework 4.x C# compiler was not found.'}
    $options=@('/nologo','/codepage:65001','/optimize+','/warn:4','/r:System.Drawing.dll','/r:System.Windows.Forms.dll','/r:System.Web.Extensions.dll')
    $files=@(Get-ChildItem -LiteralPath src -Filter '*.cs' | ForEach-Object FullName)
    $res=@()
    if (!$CheckSource) {
        if (!(Test-Path -LiteralPath 'assets\StardewAnimal.ico' -PathType Leaf)) {
            throw 'A full build needs the local assets folder. Run .\build.ps1 -CheckSource for a source checkout.'
        }
        $options+='/win32icon:assets\StardewAnimal.ico'
        $res=@(Get-ChildItem -LiteralPath assets -File | Where-Object { $_.Extension -in '.png','.wav','.ico','.ttf' } | ForEach-Object {"/resource:$($_.FullName),$($_.Name)"})
    }
    if ($CheckSource -or $Test -or $WindowTest) {
        $target=if($CheckSource){'tests\SourceChecks.exe'}else{'tests\Checks.exe'}
        $testFiles=@(Get-ChildItem -LiteralPath tests -Filter '*.cs' | ForEach-Object FullName)
        & $compiler @options @res /target:exe /main:StardewAnimal.Tests "/out:$target" @files @testFiles
        if($LASTEXITCODE -ne 0){throw 'Could not compile tests'}
        if ($CheckSource) {
            & .\tests\SourceChecks.exe --core
            if($LASTEXITCODE -ne 0){throw 'Source checks failed'}
            return
        }
        [void][IO.Directory]::CreateDirectory((Join-Path $PSScriptRoot 'preview'))
        if ($Test){
            & .\tests\Checks.exe
            if($LASTEXITCODE -ne 0){throw 'Checks failed'}
        }
        if ($WindowTest){
            & .\tests\Checks.exe --window
            if($LASTEXITCODE -ne 0){throw 'Window checks failed'}
        }
        if (!$Package){return}
    }
    & $compiler @options @res /target:winexe /out:StardewAnimal.exe @files
    if($LASTEXITCODE -ne 0){throw 'Could not compile StardewAnimal'}
    if($Package){
        $dist=Join-Path $PSScriptRoot 'dist'
        [void][IO.Directory]::CreateDirectory($dist)
        $info=(Get-Item -LiteralPath 'StardewAnimal.exe').VersionInfo
        $version='{0}.{1}.{2}' -f $info.FileMajorPart,$info.FileMinorPart,$info.FileBuildPart
        $zip=Join-Path $dist "StardewAnimal-Win-v$version.zip"
        # Only the self-contained program and attribution belong in the portable ZIP.
        Compress-Archive -LiteralPath 'StardewAnimal.exe','NOTICE.txt' -DestinationPath $zip -Force
        $hash=(Get-FileHash -LiteralPath $zip -Algorithm SHA256).Hash.ToLowerInvariant()
        $line="$hash  $([IO.Path]::GetFileName($zip))"
        Set-Content -LiteralPath "$zip.sha256" -Value $line -Encoding Ascii
        Write-Output $line
    }
} finally {Pop-Location}
