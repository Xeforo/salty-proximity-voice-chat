#!/usr/bin/env bash
set -eu
cd "$(dirname "$0")"
umask 077
if [[ ! -f settings.json ]]; then
  cp settings.example.json settings.json
  echo 'Заполните settings.json и запустите этот скрипт повторно.'
  exit 0
fi
if [[ ! -f node_modules/opus-decoder/package.json ]]; then npm ci --ignore-scripts; fi
exec node index.js
