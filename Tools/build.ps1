param([switch]$ValidateOnly, [switch]$BuildOnly)
$ErrorActionPreference = 'Stop'
$project = (Resolve-Path (Join-Path $PSScriptRoot '..')).Path
$unity = if ($env:UNITY_EDITOR) { $env:UNITY_EDITOR } else { 'C:\Program Files\Unity\Hub\Editor\6000.6.7f1\Editor\Unity.exe' }
$builds = Join-Path $project 'Builds'
New-Item -ItemType Directory -Force $builds | Out-Null
function Invoke-CosmicUnity([string]$Step, [string]$Options) {
    $log = Join-Path $builds "unity-$Step.log"
    $arguments = '-batchmode -buildTarget Android -projectPath "' + $project + '" -logFile "' + $log + '" ' + $Options
    Write-Output "Unity $Step"
    $process = Start-Process -FilePath $unity -ArgumentList $arguments -PassThru -WindowStyle Hidden
    $process.WaitForExit()
    if ($process.ExitCode -ne 0) { throw "Unity $Step falhou. Consulte $log" }
}
if (!$BuildOnly) {
    $testFile = Join-Path $builds 'editmode-final.xml'
    Invoke-CosmicUnity 'editmode-final' ('-runTests -testPlatform EditMode -testResults "' + $testFile + '"')
    $tests = [xml](Get-Content $testFile -Raw)
    if ($tests.'test-run'.result -ne 'Passed' -or [int]$tests.'test-run'.passed -lt 34) {throw 'Falha nos testes NUnit.'}
    Invoke-CosmicUnity 'playmode-final' '-executeMethod Cosmic.Editor.LocalReview.Run'
    $review = Get-Content (Join-Path $builds 'runtime-review.txt') -Raw
    if (($review -split "\r?\n" | Where-Object { $_ -match '^PASS ' }).Count -lt 66) { throw 'Verificações insuficientes.' }
    if ($review -match 'FAIL' -or $review -notmatch 'PASS No runtime errors') { throw 'Revisão em Play Mode incompleta.' }
}
if (!$ValidateOnly) {
    Invoke-CosmicUnity 'android-final' '-quit -executeMethod Cosmic.Editor.ProjectBuilder.Build'
    $apk = Join-Path $builds 'AR_SistemaSolar.apk'
    Get-FileHash $apk -Algorithm SHA256 | Format-List
}
