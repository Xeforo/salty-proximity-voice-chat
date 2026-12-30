"""Build and validate the manual and Thunderstore archives from an explicit file list."""
import argparse
import json
import re
import struct
import unicodedata
import zipfile
from pathlib import Path


GAME_LANGUAGES = dict(zip(
    'English Swedish French Italian German Spanish Russian Romanian Bulgarian Macedonian Finnish Danish Norwegian Icelandic Turkish Lithuanian Czech Hungarian Slovak Polish Dutch Portuguese_European Portuguese_Brazilian Chinese Chinese_Trad Japanese Korean Hindi Thai Abenaki Croatian Georgian Greek Serbian Ukrainian Latvian'.split(),
    'en sv fr it de es ru ro bg mk fi da no is tr lt cs hu sk pl nl pt-PT pt-BR zh-CN zh-TW ja ko hi th abe hr ka el sr uk lv'.split(),
))


def catalog(path):
    result = {}
    for number, line in enumerate(path.read_text(encoding='utf-8').splitlines(), 1):
        key, tab, value = line.partition('\t')
        if (not tab or not re.fullmatch(r'[A-Z][A-Za-z]+', key) or key in result or not value
                or value != value.strip() or any(unicodedata.category(c) in ('Cc', 'Cf') for c in value)):
            raise ValueError(f'Invalid translation: {path}:{number}')
        result[key] = value
    return result


def placeholders(text):
    tokens = re.findall(r'\{[0-9]+\}', text)
    if re.search(r'[{}]', re.sub(r'\{[0-9]+\}', '', text)):
        raise ValueError(f'Invalid placeholder syntax: {text}')
    return sorted(tokens)


def markdown_links(path):
    text = re.sub(r'^```[^\n]*\n.*?^```$', '', path.read_text(encoding='utf-8'), flags=re.M | re.S)
    for url in re.findall(r'\]\(([^ )]+)\)', text):
        if '://' not in url and not url.startswith('#') and not (path.parent / url.split('#')[0]).is_file():
            raise ValueError(f'Broken link: {path}: {url}')


def config_examples(examples, source):
    ranges = dict(re.findall(r'const (?:int|float) (\w+) = (\d+)f?;', source))
    bindings = {(section, key): value for section, key, value in re.findall(
        r'\bConfig\.Bind\("(\w+)", "(\w+)", ([^,]+),', source)}
    for example in examples:
        if not example.startswith('['):
            continue
        section, *rows = example.splitlines()
        for row in rows:
            key, value = row.split(' = ')
            default = bindings[section[1:-1], key].removeprefix('Mode.').removesuffix('f')
            if default.startswith('VoiceRange.'):
                default = ranges[default.split('.')[1]]
            if default.startswith('.'):
                default = '0' + default
            if value != default and not (key == 'Enabled' and value == 'false' and section == '[Diagnostics]'):
                raise ValueError(f'Example {section} {key} = {value} differs from default {default}')


