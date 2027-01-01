#!/usr/bin/env bash
# Builds the browser version of the virtual lab into web/dist. Needs the .NET 8 SDK.
#   web/build.sh, then: node web/serve.js   and open http://localhost:8080
#   web/build.sh publish-maths   makes web/dist-maths: the Mathematics lab alone, for learners, without the test buttons
#   web/build.sh publish-maths-11 makes web/dist-maths-11: the Grade 11 Mathematics shelf alone, the same way
set -euo pipefail
cd "$(dirname "$0")"
export DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_NOLOGO=1
OUT=dist; TEST=LABTEST; ONLY=
if [ "${1:-}" = publish-maths ]; then OUT=dist-maths; TEST=LEARNERS; ONLY=Mathematics; fi
if [ "${1:-}" = publish-maths-11 ]; then OUT=dist-maths-11; TEST=LEARNERS; ONLY="Mathematics Grade 11"; fi
rm -rf $OUT host/bin/Release/net8.0/publish
dotnet publish host -c Release -v q -o host/bin/out -p:LabTest=$TEST
mkdir -p $OUT
cp -r lab/. $OUT/
rm -r $OUT/models
NAMES=all; if [ "$ONLY" = Mathematics ]; then NAMES=$(dotnet run --project ../tools/content -- models Mathematics); fi
if [ "$ONLY" = "Mathematics Grade 11" ]; then NAMES=$(dotnet run --project ../tools/content -- models-maths-grade 11); fi
node pack.js lab/models ../unity/Assets/Quest/Core/Lab/Kit $OUT/models "$NAMES"
mkdir -p $OUT/fonts && cp ../unity/Assets/Quest/Resources/Quest/Fonts/*.ttf ../unity/Assets/Quest/Resources/Quest/Fonts/OFL.txt $OUT/fonts/
cp -r host/bin/out/wwwroot/_framework $OUT/framework          # some hosts keep names that start with _ for themselves
find $OUT/framework -name '*.br' -delete -o -name '*.gz' -delete -o -name '*.pdb' -delete
if [ "$ONLY" = "Mathematics Grade 11" ]; then
  sed -i "s|<html lang=\"en-ZA\">|<html lang=\"en-ZA\" data-only=\"$ONLY\">|; s|<title>.*</title>|<title>SKYLearnIQ Mathematics Grade 11 lab</title>|; s|SKYLearnIQ virtual lab</h1>|SKYLearnIQ Mathematics Grade 11 lab</h1>|; s|<meta name=\"claude:search\".*|<meta name=\"claude:search\" content=\"A 3D interactive Mathematics lab for Grade 11 learners in South Africa. Concept activities, investigations and marked exam problems for CAPS Mathematics Paper 1 and Paper 2: exponents, surds, equations, number patterns, functions, finance, probability, statistics, analytical geometry, trigonometry and Euclidean geometry.\">|" $OUT/index.html
elif [ -n "$ONLY" ]; then
  sed -i "s|<html lang=\"en-ZA\">|<html lang=\"en-ZA\" data-only=\"$ONLY\">|; s|<title>.*</title>|<title>SKYLearnIQ Mathematics lab</title>|; s|SKYLearnIQ virtual lab</h1>|SKYLearnIQ Mathematics lab</h1>|; s|<meta name=\"claude:search\".*|<meta name=\"claude:search\" content=\"A 3D interactive Mathematics lab for Grade 12 learners in South Africa. Concept activities, investigations and marked exam problems for CAPS Mathematics Paper 1 and Paper 2: algebra, patterns, functions, finance, calculus, probability, statistics, analytical geometry, trigonometry and Euclidean geometry.\">|" $OUT/index.html
fi
du -sh $OUT
