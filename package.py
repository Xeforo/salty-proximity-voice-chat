"""Build and validate the manual and Thunderstore archives from an explicit file list."""
import json
import re
import struct
import zipfile
from pathlib import Path


def build():
    root = Path(__file__).resolve().parent
    dist = root / 'dist'
    store = root / 'thunderstore'
    plugin = Path('BepInEx/plugins/SaltyProximityVoiceChat')
    metadata = json.loads((store / 'manifest.json').read_text(encoding='utf-8'))
    version = metadata['version_number']
    if not re.fullmatch(r'\d+\.\d+\.\d+', version) or f'Version = "{version}";' not in (root / 'src/Release.cs').read_text():
        raise ValueError('Version mismatch between release and manifest')
    if metadata['name'] != 'SaltyProximityVoiceChat' or not 1 <= len(metadata['description']) <= 250:
        raise ValueError('Invalid package name or description')
    if not metadata['dependencies'] or not all(re.fullmatch(r'\w+-\w+-\d+\.\d+\.\d+', dep) for dep in metadata['dependencies']):
        raise ValueError('Invalid dependency')
    icon = (store / 'icon.png').read_bytes()
    if icon[:8] != b'\x89PNG\r\n\x1a\n' or icon[12:24] != b'IHDR' + struct.pack('>II', 256, 256):
        raise ValueError('icon.png must be a 256x256 PNG')
    for doc in ('README.md', 'CHANGELOG.md'):
        (store / doc).read_text(encoding='utf-8')
    common = {plugin / name: dist / plugin / name for name in ('SaltyProximityVoiceChat.dll', 'Concentus.dll', 'LICENSE', 'LICENSE-Concentus.txt')}
    archives = {
        'SaltyProximityVoiceChat.zip': {plugin / 'README.md': root / 'README.md'},
        f'SaltyProximityVoiceChat-{version}-Thunderstore.zip': {
            Path(name): store / name for name in ('manifest.json', 'icon.png', 'README.md', 'CHANGELOG.md')
        },
    }
    for name, extra in archives.items():
        files = {**common, **extra}
        with zipfile.ZipFile(dist / name, 'w', zipfile.ZIP_DEFLATED) as archive:
            for dest, source in files.items():
                archive.write(source, dest.as_posix())
        with zipfile.ZipFile(dist / name) as archive:
            if archive.testzip() or set(archive.namelist()) != {p.as_posix() for p in files}:
                raise ValueError(f'Corrupt package: {name}')
        print(f'OK: dist/{name}')


if __name__ == '__main__':
    build()
