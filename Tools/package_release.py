"""Package project sources and verified evidence without Unity caches or signing secrets."""
from pathlib import Path
from zipfile import ZipFile, ZIP_DEFLATED
from hashlib import sha256
import json
root = Path(__file__).resolve().parents[1]
output = root.parent / 'AR_SistemaSolar_Unity_5.0_r7.zip'
builds = root / 'Builds'
files = [root / '.gitignore', root / 'ASSET_MANIFEST.csv', *root.glob('*.md')]
for folder in ('Assets','Packages','ProjectSettings','Tools','Documentation/Licenses','Documentation/Modeling','Builds/Captures'):
    files.extend(f for f in (root / folder).rglob('*') if f.is_file()
                 and f.suffix not in {'.pyc','.keystore','.pfx','.jks'}
                 and '__pycache__' not in f.parts)
for file in ('AR_SistemaSolar.apk',):
    files.append(builds / file)
    files.extend(builds.glob(file+'.*.txt'))
for pattern in ('unity-editmode-final.log','unity-playmode-final.log','unity-android-final.log','editmode-final.xml','runtime-review.txt','runtime-errors.txt',
                'ProjectValidation.txt','build-summary.txt','SHA256SUMS','APK-verification.json',
                'ADB-devices.txt','editor-search-warning.txt','Demonstracao-Unity.mp4','unity-recording.log','asset-check.txt','blender.log','profile-editor.txt','mesh-import.txt'):
    files.extend(builds.glob(pattern))
assert '5.0' in (builds/'AR_SistemaSolar.apk.badging.txt').read_text(encoding='utf-8-sig',errors='replace').splitlines()[0]
for item in json.loads((builds/'APK-verification.json').read_text(encoding='utf-8-sig')):
    apk = builds / Path(item['path']).name
    if apk.name!='AR_SistemaSolar.apk':continue
    assert sha256(apk.read_bytes()).hexdigest()==item['sha256']
    with ZipFile(apk) as archive:
        assert archive.testzip() is None
with ZipFile(output,'w',ZIP_DEFLATED,compresslevel=5) as archive:
    for path in sorted(set(files)):
        archive.write(path, root.name+'/'+path.relative_to(root).as_posix())
with ZipFile(output) as archive:
    assert archive.testzip() is None
    for entry in ('Assets/Scenes/CosmicObservatory.unity','ProjectSettings/ProjectVersion.txt','Packages/manifest.json',
                  'Assets/Resources/Audio/CosmicMixer.mixer','Builds/AR_SistemaSolar.apk'):
        assert root.name+'/'+entry in archive.namelist()
    print(len(archive.infolist()),'entries. CRC PASS')
checksum = sha256(output.read_bytes()).hexdigest()
output.with_suffix('.zip.sha256').write_text(checksum+'  '+output.name+'\n', encoding='ascii')
print(output, output.stat().st_size, checksum)
