# Tools for building and checking the lab

Everything goes into a work folder outside the repository: `$SKYLEARN_WORK`, or `/tmp/skylearn` if you don't set it.

| Command | What it does |
| --- | --- |
| `tools/setup.sh` | Installs the .NET 8 SDK (Debian or Ubuntu), Blender as a Python module, and Unity's libraries for compile checks. Run it once on a new machine. It prints the `BPY` line to use |
| `tools/heavy <command>` | Runs a command in one of three slots, so that many threads don't overload one machine. Put it before every slow command |
| `python3 tools/papers.py "Mathematics"` | Downloads the national NSC papers and marking guidelines of a subject from the Department's site, with their text. They are copyright: keep them out of the repository |
| `python3 tools/exam_marks.py` | Counts what organic questions 2 to 4 of Paper 2 ask, by skill, marks and sitting. Use it as the pattern for other topics |
| `tools/test.sh [words]` | Runs all the tests in four parts together, or only the tests with these words in their names |
| `python3 -I tools/paper-pages.py` | Finds and shows the pages of past Mathematics papers that ask a topic. It needs `tesseract` |
| `node tools/maths-shots.js <folder> <id pattern>` | Pictures of Mathematics items: every page, question and answer, on a wide screen and on a phone |
| `web/build.sh publish-maths` | Makes `web/dist-maths`, the Mathematics lab alone, for the online page |
| `web/build.sh publish-science` | Makes `web/dist-science`, the Physical Sciences lab alone, for a page that the owner can open |
| `node tools/exam-shots.js . <folder> 1100x640 "<id pattern>" [part/parts]` | Pictures of an exam problem: the problem, the scene, and every Show and Prove. It also reports page errors |
| `node tools/gallery.js . <folder> 1100x640 "<id pattern>"` | Pictures of experiments and demonstrations at the start and in the middle |
| `node tools/tour.js . <folder> 1100x640 "<id pattern>" [most]` | Walks through every option of an experiment and takes a picture of each |
| `tools/sheets.sh <folder>` | One contact sheet for each problem, made from the pictures of `exam-shots.js` |
| `python3 tools/sheet.py out.png <columns> <width> <pictures>` | A contact sheet of any pictures |
| `python3 tools/glyphs.py` | Lists characters in the texts that the lab's fonts don't have |
| `dotnet run --project tools/content > content.txt` | Prints every experiment and problem with its questions and right answers, to read or search |
| `tools/unity-compile.sh` | Compiles the Unity game and editor code without Unity |

`exam-shots.js`, `gallery.js` need `web/build.sh` first. Don't rebuild `web/dist` while pictures are being taken.
