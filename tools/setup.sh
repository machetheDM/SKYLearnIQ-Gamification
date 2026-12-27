#!/usr/bin/env bash
# Prepares a new machine (Debian or Ubuntu) to build and check the lab. Safe to run again.
set -euo pipefail
W=${SKYLEARN_WORK:-/tmp/skylearn}; mkdir -p "$W/nuget"
if ! command -v dotnet >/dev/null; then apt-get update -qq; apt-get install -y -qq dotnet-sdk-8.0; fi
if ! command -v pdftotext >/dev/null; then apt-get install -y -qq poppler-utils; fi
if ! command -v tesseract >/dev/null; then apt-get install -y -qq tesseract-ocr; fi
python3 -c "import PIL, fontTools" 2>/dev/null || python3 -m pip install -q --break-system-packages pillow fonttools
if [ ! -x "$W/bpyenv/bin/python" ]; then
  command -v uv >/dev/null || python3 -m pip install -q --break-system-packages uv
  uv venv -q --python 3.13 "$W/bpyenv"; uv pip install -q --python "$W/bpyenv/bin/python" bpy==5.3.1
fi
get() {   # Unity's libraries, only to check that the code compiles
  [ -d "$W/nuget/$1" ] && return
  curl -sfL -m 90 -o "$W/nuget/$1.zip" "https://api.nuget.org/v3-flatcontainer/$1/$2/$1.$2.nupkg"
  mkdir -p "$W/nuget/$1"; unzip -q "$W/nuget/$1.zip" -d "$W/nuget/$1"
}
get unityengine.modules 2021.3.33
get unity3d.sdk 2021.1.14.1
echo "Ready. Use: export BPY=$W/bpyenv/bin/python DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_NOLOGO=1"
