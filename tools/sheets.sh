#!/usr/bin/env bash
# sheets.sh <folder of exam-shots.js> : one contact sheet for each problem, in <folder>/sheets
T=$(cd "$(dirname "$0")" && pwd); cd "$1" && mkdir -p sheets
for id in $(ls *.png | sed -E 's/-(0problem|1scene|q[0-9]+(s|why))\.png//' | sort -u); do
  python3 "$T/sheet.py" "sheets/$id.png" 5 450 "$id-0problem.png" $(ls "$id"-q*.png); echo "$PWD/sheets/$id.png"
done