def guides(root):
    docs = root / 'docs'
    index = docs / 'README.md'
    pages = re.findall(r'^- \[.+?\]\(\./([\w-]+\.md)\)$', index.read_text(encoding='utf-8'), re.M)
    expected_pages = {f'{code}.md' for code in GAME_LANGUAGES.values()}
    if set(pages) != expected_pages or len(pages) != len(expected_pages) or {p.name for p in docs.glob('*.md')} != expected_pages | {'README.md'}:
        raise ValueError('Guide files and links must match the Valheim language list')
    locales = root / 'locales'
    if {p.stem for p in locales.glob('*.tsv')} != GAME_LANGUAGES.keys():
        raise ValueError('Catalogue names must match the Valheim language identifiers')
    english = catalog(locales / 'English.tsv')
    expected_formats = {key: ['{0}'] for key in ('Wait', 'Result')}
    # Check literal lookups, including unit keys and the arrays used for tabs and modes.
    source = (root / 'src/VoiceUI.cs').read_text() + (root / 'src/Options.cs').read_text()
    literal_keys = set(re.findall(r'\b(?:T|Section|Format)\("(\w+)"', source))
    literal_keys.update(re.findall(r'\bMeasure\([^\n]*?, "(\w+)"\s*[,)]', source))
    for name in ('Tabs', 'Modes', 'Hints', 'Directions'):
        literal_keys.update(re.findall(r'"(\w+)"', re.search(rf'\b{name} = \{{([^}}]+)\}}', source)[1]))
    if literal_keys - english.keys():
        raise ValueError(f'Missing UI keys: {sorted(literal_keys - english.keys())}')
    base = (docs / 'en.md').read_text(encoding='utf-8')
    examples = re.findall(r'^```(?:ini|sh)\n(.*?)^```$', base, flags=re.M | re.S)
    config_examples(examples, source + (root / 'src/Plugin.cs').read_text() + (root / 'src/ServerRules.cs').read_text())
    for language, code in GAME_LANGUAGES.items():
        path = locales / f'{language}.tsv'
        current = catalog(path)
        if current.keys() != english.keys():
            raise ValueError(f'Missing or extra keys in {path}: {sorted(current.keys() ^ english.keys())}')
        for key, value in current.items():
            if placeholders(value) != expected_formats.get(key, []):
                raise ValueError(f'Wrong placeholders: {path}: {key}')
        if current['Left'] == current['Right'] or len({current[key] for key in ('Hold', 'Toggle', 'Voice', 'Open')}) != 4:
            raise ValueError(f'Ambiguous directions or modes: {path}')
        page = docs / f'{code}.md'
        text = page.read_text(encoding='utf-8')
        for key in ('Noise', 'TextSize', 'Special', 'OnlyMe'):
            if current[key] not in text:
                raise ValueError(f'Missing UI label in guide: {page}: {key}')
        if not all(token in text for token in ('F8', 'F9', 'F10', 'MaxRadius', 'AllowShout', 'Enabled = false',
                   'BepInEx/config/salty.proximitychat.cfg', 'BepInEx/SaltyProximityVoiceChatLogs/', 'BepInEx/LogOutput.log',
                   'speaker-v1.bin', 'voice-v1.bin', './build.sh --thunderstore')):
            raise ValueError(f'Incomplete guide: {page}')
        if code != 'ru' and re.findall(r'^```(?:ini|sh)\n(.*?)^```$', text, flags=re.M | re.S) != examples:
            raise ValueError(f'Config or command example differs from English: {page}')
        if code not in ('ru', 'abe'):
            if len(re.findall(r'^## ', text, re.M)) != 9 or re.search(r'^## .+\n## ', text, re.M):
                raise ValueError(f'Missing or duplicate section: {page}')
            for shortcut, key in zip(('F8', 'F9', 'F10', 'V', 'B'), ('Settings', 'MuteMic', 'MuteAll', 'Talk', 'Call')):
                description = current[key]
                if shortcut == 'B':
                    description += ' · ' + current['Broadcast']
                if f'- **{shortcut}** — {description}' not in text.splitlines():
                    raise ValueError(f'Guide and UI shortcut differ: {page}: {shortcut}')
            for key in ('Controls', 'Bindings', 'Done', 'Calibrate', 'Stereo'):
                if current[key] not in text:
                    raise ValueError(f'Missing UI label in guide: {page}: {key}')
            for key in ('Hold', 'Toggle', 'Voice', 'Open'):
                if f'**{current[key]}** — {current[key + "Hint"]}' not in text:
                    raise ValueError(f'Guide and UI mode differ: {page}: {key}')
    for page in [root / 'README.md', root / 'thunderstore/README.md', *docs.glob('*.md')]:
        markdown_links(page)
    print(f'OK: {len(pages)} guides, {len(english)} keys per catalogue, placeholders, examples and local links')
    return [index] + [docs / name for name in pages]


