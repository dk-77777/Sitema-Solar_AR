param([string]$AndroidTools='C:\Program Files\Unity\Hub\Editor\6000.6.7f1\Editor\Data\PlaybackEngines\AndroidPlayer')
$ErrorActionPreference = 'Stop'
$dir = (Resolve-Path (Join-Path $PSScriptRoot '../Builds')).Path
$java = Join-Path $AndroidTools 'OpenJDK\bin\java.exe'
$tools = Join-Path $AndroidTools 'SDK\build-tools\36.0.0'
$signer = Join-Path $tools 'lib\apksigner.jar'
$aapt = Join-Path $tools 'aapt.exe'
Add-Type -AssemblyName System.IO.Compression.FileSystem
$report = foreach ($file in @('AR_SistemaSolar.apk')) {
    $apk = Get-Item -LiteralPath (Join-Path $dir $file)
    $signature = & $java -jar $signer verify --verbose --print-certs $apk.FullName
    if ($LASTEXITCODE -ne 0) {throw "Assinatura inválida em $file"}
    $signature | Set-Content (Join-Path $dir "$file.signature.txt")
    $badging = & $aapt dump badging $apk.FullName
    if ($LASTEXITCODE -ne 0) {throw "Manifesto inválido em $file"}
    $badging | Set-Content (Join-Path $dir "$file.badging.txt")
    $manifest = & $aapt dump xmltree $apk.FullName AndroidManifest.xml
    $manifest | Set-Content (Join-Path $dir "$file.manifest.txt")
    if (!($badging -match 'android.permission.CAMERA') -or !($badging -match 'android.hardware.camera.ar')) {throw 'Câmera/AR ausente'}
    $zip = [System.IO.Compression.ZipFile]::OpenRead($apk.FullName)
    try {
        foreach ($lib in @('libil2cpp.so','libunity.so','libUnityARCore.so','libarcore_sdk_c.so')) {
            if (!$zip.GetEntry("lib/arm64-v8a/$lib")) {throw "Biblioteca ausente em $file - $lib"}
        }
    } finally { $zip.Dispose() }
    $hash = (Get-FileHash -LiteralPath $apk.FullName -Algorithm SHA256).Hash.ToLowerInvariant()
    if ($file -eq 'AR_SistemaSolar.apk' -and !($badging -match "versionCode='7' versionName='5\.0'")) {throw 'O APK não corresponde à versão 5.0'}
    [PSCustomObject]@{path=$apk.FullName;bytes=$apk.Length;lastWrite=$apk.LastWriteTime.ToString('o');sha256=$hash;signature='PASS';libraries='ARM64 / IL2CPP / ARCore';package=$badging[0];sdk=($badging -match '^(sdkVersion|targetSdkVersion)');certificate=($signature -match 'certificate DN:')}
}
ConvertTo-Json -InputObject @($report) -Depth 5 | Set-Content (Join-Path $dir 'APK-verification.json')
$report | ForEach-Object { $_.sha256+'  '+[System.IO.Path]::GetFileName($_.path) } | Set-Content (Join-Path $dir 'SHA256SUMS')
$report | Format-List
& (Join-Path $AndroidTools 'SDK\platform-tools\adb.exe') devices -l | Tee-Object -FilePath (Join-Path $dir 'ADB-devices.txt')
