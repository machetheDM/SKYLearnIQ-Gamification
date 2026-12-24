#!/usr/bin/env bash
# Compiles the Unity game and editor code against Unity's libraries, without Unity. Run tools/setup.sh first.
set -euo pipefail
cd "$(dirname "$0")"
export SKYLEARN_WORK=${SKYLEARN_WORK:-/tmp/skylearn} DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_NOLOGO=1
dotnet build unity-compile/game -v q
dotnet build unity-compile/editor -v q
