# Writing a Mathematics activity or problem

Mathematics uses the same lab engine as Physical Sciences. **Read `docs/lab-authoring.md` and `docs/exam-authoring.md` first**:
their rules about words, honesty, `Show`, `Prove`, `Slip`, copyright, limits and pictures all hold here. This page adds what is
different. Then read the two patterns and their tests, line by line:

| Pattern | Class | Test |
| --- | --- | --- |
| Concept activity, plane upright | `Core/Lab/Maths/Activities/WaterJetParabola.cs` | `unity/Checks/MathsFunctions.cs` |
| Exam problem, plane on the ground | `Core/Lab/Maths/Exam/MastAndRoad.cs` | `unity/Checks/MathsExamAnalytical.cs` |

## Files for a topic

Topics: Algebra, Patterns, Functions, Finance, Calculus, Probability, Statistics, Analytical, Trigonometry, Euclid.

| What | Where |
| --- | --- |
| Activities, one class each | `unity/Assets/Quest/Core/Lab/Maths/Activities/<Name>.cs`, listed in `<Topic>Maths.cs` |
| Exam problems, one class each | `unity/Assets/Quest/Core/Lab/Maths/Exam/<Name>.cs`, listed in `<Topic>MathsExam.cs` |
| Models that only this topic needs | `blender/lab/maths_<topic>.py`, `blender/lab/maths_exam_<topic>.py`. Start model names with the topic |
| Tests | `unity/Checks/Maths<Topic>.cs`, `unity/Checks/MathsExam<Topic>.cs` |
| Coverage | Your own section of `docs/atp-coverage-maths.md`: take the `\*` off an id when it is built |

Shared helpers for one topic go in a file that starts with the topic's name, such as `EuclidBoard.cs`. Don't edit the engine or
another topic's files: say in your report what you need there.

## Commands

```bash
tools/test.sh <words>                                     # tests whose name contains a word, such as an id
tools/heavy web/build.sh                                  # browser version into web/dist
node tools/maths-shots.js <folder> <id pattern>           # every page, question and answer, at both sizes
python3 tools/sheet.py out.png <columns> <width> <pictures>   # put pictures on one sheet, and look at it
BPY=/tmp/skylearn/bpyenv/bin/python; tools/heavy $BPY blender/build_lab.py -- maths_<topic>   # only your own topic
dotnet run --project tools/content -- <id>                # the texts and right answers, to read as a teacher
python3 -I tools/paper-pages.py 1 5 out.png 2022 2026     # question 5 of every Paper 1, as pictures
```

## Mathematics in a text

Put mathematics between two \` signs, in every text that a learner sees: `Ask`, `Options`, `Why`, `Working`, `Message`, readings,
labels in the scene, table headings and slider names. Learners type the same language.

| Write | Shows | Write | Shows |
| --- | --- | --- | --- |
| `x^2`, `x^(n-1)`, `x_1`, `T_n` | powers and low letters | `(a + b)/(2c)`, `3x/(2y)` | a fraction. Outer brackets go away |
| `1/2 x` | ½ and then x | `sqrt(x+1)`, `root(3 ; x)` | roots |
| `sum_(k=1)^(n) (2k+1)` | sigma | `lim_(h->0) (f(x+h) - f(x))/h` | a limit |
| `f'(x)`, `f^-1(x)`, `(dy)/(dx)` | derivatives, inverse | `hat(A)_1`, `A hat(B) C`, `bar(x)` | angles, a mean |
| `AB \|\| CD`, `AB perp CD`, `tri ABC \|\|\| tri DEF`, `==` | ∥ ⊥ ⫴ ≡ | `<= >= != +- -: ->` | ≤ ≥ ≠ ± ÷ → |
| `theta alpha beta pi Delta`, `30°`, `oo`, `RR`, `ZZ`, `elem` | letters and signs | `2 * 3^x`, `(2 ; -3)`, `"or"` | a product dot, a point, words |
| `col(DC2626 ; a)` | one part in a colour | | |

- Something touching the stroke belongs to the fraction: `-b/2a` is −(b/2)a, so write `-b/(2a)`.
- A product dot is `*`. `2.3` is the decimal 2,3.
- Capitals next to each other are one name: `AB/DE`. Small letters lean and capitals stand upright, as in the papers.
- `Exact` writes numbers and polynomials with the right signs: `Exact.Poly("x", 1, -5, 6)`, `Exact.Sum((m, "x"), (c, ""))`,
  `Exact.Point(x, y)`, `Exact.Root(72)`, `Exact.Factor("x", 3)`, `Exact.Sub(-3)`, `Exact.Rand(12500)`, `Exact.Num`, `Exact.Fixed`. `Fraction` is exact. **Never build a polynomial
  with `+ {b}x`**: it goes wrong for −1, 0 and negative numbers.
