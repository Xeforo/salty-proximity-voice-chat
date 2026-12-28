from pathlib import Path
from zipfile import ZipFile, ZIP_DEFLATED

root = Path('dist')
plugin = Path('BepInEx/plugins/SaltyProximityVoiceChat')
archive = root / 'SaltyDiscordVoice-0.8.1.zip'
with ZipFile(archive, 'w', compression=ZIP_DEFLATED) as out:
    for name in ('SaltyProximityVoiceChat.dll', 'Concentus.dll', 'LICENSE', 'LICENSE-Concentus.txt'):
        out.write(root / plugin / name, str(plugin / name))
    for name in ('index.js', 'bridge.js', 'package.json', 'package-lock.json', 'settings.example.json', 'start.cmd', 'start.sh'):
        out.write(Path('bot') / name, 'BepInEx/bot/' + name)
    out.write('README.md')
print(archive)
