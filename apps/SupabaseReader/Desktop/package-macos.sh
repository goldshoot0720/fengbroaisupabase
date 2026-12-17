#!/bin/sh
set -eu
cd "$(dirname "$0")"
app="bin/鋒兄 Supabase.app"
mkdir -p "$app/Contents/Resources" bin/Reader.iconset
dotnet publish Desktop.csproj -c Release -r osx-arm64 --self-contained true \
  -p:DebugType=None -o "$app/Contents/MacOS"
cp Info.plist "$app/Contents/"
for n in 16 32 128 256 512; do
  for scale in 1 2; do
    suffix=""
    if [ "$scale" = 2 ]; then suffix="@2x"; fi
    sips -z "$((n*scale))" "$((n*scale))" ../../../public/pwa-512x512.png --out "bin/Reader.iconset/icon_${n}x${n}${suffix}.png" >/dev/null
  done
done
iconutil -c icns bin/Reader.iconset -o "$app/Contents/Resources/Fengbro.icns"
codesign --force --deep --sign - "$app"
codesign --verify --strict --deep "$app"