- Messages in Mathematics may have mathematics in them. South African notation everywhere: 2,5 and (2 ; −3) and R12 500,00.

## Questions

Every question needs its `Level`: 1 knowledge, 2 routine procedures, 3 complex procedures, 4 problem solving. Never use
`Answer`: it accepts 2 % off, which is wrong in Mathematics. Use one of these.

| Kind | How |
| --- | --- |
| Exact number: fraction, surd, π | `Reply.Exact("3/4", simplest: true)`. With `rounded: 2`, 5,33 is right for 16/3 too, as many marking guidelines allow |
| Rounded number | `Reply.Rounded(35.2644, 2)`. Say in `Ask` how to round |
| Money | `Reply.Money(12500.25)` |
| Expression, in any equal form | `Reply.Expression("6x^2 - 4/x^3")`, with `Form.Factors` or `Form.NoBrackets` if the question asks for it |
| Equation, in any equal form | `Reply.Equation("y = -3/4 x + 5")`, with `subject: "y"` when the form is given. Circles and inverses work too |
| Point | `Reply.Point("(2 ; -3/2)")` |
| All the roots, in any order | `Reply.Values("x = 2 or x = -3")`, with `rounded: 2` |
| Interval or inequality | `Reply.Interval("x < -2 or x >= 3")`; x ∈ (−∞ ; −2) ∪ [3 ; ∞) is read too |
| General solution | `Reply.General("x = 30° + k*360° or x = 150° + k*360°")` |
| Lines of a solution in order | `Steps = new Steps { Lines, Extra, Rank }`. Use it for "show that". `Extra` holds lines with a known mistake |
| Find the line with the mistake | `Options` = the lines, `Right` = the wrong line, `IsSolution = true` |
| Proof with statement and reason, a table or a tree | `Gaps = new Gaps { Heads, Rows, All }`: `[0]` in a row is the place of `All[0]`, whose first option is the right one |
| A drawing in the scene | `Check` says if it is right, `Solve` makes the right one. The learner drags grips or taps regions |
| Choice | `Options`, `Right` or `Rights`, for definitions, explanations and sketches |

- Give `Slips` for typed answers with `Typed = () => "…"`: the wrong answer as a learner would type it. The marking finds equal forms.
- `Follow` returns the answer that follows from the learner's own wrong answer to an earlier question, or null. Give it where the
  marking guidelines give consistent accuracy marks (CA). Begin it with `if (!earlier.Missed) return null;`. Don't test `Got`: a point with one
  right coordinate has a mark, and is still a wrong answer.
- `Uses = new[] { "k" }` puts the scene's controls under the question. Use it when the learner needs a slider while answering.
- Use the accepted reasons of the exam guidelines, exactly, such as "tan ⊥ radius", "∠s in the same seg" and "tan chord theorem".
- Marks follow the marking guidelines, and so does `Working`: one line for each step that earns a mark.
- Ask for typed answers more often than for choices: at least half of the marks of an exam problem. Learners must do the mathematics.

## The plane

`new Plane(Scene, x0, x1, y0, y1, unitX, unitY, origin, ground)` is a flat plane with axes, upright or on the ground.

- Call `plane.Fill()` in `Tick` or `Pose`: the camera then faces the plane, and it fills any screen. Keep 60 points free at the top for the
  readings and at the bottom for the formula.
- `Curve(colour, f)`, `Line`, `Polygon`, `Circle`, `Region` (area between graphs), `Spot` (a point with a name), `Name`. Change their fields at any
  time. Asymptotes and ends of a domain are found for you. Dashed lines: `Dashed = true`. An open point: `Open = true`.
- Names place themselves so that they don't cover each other. `Side` is the side you would like, in degrees. A test checks for overlaps
  on a wide screen and on a phone, but still look at the pictures.
