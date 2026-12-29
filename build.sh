#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")"
managed=${MANAGED:-$HOME/.local/share/Steam/steamapps/common/Valheim/valheim_Data/Managed}
core=${BEPINEX_CORE:-$HOME/.config/r2modmanPlus-local/Valheim/profiles/Default/BepInEx/core}
sdk=$(dotnet --list-sdks | tail -1)
csc=${sdk#*[}
csc=${csc%]}/${sdk%% *}/Roslyn/bincore/csc.dll
out=dist/BepInEx/plugins/SaltyProximityVoiceChat
mkdir -p "$out" obj
bash build-rnnoise.sh
bash build-focus.sh
commit=0043b77835c7e9d75aacb426fdb39f4ce5c5cc89
if [[ ! -f obj/source.zip ]]; then
  curl -fsSL "https://codeload.github.com/lostromb/concentus/zip/$commit" -o obj/source.zip
fi
echo 'a4cf9dcc5af042705707f6aaa680fdb9b9908daa6281987d40f90d366d986a6d  obj/source.zip' | sha256sum -c -
codec=concentus-$commit/CSharp/Concentus
unzip -qo obj/source.zip "$codec/*.cs" -d obj
dotnet "$csc" -nologo -nostdlib -target:library -optimize+ -deterministic -define:PARITY \
  -r:"$managed/mscorlib.dll" -r:"$managed/System.dll" -r:"$managed/System.Core.dll" \
  -out:"$out/Concentus.dll" -recurse:"obj/$codec/*.cs"
refs=(-r:"$managed/assembly_guiutils.dll")
for file in locales/*.tsv; do
  refs+=("-resource:$file,voice.$(basename "$file" .tsv)")
done
for dll in mscorlib System System.Core System.Runtime netstandard UnityEngine UnityEngine.{AudioModule,CoreModule,InputLegacyModule,IMGUIModule,TextRenderingModule,UI,UIModule,PhysicsModule,TextCoreFontEngineModule,TextCoreTextEngineModule} Unity.TextMeshPro assembly_valheim assembly_utils Splatform com.rlabrecque.steamworks.net; do
  refs+=("-r:$managed/$dll.dll")
done
dotnet "$csc" -nologo -nostdlib -target:library -optimize+ -deterministic -out:"$out/SaltyProximityVoiceChat.dll" \
  "${refs[@]}" -r:"$core/BepInEx.dll" -r:"$out/Concentus.dll" src/*.cs
cp LICENSE LICENSE-Concentus.txt README.md "$out/"
python3 package.py