def check_managed(path):
    # PE32 / PE32+: directory 14 points at IMAGE_COR20_HEADER. Reject native
    # and mixed-mode code even if it is copied under an allowed DLL name.
    data = path.read_bytes()
    def word(offset): return struct.unpack_from('<H', data, offset)[0]
    def dword(offset): return struct.unpack_from('<I', data, offset)[0]
    error = f'Expected an IL-only .NET assembly: {path}'
    if len(data) < 64 or data[:2] != b'MZ':
        raise ValueError(error)
    pe = dword(60)
    optional = pe + 24
    if optional + 2 > len(data) or data[pe:pe+4] != b'PE\0\0':
        raise ValueError(error)
    start = {0x10b: 96, 0x20b: 112}.get(word(optional))
    sections = optional + word(pe + 20)
    if not start or start + 15 * 8 > word(pe + 20) or sections + word(pe + 6) * 40 > len(data):
        raise ValueError(error)
    directory = optional + start
    cli = dword(directory + 14 * 8)
    if dword(directory - 4) <= 14 or not cli or dword(directory + 14 * 8 + 4) < 72:
        raise ValueError(error)
    for i in range(word(pe + 6)):
        section = sections + i * 40
        offset = cli - dword(section + 12)
        if 0 <= offset <= dword(section + 16) - 72:
            header = dword(section + 20) + offset
            if header + 72 <= len(data) and dword(header) >= 72 and dword(header + 16) & 1:
                symbols = ('LoadLibraryW', 'dlopen', 'focus_process', 'rnnoise_process_frame', 'salty_ort')
                if any(name.encode(enc) in data for name in symbols for enc in ('ascii', 'utf-16le')):
                    raise ValueError(f'Native audio loader in Thunderstore assembly: {path}')
                return
    raise ValueError(error)


def build(store_only=False):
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
    dll = 'SaltyProximityVoiceChat.dll'
    common = {plugin / name: root / name for name in ('LICENSE', 'LICENSE-Concentus.txt')}
    common.update({plugin / 'docs' / path.name: path for path in guides(root)})
    # The store build must be independent of native files left in dist/.
    public = {Path(name): store / name for name in ('manifest.json', 'icon.png', 'README.md', 'CHANGELOG.md')}
    public.update(common)
    for name in (dll, 'Concentus.dll'):
        public[plugin / name] = root / 'obj/thunderstore' / name
    for dest, source in public.items():
        if dest in (plugin / dll, plugin / 'Concentus.dll'):
            check_managed(source)
        elif dest not in (Path('icon.png'), Path('manifest.json'), plugin / 'LICENSE', plugin / 'LICENSE-Concentus.txt') and dest.suffix != '.md':
            raise ValueError(f'Unexpected Thunderstore file: {dest}')
    archives = {f'SaltyProximityVoiceChat-{version}-Thunderstore.zip': public}
    if not store_only:
        manual = dict(common)
        manual[plugin / 'README.md'] = root / 'README.md'
        manual[plugin / 'thunderstore' / 'CHANGELOG.md'] = store / 'CHANGELOG.md'
        for name in (dll, 'Concentus.dll', 'salty_rnnoise.dll', 'libsalty_rnnoise.so', 'LICENSE-RNNoise.txt'):
            manual[plugin / name] = dist / plugin / name
        for name in ('salty_focus.dll', 'libsalty_focus.so', 'salty_ort.dll', 'libsalty_ort.so',
                     'enroll.onnx', 'chunk_int8.onnx', 'camp.onnx', 'LICENSE-Apache.txt',
                     'LICENSE-ONNXRuntime.txt', 'ThirdPartyNotices.txt', 'FOCUS.txt'):
            manual[plugin / 'Focus' / name] = dist / plugin / 'Focus' / name
        archives['SaltyProximityVoiceChat.zip'] = manual
    for name, files in archives.items():
        with zipfile.ZipFile(dist / name, 'w', zipfile.ZIP_DEFLATED) as archive:
            for dest, source in files.items():
                archive.write(source, dest.as_posix())
        with zipfile.ZipFile(dist / name) as archive:
            if archive.testzip() or set(archive.namelist()) != {p.as_posix() for p in files}:
                raise ValueError(f'Corrupt package: {name}')
        print(f'OK: dist/{name}')


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--check-localization', action='store_true')
    parser.add_argument('--thunderstore', action='store_true', help='Package only the managed build')
    args = parser.parse_args()
    if args.check_localization:
        guides(Path(__file__).resolve().parent)
    else:
        build(args.thunderstore)