- `Grip` is a round handle that the learner drags. It snaps to a step. Give each grip a slider with the same job, for those who can't drag.
- `StepX`, `TextX`: for angles use `StepX = 30` and `TextX = v => $"{v}°"`. For money and years choose the units so that the plane is about 1,4 times as wide as high.
- In a scene without a plane, a tap region is `shape.Tap = "id"` of a `LabButton` with `InScene = true`. Labels stay readable with `sign.Pixels = 15`.
- `Formula` is the large live equation at the foot of the scene. The same quantity has the same colour in the scene, the formula and the slider.
  On the dark strip use the light forms F87171, 7DB4FF, 4ADE9C and FBBF24.

## What makes a Mathematics activity good

- **The learner changes something and sees the object, the graph, the numbers and the equation change together.** One idea at a time.
- A task with a goal (through the hoops, over the wall, the cheapest loan) works better than "move the slider and see".
- The object explains the idea. If a flat drawing on paper would say the same, find a better object, or make it a problem that uses the plane well.
- 3D for solids, heights, volumes, motion and places. A plane that carries mathematics is seen straight on; the learner can still turn it.
- Learners predict before they see. Hide a reading that answers a question (`ReadAfter`, or show "?").
- The table keeps what the learner found, when there is something to compare. An investigation (`Kind.Formal`) needs a table, a conjecture and a reason why it is true.
- Say in `Model` where the scene is simpler than reality.

## Correct before pretty

- Take the values from `Random`. In a loop, choose again until every value is sensible: whole or simple answers where the papers have them, no
  denominator 0, triangles that exist, points that are not on top of each other, everything inside the window.
- **Test every answer a second way**: another method, a numerical search, or the positions in the scene. Do it for at least 200 seeds. A test that
  repeats the same formula proves nothing. Read values from the text that the learner sees, with `NumbersList` and `NumbersIn`.
- Keep each test under about 5 seconds. Parse an expression once, not in the loop.
- Play it as a learner who is weak in Mathematics: is it clear what to do, are the hints useful, and does the scene explain why?

## Mock papers

`Core/Lab/Maths/Papers` puts a Paper 1 or 2 of 150 marks together from the exam problems. The screens call `MockPaper` and nothing else.

- **What a paper asks.** `PaperPlan.cs` has a line for each problem, such as `4:2:3!<1,2`: question 1.4 has 2 marks at level 3, it is always asked (`!`), and never
  without 1.1 and 1.2. `x` is a question that can't be answered in a paper, and `b` is a proof to know by heart. A paper leaves out only questions that no other one in it
  needs. The tests find a need in the words, the memo and `Follow`. They can't find a value that stands only in an earlier `Ask`: read for that yourself.
- **A new problem** is used without a line, but then a paper can leave out only its last questions. Write a line, and the papers get more choice.
- **Marks and levels.** 150 marks, and each topic within 3 marks of the guidelines. A paper has one Statistics problem, so that problem needs 17 marks or more.
  Levels 1 to 4 are within 6, 5, 5 and 4 % of the paper from 20, 35, 30 and 15 % (`LevelTolerance`). On average level 1 has 16 % in Paper 1 and 19 % in Paper 2, and
  never less than 14 %. Paper 2 has the proof of a Euclid theorem, and at most 12 marks of bookwork.
- **While it is written** every problem and question is `Sealed`. Answers are only kept. `Closed` stays false, so all that waits for a closed question stays shut: readings show "?",
  and pictures don't open. `Message` is empty, because messages give hints. `Show`, `Prove` and `Working` give nothing. The learner can still move the scene. So a paper can't ask for
  a drawing that needs an earlier answer first, as in `exam-functions-log-inverse` 1.7. A drawing counts as it stands in the scene. When a question waits for an earlier
  drawing, let it start when `Sealed` is true too, with the learner's own earlier drawing: see `Free` in `FarewellCakes.cs`.
- **Handed in**, every question is marked in order, with one try and with `Follow`. An empty answer has no marks and no code. An answer that is equal to the right one but not in the form
  that is asked loses one mark (`Verdict.Again`). An answer that can't be read has no marks: `CanRead` lets the screen say so before, without a word about right or wrong.
