$ErrorActionPreference = "Stop"
Push-Location (Split-Path -Parent (Split-Path -Parent $PSScriptRoot))
try {
    $framework = Join-Path $env:WINDIR "Microsoft.NET\Framework64\v4.0.30319"
    $outDir = New-Item -ItemType Directory -Force "pet\test-output"
    $exe = Join-Path $outDir.FullName "PetTests.exe"
    # Include the wardrobe drawings used by the catalog. RpsArt depends on the
    # match engine and is exercised separately by Review.exe rps rps-flow.
    $artFiles = @(Get-ChildItem -Path 'app\*.cs' -File | Where-Object { $_.Name -ne 'RpsArt.cs' -and (Select-String -LiteralPath $_.FullName -Pattern 'partial\s+class\s+Art\b' -Quiet) } | ForEach-Object { $_.FullName })
    & "$framework\csc.exe" /nologo /utf8output /debug:pdbonly /target:exe "/out:$exe" /define:PET_STUB /codepage:65001 "/lib:$framework\WPF" /r:WindowsBase.dll,PresentationCore.dll,PresentationFramework.dll,System.Xaml.dll,System.Web.Extensions.dll app\Model.cs app\Leaderboard.cs app\Season833.cs app\CardGame.cs app\CardRules.cs app\CardLandlord.cs app\CardBlackjack.cs app\CardTexas.cs app\CardBull.cs @artFiles pet\*.cs pet\tests\*.cs
    if ($LASTEXITCODE -ne 0) { throw "Pet tests failed to compile." }
    & $exe
    if ($LASTEXITCODE -ne 0) { throw "Pet assertions failed." }
} finally { Pop-Location }
