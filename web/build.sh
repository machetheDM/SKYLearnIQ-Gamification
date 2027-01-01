#!/usr/bin/env bash
# Builds the browser version of the virtual lab into web/dist. Needs the .NET 8 SDK.
#   web/build.sh, then: node web/serve.js   and open http://localhost:8080
#   web/build.sh publish-maths   makes web/dist-maths: the Mathematics lab alone, for learners, without the test buttons
#   web/build.sh publish-science makes web/dist-science: the Physical Sciences lab alone, for learners, without the test buttons
#   web/build.sh publish-science-11 makes web/dist-science-11: the Grade 11 Physical Sciences shelf alone, the same way
#   web/build.sh publish-science-9 makes web/dist-science-9: the Grade 9 Natural Sciences shelf alone, the same way
set -euo pipefail
cd "$(dirname "$0")"
export DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_NOLOGO=1
OUT=dist; TEST=LABTEST; ONLY=
if [ "${1:-}" = publish-maths ]; then OUT=dist-maths; TEST=LEARNERS; ONLY=Mathematics; fi
if [ "${1:-}" = publish-science ]; then OUT=dist-science; TEST=LEARNERS; ONLY="Physical Sciences"; fi
if [ "${1:-}" = publish-science-11 ]; then OUT=dist-science-11; TEST=LEARNERS; ONLY="Physical Sciences Grade 11"; fi
if [ "${1:-}" = publish-science-9 ]; then OUT=dist-science-9; TEST=LEARNERS; ONLY="Natural Sciences Grade 9"; fi
rm -rf $OUT host/bin/Release/net8.0/publish
dotnet publish host -c Release -v q -o host/bin/out -p:LabTest=$TEST
mkdir -p $OUT
cp -r lab/. $OUT/
rm -r $OUT/models
NAMES=all
if [ "$ONLY" = Mathematics ]; then NAMES=$(dotnet run --project ../tools/content -- models Mathematics); fi
if [ "$ONLY" = "Physical Sciences" ]; then NAMES="$(dotnet run --project ../tools/content -- models Physics) $(dotnet run --project ../tools/content -- models Chemistry)"; fi
if [ "$ONLY" = "Physical Sciences Grade 11" ]; then NAMES=$(dotnet run --project ../tools/content -- models-grade 11); fi
if [ "$ONLY" = "Natural Sciences Grade 9" ]; then NAMES=$(dotnet run --project ../tools/content -- models-grade 9); fi
node pack.js lab/models ../unity/Assets/Quest/Core/Lab/Kit $OUT/models "$NAMES"
mkdir -p $OUT/fonts && cp ../unity/Assets/Quest/Resources/Quest/Fonts/*.ttf ../unity/Assets/Quest/Resources/Quest/Fonts/OFL.txt $OUT/fonts/
cp -r host/bin/out/wwwroot/_framework $OUT/framework          # some hosts keep names that start with _ for themselves
find $OUT/framework -name '*.br' -delete -o -name '*.gz' -delete -o -name '*.pdb' -delete
if [ "$ONLY" = "Physical Sciences" ]; then
  sed -i "s|<html lang=\"en-ZA\">|<html lang=\"en-ZA\" data-only=\"$ONLY\">|; s|<title>.*</title>|<title>SKYLearnIQ Physical Sciences lab</title>|; s|SKYLearnIQ virtual lab</h1>|SKYLearnIQ Physical Sciences lab</h1>|; s|<meta name=\"claude:search\".*|<meta name=\"claude:search\" content=\"A 3D interactive Physical Sciences lab for Grade 12 learners in South Africa: experiments, practice and marked exam problems for CAPS Physics and Chemistry.\">|" $OUT/index.html
elif [ "$ONLY" = "Physical Sciences Grade 11" ]; then
  sed -i "s|<html lang=\"en-ZA\">|<html lang=\"en-ZA\" data-only=\"$ONLY\">|; s|<title>.*</title>|<title>SKYLearnIQ Physical Sciences Grade 11 lab</title>|; s|SKYLearnIQ virtual lab</h1>|SKYLearnIQ Physical Sciences Grade 11 lab</h1>|; s|<meta name=\"claude:search\".*|<meta name=\"claude:search\" content=\"A 3D interactive Physical Sciences lab for Grade 11 learners in South Africa: experiments, practice and marked exam problems for CAPS Physics and Chemistry.\">|" $OUT/index.html
elif [ "$ONLY" = "Natural Sciences Grade 9" ]; then
  sed -i "s|<html lang=\"en-ZA\">|<html lang=\"en-ZA\" data-only=\"$ONLY\">|; s|<title>.*</title>|<title>SKYLearnIQ Natural Sciences Grade 9 lab</title>|; s|SKYLearnIQ virtual lab</h1>|SKYLearnIQ Natural Sciences Grade 9 lab</h1>|; s|<meta name=\"claude:search\".*|<meta name=\"claude:search\" content=\"A 3D interactive Natural Sciences lab for Grade 9 learners in South Africa: activities, investigations and marked questions for the four CAPS strands, Life, Matter, Energy and Earth.\">|" $OUT/index.html
elif [ -n "$ONLY" ]; then
  sed -i "s|<html lang=\"en-ZA\">|<html lang=\"en-ZA\" data-only=\"$ONLY\">|; s|<title>.*</title>|<title>SKYLearnIQ Mathematics lab</title>|; s|SKYLearnIQ virtual lab</h1>|SKYLearnIQ Mathematics lab</h1>|; s|<meta name=\"claude:search\".*|<meta name=\"claude:search\" content=\"A 3D interactive Mathematics lab for Grade 12 learners in South Africa. Concept activities, investigations and marked exam problems for CAPS Mathematics Paper 1 and Paper 2: algebra, patterns, functions, finance, calculus, probability, statistics, analytical geometry, trigonometry and Euclidean geometry.\">|" $OUT/index.html
fi
du -sh $OUT
