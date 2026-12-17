#!/bin/sh
set -eu
cd "$(dirname "$0")"
app="bin/鋒兄 Supabase.app"
mkdir -p "$app/Contents/Resources" bin/Reader.iconset
dotnet publish Desktop.csproj -c Release -r osx-arm64 --self-contained true \
  -p:DebugType=None -o "$app/Contents/MacOS"
cp Info.plist "$app/Contents/"
swift Icon.swift bin/Reader.iconset
iconutil -c icns bin/Reader.iconset -o "$app/Contents/Resources/Reader.icns"
codesign --force --deep --sign - "$app"
codesign --verify --strict --deep "$app"
