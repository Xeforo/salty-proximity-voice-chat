#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")"
root=$PWD
out=$root/dist/BepInEx/plugins/SaltyProximityVoiceChat/Focus
mkdir -p "$out" obj/focus
cd obj/focus
fetch() {
  if [[ ! -f $1 ]]; then
    curl --retry 2 -fsSL "$2" -o "$1.part"
    mv "$1.part" "$1"
  fi
  echo "$3  $1" | sha256sum -c -
}
ort=https://github.com/microsoft/onnxruntime/releases/download/v1.22.0/onnxruntime
vox=https://raw.githubusercontent.com/xue-fei/voxlock-unity/fadd34f26eac9cb8781a6d4ac4a0af0f28735bb3/Assets/StreamingAssets/voxlock/v2
fetch linux.tgz "$ort-linux-x64-1.22.0.tgz" 8344d55f93d5bc5021ce342db50f62079daf39aaafb5d311a451846228be49b3
fetch windows.zip "$ort-win-x64-1.22.0.zip" 174c616efc0271194488642a72f1a514e01487da4dfe84c49296d66e40ebe0da
fetch enroll.onnx "$vox/enroll.onnx" 81f305c9b7a32f13d1401f53bb4c6301826a607c9e807e60912f36ef1b9fae29
fetch chunk_int8.onnx "$vox/chunk_int8.onnx" c50ffdc8d723fd4f91cb08889f3d0143491f95967b705f35c444a0b4afe88172
fetch camp.onnx https://github.com/k2-fsa/sherpa-onnx/releases/download/speaker-recongition-models/3dspeaker_speech_campplus_sv_zh_en_16k-common_advanced.onnx 53cab20ba8f2eb2f6e2d89ecc18e88ef3222169b61b4419cbc13666744a4574b
fetch LICENSE-Apache.txt https://raw.githubusercontent.com/arbazsiddiqui/voxlock/c42b0bc84ef431bc5f26222dd38b659c292f7bcf/LICENSE cfc7749b96f63bd31c3c42b5c471bf756814053e847c10f3eb003417bc523d30
tar xf linux.tgz
linux=onnxruntime-linux-x64-1.22.0
cp "$linux/lib/libonnxruntime.so.1.22.0" "$out/libsalty_ort.so"
unzip -p windows.zip '*/lib/onnxruntime.dll' > "$out/salty_ort.dll"
cp "$linux/LICENSE" "$out/LICENSE-ONNXRuntime.txt"
cp "$linux/ThirdPartyNotices.txt" "$out/"
cp LICENSE-Apache.txt camp.onnx enroll.onnx chunk_int8.onnx "$root/native/FOCUS.txt" "$out/"
compile() {
  "${ZIG:-zig}" cc -target "$1" -std=c11 -O3 -fPIC -shared -s -I"$linux/include" "$root/native/focus.c" -lm -o "$out/$2"
}
compile x86_64-linux-gnu.2.17 libsalty_focus.so
compile x86_64-windows-gnu salty_focus.dll
