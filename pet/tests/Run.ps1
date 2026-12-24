$ErrorActionPreference = "Stop"
Push-Location (Split-Path -Parent (Split-Path -Parent $PSScriptRoot))
try {
    $framework = Join-Path $env:WINDIR "Microsoft.NET\Framework64\v4.0.30319"
    $outDir = New-Item -ItemType Directory -Force "pet\test-output"
    $exe = Join-Path $outDir.FullName "PetTests.exe"
    # The catalog includes the art names. Keep every partial Art source with
    # the stub renderer as more wardrobe sets are added.
    $artFiles = @(Get-ChildItem -Path 'app\*.cs' -File | Where-Object { Select-String -LiteralPath $_.FullName -Pattern 'partial\s+class\s+Art\b' -Quiet } | ForEach-Object { $_.FullName })
    & "$framework\csc.exe" /nologo /utf8output /debug:pdbonly /target:exe "/out:$exe" /define:PET_STUB /codepage:65001 "/lib:$framework\WPF" /r:WindowsBase.dll,PresentationCore.dll,PresentationFramework.dll,System.Xaml.dll,System.Web.Extensions.dll app\Model.cs app\Leaderboard.cs @artFiles pet\*.cs pet\tests\*.cs
    if ($LASTEXITCODE -ne 0) { throw "Pet tests failed to compile." }
    & $exe
    if ($LASTEXITCODE -ne 0) { throw "Pet assertions failed." }
} finally { Pop-Location }
