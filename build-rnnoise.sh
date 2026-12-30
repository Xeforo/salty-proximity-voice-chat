#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")"
zig=${ZIG:-zig}
out="$PWD/dist/BepInEx/plugins/SaltyProximityVoiceChat"
mkdir -p obj/rnnoise "$out"
cd obj/rnnoise
commit=70f1d256acd4b34a572f999a05c87bf00b67730d
model=0a8755f8e2d834eff6a54714ecc7d75f9932e845df35f8b59bc52a7cfe6e8b37
fetch() {
  if [[ ! -f $1 ]]; then
    curl --retry 2 -fsSL "$2" -o "$1.part"
    mv "$1.part" "$1"
  fi
  echo "$3  $1" | sha256sum -c -
}
fetch "$commit.tar.gz" "https://codeload.github.com/xiph/rnnoise/tar.gz/$commit" f61ee0b3f4c4cd337303e003d333357c5eaf25ef5d75a742109ee59e9a0a3932
fetch "$model.tar.gz" "https://media.xiph.org/rnnoise/models/rnnoise_data-$model.tar.gz" "$model"
tar xzf "$commit.tar.gz" --strip-components=1
tar xzf "$model.tar.gz" src/rnnoise_data.c src/rnnoise_data.h
cmp COPYING ../../LICENSE-RNNoise.txt
cp COPYING "$out/LICENSE-RNNoise.txt"
# Keep the baseline x86-64 compatible. RNNoise dispatches just its numerical
# kernels to SSE4.1 or AVX2/FMA at runtime. Omit the debug float weight copies.
compile() {
  local cc=("$zig" cc -target "$1" -O3 -fPIC -Iinclude -Isrc -DRNNOISE_BUILD -DDLL_EXPORT
    -DDISABLE_DEBUG_FLOAT -DRNN_ENABLE_X86_RTCD -DCPU_INFO_BY_ASM)
  "${cc[@]}" -msse4.1 -c src/x86/nnet_sse4_1.c -o sse.o
  "${cc[@]}" -mavx2 -mfma -c src/x86/nnet_avx2.c -o avx.o
  "${cc[@]}" -shared -s src/{denoise,rnn,pitch,kiss_fft,celt_lpc,nnet,nnet_default,parse_lpcnet_weights,rnnoise_data,rnnoise_tables}.c \
    src/x86/{x86_dnn_map,x86cpu}.c sse.o avx.o -lm -o "$out/$2"
}
compile x86_64-linux-gnu.2.17 libsalty_rnnoise.so
compile x86_64-windows-gnu salty_rnnoise.dll
