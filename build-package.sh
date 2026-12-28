#!/bin/bash
# Buduje paczkę dla graczy (Git Bash na Windowsie). Gry nie zmienia, tylko ją czyta.
#   ./build-package.sh "<Content.ggpk>" "<wersja gry>" "<oo2core.dll>"
set -euo pipefail
GGPK="$1"; VERSION="$2"; OODLE="$3"
LIB=fd38bd65c2b655684f7dd142e8eab5b076f7a9cf   # LibGGPK3
export DOTNET_ROLL_FORWARD=LatestMajor
NOSL="-p:EnableSourceLink=false -p:EnableSourceControlManagerQueries=false"
[ -d LibGGPK3 ] || { git clone https://github.com/aianlinb/LibGGPK3.git; git -C LibGGPK3 checkout -q "$LIB"; }
[ -d node_modules ] || npm install
[ -f .cache/translations.pl.json ] || { mkdir -p .cache; gunzip -c data/translations.pl.json.gz > .cache/translations.pl.json; }
[ -e out ] && { echo "Usuń albo przenieś folder out i uruchom ponownie."; exit 1; }
dotnet build ApplyPolish/ApplyPolish.csproj -c Release -nologo $NOSL
dotnet build GgpkTool/GgpkTool.csproj -c Release -nologo $NOSL
cp "$OODLE" ApplyPolish/bin/Release/net8.0/oo2core.dll
cp "$OODLE" GgpkTool/bin/Release/net8.0/oo2core.dll
GgpkTool/bin/Release/net8.0/GgpkTool.exe extract "$GGPK" out/game
POE2_DIR="$PWD/out/game" node src/build.mjs --run
cp -r out/game out/patched
ApplyPolish/bin/Release/net8.0/ApplyPolish.exe out/patched/Bundles2/_.index.bin out/staging
P=out/PoE2-po-polsku; mkdir -p "$P/Bundles2/LibGGPK3" "$P/narzedzie"
cp out/patched/Bundles2/_.index.bin "$P/Bundles2/"; cp out/patched/Bundles2/LibGGPK3/0.bundle.bin "$P/Bundles2/LibGGPK3/"
cp installer/* "$P/"; cp LICENSE "$P/LICENSE-MIT.txt"; cp LibGGPK3/LICENSE "$P/LICENSE-AGPL-LibGGPK3.txt"
sha() { sha256sum "$1" | cut -d' ' -f1; }
printf '{"gameVersion":"%s","baseIndexSha256":"%s","patchedIndexSha256":"%s","dataSha256":"%s"}' "$VERSION" \
  "$(sha out/game/Bundles2/_.index.bin)" "$(sha "$P/Bundles2/_.index.bin")" "$(sha "$P/Bundles2/LibGGPK3/0.bundle.bin")" > "$P/patch.json"
dotnet publish GgpkTool/GgpkTool.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true \
  -p:EnableCompressionInSingleFile=true -p:DebugType=none $NOSL -p:OutDir="$PWD/out/pubobj/" -o out/pub
cp out/pub/GgpkTool.exe "$P/narzedzie/"
(cd out && /c/Windows/System32/tar.exe -a -cf PoE2-po-polsku.zip PoE2-po-polsku) & ZIP=$!
node test/check-output.mjs & CHECK=$!
# Instalacja i cofnięcie na nakładce w pamięci; plik gry jest otwarty tylko do odczytu.
cp -r "$P" out/selftest-pkg
GgpkTool/bin/Release/net8.0/GgpkTool.exe selftest "$GGPK" out/selftest-pkg
wait $CHECK; wait $ZIP
echo "Gotowe: out/PoE2-po-polsku.zip"
