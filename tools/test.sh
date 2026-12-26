#!/usr/bin/env bash
# Runs all the tests in four parts at the same time, and prints only what failed and a count. Give words to run only matching tests.
set -uo pipefail
cd "$(dirname "$0")/.."
export DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_NOLOGO=1
W=$(mktemp -d); trap 'rm -rf "$W"' EXIT
tools/heavy dotnet build unity/Checks -v q -c Release -o "$W/bin" >"$W/build" 2>&1 || { grep -E "error|warn" "$W/build" | sort -u | head -30; exit 1; }
# The tests look for the repository five folders above the program, or in SKYLEARN_ROOT.
export SKYLEARN_ROOT=$PWD
if [ $# -gt 0 ]; then tools/heavy dotnet "$W/bin/Checks.dll" "$@"; exit; fi
for n in 1 2 3 4; do tools/heavy dotnet "$W/bin/Checks.dll" part $n/4 >"$W/$n" 2>&1 & done; wait
grep -h "SLOW" "$W"/[1-4]; grep -h -A1 "^FAIL" "$W"/[1-4]
echo "$(cat "$W"/[1-4] | grep "^ok" | sort -u | wc -l) tests passed"
[ "$(cat "$W"/[1-4] | grep -c "^All tests passed")" = 4 ] || { echo "Some tests did not pass."; tail -qn2 "$W"/[1-4]; exit 1; }