- **Numbers.** Question 1.3 of the third problem is 3.2 if 1.2 is left out. A number like 1.3 in the words of a text is changed by itself; between ` signs it is never changed. So write
  the number of a question outside the mathematics. The screens show `Paragraphs`, not `Problem`.
- **The screens** are the part "mock papers" of `web/lab/lab.js`, with `Paper…` in `Host.cs`, and `LabPapers.cs` in Unity. A learner can have one Paper 1 and one Paper 2 open. The page
  keeps them, and the last six results, in `localStorage` (`skylearniq-maths-paper…`; Unity uses files). `sit` says that the lab shows a problem of a paper: then there is no Check button,
  each answer is kept at once, and `keepItem` doesn't run. A change to the questions in `lab.js` or `LabScreen.cs` must be tried in a paper too. In the test build `labTest.pass(seconds)` moves the clock.

## Mock papers of Grade 9

`MockPaper.Make(paper, seed, 9)` gives a paper in the layout of the GEC papers of 2026: 75 marks in 2 hours. (The cover of the GEC paper of November 2024 gives 2 hours; no cover of 2026 was read.)

- **Question 1** has 30 multiple-choice questions, and **Question 2** has 15 short answers, each of 1 mark. `Grade9Section` makes both from `Grade9Bank`. They stand in no list.
  **Questions 3 to 5** have 30 marks from three exam problems, each with 8 to 12 marks, and one from each of the `Groups` in `Grade9Paper.cs`.
- **An item of the bank** is a line in `Grade9BankOne.cs` or `Grade9BankTwo.cs`: a key, a `Concept`, a level and a function that draws numbers. `T` has a typed answer, `E` an expression, and `C` only
  options. `T` and `E` can be asked both ways. Give three wrong answers that learners give, with help for the first. The numbers are drawn again when two options are equal, or when the function gives null.
- **A picture** is `.Look(f => …)` with a `BankFigure`, and the words say "the picture". Draw angles at their real size: a test measures them.
- **Topics.** `Grade9Paper.Share` says how many questions each topic gets, after the marks of the 2026 papers. Each topic needs at least two items more than its share. The national guidelines give
  no marks for the levels, so `Levels` only keeps the papers alike.
- **A new item needs a check** in `unity/Checks/MathsGrade9Bank.cs` that works the answer out again from the words of the question. **A new exam problem** needs a line in `Grade9Paper.Problems` and in `GradeNine` of `Teaches.cs`.
- **On the page**, each grade has its own progress, stars and papers: see `LABS` and `use` in `lab.js`. Another grade needs a line there, its numbers in `MockPaper`, and its own plan.

## Limits

- At most 24 marks and 4 to 8 questions for a problem; 8 to 16 marks and 4 to 8 questions for an activity.
- At most 220 visible props and shapes. A tube with 180 points is about 2 000 triangles.
- C# 9 without packages. Don't use nested quotes in an interpolated string.

## Checks before you finish

1. `tools/test.sh <id>` passes for each item, and `tools/test.sh` for everything.
2. You looked at every picture of `tools/maths-shots.js`, at both sizes and for two seeds (`SEED=11`), and fixed what you saw.
3. `tools/unity-compile.sh` and `python3 tools/glyphs.py` find nothing.
4. You read the output of `tools/content` for your items as a teacher would: right, clear, and in plain words.

## Mastery

`Core/Lab/Maths/Mastery` keeps what a learner finished and works out the stars and the weak concepts. The summary of `Progress` has the exact rules.

- `Progress.Add(experiment, day, paper)` keeps a finished item: for each question its `Concept`, `Level`, marks, mistake codes and help. `ToText` and
  `FromText` save it on the learner's device. `Stars`, `Weak` and `Report` give the screens their words.
- A topic earns its star with 80% or more on two of its exam problems with different numbers. Activities give no star.
- A weak concept opens the activity that teaches it first, and then another exam problem. `Teaches.cs` says which activity teaches which question.

- The screens are `web/lab/lab.js` (the part "the learner's progress", kept in `localStorage`) and `LabProgress.cs` with `LabScreen.ShowProgress` in Unity
  (kept in a file). Physical Sciences items are never added. When the device can't keep the text, the screens say so and work for that visit.

What an author must do:

- Give each question a `Concept` that a learner understands outside the item, such as "Equation of a tangent" and not "Question 3". Use a name that another
  item has only for the same idea.
- Give each `Slip` a `Help` that says what the mistake is. A learner reads it again later under the title of the item, without the question.
- **For a new exam problem, add a line to `Teaches.cs`**: its id, the activity that teaches most of it, and other activities with their Concepts. When you
  change a `Concept`, change it there too. A test names what is missing.
- A new code in `Reply`, `Steps`, `Gaps` or `Question` needs a sentence in `Mistakes.cs`.
- Ids of exam problems begin with `exam-`, and a `Title` doesn't change with the numbers.
