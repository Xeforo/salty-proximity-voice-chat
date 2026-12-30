#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")"
export LC_ALL=C
if [[ $# -gt 1 || ( $# -eq 1 && $1 != --thunderstore ) ]]; then
  echo 'Usage: ./build.sh [--thunderstore]' >&2
  exit 2
fi
managed=${MANAGED:-$HOME/.local/share/Steam/steamapps/common/Valheim/valheim_Data/Managed}
core=${BEPINEX_CORE:-$HOME/.config/r2modmanPlus-local/Valheim/profiles/Default/BepInEx/core}
sdk=$(dotnet --list-sdks | tail -1)
csc=${sdk#*[}
csc=${csc%]}/${sdk%% *}/Roslyn/bincore/csc.dll
out=dist/BepInEx/plugins/SaltyProximityVoiceChat
store=obj/thunderstore
mkdir -p dist "$store"
commit=0043b77835c7e9d75aacb426fdb39f4ce5c5cc89
if [[ ! -f obj/source.zip ]]; then
  curl --retry 2 -fsSL "https://codeload.github.com/lostromb/concentus/zip/$commit" -o obj/source.zip.part
  mv obj/source.zip.part obj/source.zip
fi
echo 'a4cf9dcc5af042705707f6aaa680fdb9b9908daa6281987d40f90d366d986a6d  obj/source.zip' | sha256sum -c -
codec=concentus-$commit/CSharp/Concentus
unzip -p obj/source.zip "concentus-$commit/LICENSE" | sed 's/[[:space:]]*$//' | cmp - LICENSE-Concentus.txt
unzip -qo obj/source.zip "$codec/*.cs" -d obj
# Compile only files listed in the verified archive. A directory walk can
# include stale sources and its enumeration order varies across machines.
unzip -Z1 obj/source.zip "$codec/*.cs" | sort > "$store/codec-sources.txt"
mapfile -t sources < "$store/codec-sources.txt"
dotnet "$csc" -nologo -nostdlib -target:library -optimize+ -deterministic -define:PARITY \
  -r:"$managed/mscorlib.dll" -r:"$managed/System.dll" -r:"$managed/System.Core.dll" \
  -out:"$store/Concentus.dll" "${sources[@]/#/obj/}"
refs=(-r:"$managed/assembly_guiutils.dll")
for file in locales/*.tsv; do
  refs+=("-resource:$file,voice.$(basename "$file" .tsv)")
done
for dll in mscorlib System System.Core System.Runtime netstandard UnityEngine UnityEngine.{AudioModule,CoreModule,InputLegacyModule,IMGUIModule,TextRenderingModule,UI,UIModule,PhysicsModule,TextCoreFontEngineModule,TextCoreTextEngineModule} Unity.TextMeshPro assembly_valheim assembly_utils Splatform com.rlabrecque.steamworks.net; do
  refs+=("-r:$managed/$dll.dll")
done
compile() {
  dotnet "$csc" -nologo -nostdlib -target:library -optimize+ -deterministic -out:"$1/SaltyProximityVoiceChat.dll" \
    "${refs[@]}" -r:"$core/BepInEx.dll" -r:"$store/Concentus.dll" src/*.cs "src/$2/"*.cs
}
compile "$store" managed
if [[ $# -eq 0 ]]; then
  bash build-rnnoise.sh
  bash build-focus.sh
  compile "$out" native
  cp "$store/Concentus.dll" LICENSE LICENSE-Concentus.txt README.md "$out/"
fi
python3 package.py "$@"
