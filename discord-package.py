"""Package the Discord input variant separately from the microphone mod."""
import argparse
import re
from pathlib import Path
from zipfile import ZipFile, ZIP_DEFLATED

from package import check_managed, guides


def build(full=False):
    root = Path(__file__).resolve().parent
    guides(root)
    version = re.search(r'Version = "(\d+\.\d+\.\d+)";', (root / 'src/Release.cs').read_text())[1]
    plugin = Path('BepInEx/plugins/SaltyProximityVoiceChat')
    dist = root / 'dist'
    common = {plugin / name: root / name for name in ('LICENSE', 'LICENSE-Concentus.txt')}
    common[Path('README.md')] = root / 'README.md'
    # Never walk bot/: local installs can contain a token, bridge.key and node_modules.
    for name in ('index.js', 'bridge.js', 'package.json', 'package-lock.json', 'settings.example.json', 'start.cmd', 'start.sh'):
        common[Path('BepInEx/bot') / name] = root / 'bot' / name

    for native in ([False, True] if full else [False]):
        files = dict(common)
        source = dist / plugin if native else root / 'obj/managed'
        for name in ('SaltyProximityVoiceChat.dll', 'Concentus.dll'):
            if not native:
                check_managed(source / name)
            files[plugin / name] = source / name
        if native:
            for name in ('salty_rnnoise.dll', 'libsalty_rnnoise.so', 'LICENSE-RNNoise.txt'):
                files[plugin / name] = source / name
            for name in ('salty_focus.dll', 'libsalty_focus.so', 'salty_ort.dll', 'libsalty_ort.so',
                         'enroll.onnx', 'chunk_int8.onnx', 'camp.onnx', 'LICENSE-Apache.txt',
                         'LICENSE-ONNXRuntime.txt', 'ThirdPartyNotices.txt', 'FOCUS.txt'):
                files[plugin / 'Focus' / name] = source / 'Focus' / name
        suffix = '-Full' if native else ''
        archive = dist / f'SaltyDiscordVoice-{version}{suffix}.zip'
        with ZipFile(archive, 'w', compression=ZIP_DEFLATED) as out:
            for destination, path in files.items():
                out.write(path, destination.as_posix())
        with ZipFile(archive) as check:
            if check.testzip() or set(check.namelist()) != {p.as_posix() for p in files}:
                raise ValueError(f'Corrupt package: {archive.name}')
        print(f'OK: dist/{archive.name}')


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--full', action='store_true', help='Also include the separate native edition')
    build(parser.parse_args().full)
