"""Build and validate the manual and Thunderstore archives from an explicit file list."""
import json
import re
import struct
import zipfile
from pathlib import Path


def guides(root):
    docs = root / 'docs'
    index = docs / 'README.md'
    pages = re.findall(r'^- \[.+?\]\(\./([\w-]+\.md)\)$', index.read_text(encoding='utf-8'), re.M)
    catalogs = sorted((root / 'locales').glob('*.tsv'))
    if len(catalogs) != 36 or len(set(pages)) != len(catalogs):
        raise ValueError('Expected 36 catalogs and guides')
    keys = None
    for path in catalogs:
        rows = [line.split('\t') for line in path.read_text(encoding='utf-8').splitlines()]
        if any(len(row) != 2 or not row[1].strip() for row in rows):
            raise ValueError(f'Invalid translation: {path}')
        current = {row[0] for row in rows}
        if keys is None:
            keys = current
        if keys != current or len(current) != len(rows):
            raise ValueError(f'Missing or duplicate keys: {path}')
    for name in pages:
        text = (docs / name).read_text(encoding='utf-8')
        if not all(token in text for token in ('F8', 'F9', 'F10', 'MaxRadius', 'AllowShout', 'Enabled = false')):
            raise ValueError(f'Incomplete guide: {name}')
    return [index] + [docs / name for name in pages]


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
    common.update({plugin / 'docs' / path.name: path for path in guides(root)})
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
