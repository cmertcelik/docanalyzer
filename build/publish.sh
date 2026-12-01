#!/usr/bin/env bash
# Kullanım: ./build/publish.sh [rid ...]   (varsayılan: tüm platformlar)
# Çıktı: dist/<rid>/ içinde 'DocAnalyzer'.
set -euo pipefail
cd "$(dirname "$0")/.."
RIDS=("$@")
[ ${#RIDS[@]} -eq 0 ] && RIDS=(win-x64 linux-x64 osx-arm64 osx-x64)
for rid in "${RIDS[@]}"; do
  echo "==> $rid"
  dotnet publish src/DocAnalyzer.Gui -c Release -r "$rid" --self-contained true -p:PublishSingleFile=false -o "dist/$rid" --nologo -v quiet
done
echo "Bitti: dist/"
