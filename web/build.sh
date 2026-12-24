#!/usr/bin/env bash
# Builds the browser version of the virtual lab into web/dist. Needs the .NET 8 SDK.
#   web/build.sh, then: node web/serve.js   and open http://localhost:8080
set -euo pipefail
cd "$(dirname "$0")"
export DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_NOLOGO=1
rm -rf dist host/bin/Release/net8.0/publish
dotnet publish host -c Release -v q -o host/bin/out
mkdir -p dist
cp -r lab/. dist/
rm -r dist/models
node pack.js lab/models ../unity/Assets/Quest/Core/Lab/Kit dist/models
mkdir -p dist/fonts && cp ../unity/Assets/Quest/Resources/Quest/Fonts/*.ttf ../unity/Assets/Quest/Resources/Quest/Fonts/OFL.txt dist/fonts/
cp -r host/bin/out/wwwroot/_framework dist/framework          # some hosts keep names that start with _ for themselves
find dist/framework -name '*.br' -delete -o -name '*.gz' -delete -o -name '*.pdb' -delete
du -sh dist
