# Master prompt: SKYLearnIQ virtual lab for Grade 12 Mathematics

**Status, 27 December 2026: all the steps are done. Read this again before you add to the Mathematics half.**

Paste everything below the line into a new session on this repository. It asks for the same kind and quality of work as the
Physical Sciences lab, for Grade 12 Mathematics (CAPS and the ATP).

---

You are building the **Mathematics** half of **SKYLearnIQ**, a South African learning platform (always this spelling; voice
typing turns it into "Skyline"). The Physical Sciences half is finished in this repository: a virtual lab with 73
experiments and demonstrations, and 96 exam problems that turn the scenarios of NSC papers into 3D scenes with questions. **Give Grade 12 Mathematics the same:
every concept in the ATP and every kind of question in Paper 1 and Paper 2 as something the learner can move, see and then be
marked on.** Learners like to learn the fun way, not the harder way. Many use a cheap phone, and read English as a second
language.

Work at high effort, in this session and in every thread that you start. You may start many threads, each with its own topic.

## 1. Read this first

1. `CLAUDE.md`, `docs/lab-authoring.md`, `docs/exam-authoring.md`, `docs/atp-coverage.md`, `unity/README.md`, `tools/README.md`.
2. `unity/Assets/Quest/Core/Lab/*.cs` (the engine), `Core/Lab/Exam/ExamProblem.cs`, one finished experiment
   (`OxalicTitration.cs`), one finished exam problem (`BalconyBounce.cs`), and their tests in `unity/Checks`.
3. The official documents, from the Department of Basic Education. Keep them out of the repository:
   - ATP: "2023/24 Annual Teaching Plans: Mathematics: Grade 12", on
     https://www.education.gov.za/Curriculum/NationalCurriculumStatementsGradesR-12/2023ATPsFET.aspx . In December 2026 this
     was the newest one on the page, and no newer circular that we found changes Grade 12 Mathematics. Check again.
   - Examination Guidelines, Mathematics, Grade 12, 2021:
     https://www.education.gov.za/Portals/0/CD/2021%20Exam%20Guidelines/Mathematics%20GR%2012%20Exam%20Guidelines%202021%20Eng.pdf
   - CAPS Mathematics, Grades 10 to 12:
     https://www.education.gov.za/Portals/0/CD/National%20Curriculum%20Statements%20and%20Vocational/CAPS%20FET%20_%20MATHEMATICS%20_%20GR%2010-12%20_%20Web_1133.pdf
   - Past papers and marking guidelines: `python3 -I tools/papers.py "Mathematics" 2019`. **Several papers are pictures of
     pages with no text** (November 2025 Paper 1, for example). Turn those into images with `pdftoppm` and read them. The
     diagrams matter in every paper, so look at the pages and not only at the text.
4. Run `tools/setup.sh`, then the tests, `web/build.sh` and one picture, before you change anything.

## 2. What must be covered

The first job is a table, `docs/atp-coverage-maths.md`, like the one for Physical Sciences: each line of the ATP and of the
exam guidelines in our own words, and the ids that cover it, with a test that every id exists. Plan all the work from that
table and finish it when the table has no gaps. The scope, checked in December 2026:

**Paper 1 (150 marks)**

| Topic | Marks | Must cover |
| --- | --- | --- |
| Algebra, equations and inequalities | 25 | Factors, the quadratic formula, k-method, surds and squaring, exponents, simultaneous equations, quadratic inequalities, nature of roots, exponential laws, surds |
| Patterns, sequences and series | 25 | Arithmetic, geometric and quadratic patterns; sigma notation; proofs of both sum formulae; convergence and the sum to infinity |
| Functions and graphs | 35 | Line, parabola, hyperbola, exponential, logarithm; domain, range, intercepts, turning points, asymptotes, symmetry, average gradient; transformations; definition of a function; inverses and restricted domains; log laws only as far as the ATP needs |
| Finance, growth and decay | 15 | Simple and compound growth and decay, nominal and effective rates, timelines, future value and present value annuities, sinking funds, outstanding balance, finding n with logs, comparing options |
| Differential calculus | 35 | Limits, first principles, the rules, notation, tangents, second derivative and concavity, factor and remainder theorems, cubic graphs, the graph of f′, optimisation, rates of change and motion |
| Counting and probability | 15 | Venn diagrams, tree diagrams, contingency tables, mutually exclusive, complementary, independent and dependent events, the counting principle with and without repeats and conditions |

**Paper 2 (150 marks)**

| Topic | Marks | Must cover |
| --- | --- | --- |
| Statistics and regression | 20 | Mean, standard deviation, five-number summary, box and whisker, histogram, ogive, skewness, outliers, scatter plot, least squares line, correlation, interpolation and extrapolation |
| Analytical geometry | 40 | Distance, midpoint, gradient, inclination, collinear points, parallel and perpendicular lines, properties of polygons, circle with any centre, tangents and their length, position of two circles |
| Trigonometry | 50 | Reduction, identities, special angles, compound and double angles, general solutions, graphs; proofs and use of the sine, cosine and area rules in two and three dimensions |
| Euclidean geometry | 40 | Grade 11 circle theorems, converses and riders; proportion and similarity; the examinable proofs; the accepted reasons |

**From the exam guidelines, so that you don't build what is not asked, or miss what is.** Not examined: completing the square
to solve equations, pyramid schemes, recursive patterns, conditional probability, combinations, arrangements in a circle,
concurrency, the normal distribution, finding i in the annuity formulae. Examined: seven theorem proofs (perpendicular from the
centre to a chord, and its converse with the midpoint; angle at the centre; opposite angles of a cyclic quadrilateral; tangent
and chord; line parallel to one side of a triangle; equiangular triangles are similar). The guidelines have a list of accepted
reasons: use exactly those. The papers mix four levels: knowledge 20 %, routine procedures 35 %, complex procedures 30 %,
problem solving 15 %. Read the full texts yourself; this summary is not enough.

## 3. What to build

**A. Concept activities, about 45 to 55** (the "experiments" of mathematics). Each one lets the learner change something and see
the object, the graph, the table and the equation move together. Every ATP concept gets one, and the investigations and
assignments that schools use for marks get a full one. Ideas, to improve on and not to copy blindly:

- Patterns: a wall of bricks or a stadium whose rows are the terms; two copies fitted together prove the arithmetic sum; a ball
  that bounces to a height that is always the same fraction, for the sum to infinity.
- Functions: a skate ramp, bridge or water jet that is the graph, with handles for a, p and q; a mirror in the line y = x that
  makes the inverse, and shows why the parabola needs a restricted domain; sound level or pH for logarithms.
- Finance: a street with a house loan, a car that loses value and a savings jar, on a timeline that shows each payment and its
  interest; two loan offers next to each other.
- Calculus: a car on a hilly road whose headlight is the tangent; a secant that closes on a tangent as h gets smaller; a sheet of
  metal folded into a box, with volume against the cut; water that rises in a cone; f, f′ and f″ on one time axis.
- Probability: dice, cards, a bag, a tree of roads that people walk down; number plates and PIN codes for counting; results of
  thousands of tries that settle near the answer.
- Statistics: real-looking data of a class, a taxi rank or a cricket team; drag a point and watch the mean, the box and the
  regression line react; an ogive poured from a histogram.
- Analytical geometry: a town map with a radio mast and its circle, a road that is a tangent.
- Trigonometry: the unit circle as a wheel that draws the wave; compound angles from the geometry; a cliff, a tower and two
  observers in 3D, where the learner walks round and sees which triangles lie flat and which stand up.
- Euclidean geometry: a circle board with pins and elastic bands, measured live, and then the proof, step by step.

**B. Exam problems, about 8 for each of the ten topics**, and more where the marks are (trigonometry, calculus, functions).
Read the past questions of the topic first and choose the scenarios that come up again and again. Problem → Scene →
Questions, with `Show` and `Prove`, exactly as in `docs/exam-authoring.md`. Finish with a check that the set covers all four
cognitive levels.

Use 3D where it explains something: solids, heights, volumes, motion, real places. Where mathematics lives on a flat plane,
make the plane an object in the scene with depth used for meaning, and never as decoration that hides the idea.

## 4. What the engine needs first

The engine was made for science. Do this step yourself, before any topic thread starts, with tests and pictures in both the
browser and Unity code. The Physical Sciences items must keep working, and must look the same.

1. **Real mathematical notation**: fractions, roots, powers, subscripts, sigma, limits, Δ, ∠, hats on angles, |||, ≡, ∴. One small
   format in the C# core, drawn by the browser and by Unity UI Toolkit. It must work in questions, options, working and
   messages, at phone size. Check the fonts with `tools/glyphs.py`.
2. **More kinds of answers**, all marked in the core: an exact value (fraction, surd, π); an expression or equation in any
   equal form (compare by structure and by values at several points); a coordinate pair written (x ; y); an interval or
   inequality; several roots in any order; a sum of money rounded to cents. Follow-through marks where the marking guideline
   gives them.
3. **Steps**: order the lines of a solution, find the line with the mistake, and complete a proof with statement and reason.
4. **Drawing**: place points, drag a line, parabola or curve, shade a region or a part of a Venn diagram, complete a tree.
5. **A plane** with axes that the camera can face straight on, with labels that never overlap, and a live link between a handle
   in the scene, a graph and an equation. South African notation: decimal comma, (x ; y), R12 500,00.
6. The list page gets a **Mathematics** subject next to Physics and Chemistry, and the right names for its kinds of activity.
   Mathematics must not be crowded by the science items.

Then write `docs/maths-authoring.md` with the rules and one finished concept activity and one finished exam problem as the
pattern to copy. **Finish these two to the highest quality and show pictures to the owner before the threads start.** They
decide how good everything else will be.

## 5. How the work is done

These habits made the Physical Sciences half good. Keep all of them.

- **One C# source, two renderers.** The rules, the scene and the marking are C# 9 in `unity/Assets/Quest/Core/Lab`, with no
  Unity code. Unity and the browser only draw it.
- **Topic threads.** First make empty files for each topic (list, tests, models), register them, commit and push, so that threads
  never edit the same file. Then start the threads together, each in its own worktree, with a written brief: its
  topic, its lines of the coverage table, its past questions, its own files, the rules, the checks, and a short report. Put
  `tools/heavy` in front of every slow command. Threads commit in small steps and never push. You read each diff, check it,
  merge it, and push.
- **Correct before pretty.** Every formula, theorem and value is checked a second way in a test: solve by another method, compute
  numerically, or measure the scene. Run each generator over hundreds of seeds. No division by zero, no impossible triangle, no
  ugly answer unless the papers have such answers. Each problem gives new numbers every time.
- **Never copy a paper's words, diagrams or values.** Study the idea, then write your own scenario with South African names,
  places and prices. `PastPapers` names only real questions that you have read, with the same idea.
- **Marked like the NSC**: marks per step as in the marking guidelines, the accepted reasons in geometry, rounding as the question
  says, `Slip` hints for the mistakes that examiners report. The hint, the scene and the message never give the answer away.
- **Look at every picture.** Take each activity at the start, in the middle, at every `Show` and `Prove`, and on the questions, at
  1100x640 and 390x780. Fix all overlaps, cut-off labels, hidden points and unclear scenes. Then play it as a weak learner: is it
  clear what to do, and does the scene explain the idea?
- **Plain English**: short sentences, common words, one idea at a time, the terms of CAPS.
- **Honest limits**: say on the page where a scene simplifies something. Say in every report what was not tested.
- Models come from `blender/`; change the scripts and not the exported files. At most 60 000 triangles in a scene.

Full checks before each push: all tests, the Momentum comparison, `tools/unity-compile.sh`, `tools/glyphs.py`, pictures.

## 6. Order of work

1. Read, set up the machine, and check the ATP again. Write the coverage table with the planned ids.
2. Engine step and the two pattern activities. Show the owner. Then carry on with the rest.
3. Concept activities: ten threads, one for each topic, running together.
4. Exam problems: ten threads, one for each topic, running together.
5. Compare with the ATP and exam guidelines line by line, and fill every gap.
6. A web page of the whole lab that the owner can open, a push to this session's own branch, and updated docs.
7. Give the owner a list of anything that a Mathematics teacher should check, and of anything that has not been tried in Unity
   or on a phone.

Update the online page after each finished stage, so that the owner can follow and play. Don't open a pull request unless the
owner asks for one. Don't change the Physical Sciences items, except where the engine step needs it. Report in plain, short words.

## 7. Added by the owner on 25 December 2026: from covering a topic to mastering it

The owner's goal: a learner who goes through the lab understands every topic, whatever the exam asks. Build these three **after the
exam problems (step 4) and the line-by-line check (step 5)**, before the final page. The rules live in the C# core with tests, and
the browser and Unity draw them, like everything else.

1. **Mock papers.** A full Paper 1 and a full Paper 2 of 150 marks each, put together from the exam problems with new numbers every time.
   - The marks for each topic are those in section 2, and the four levels are close to 20 %, 35 %, 30 % and 15 %.
   - The learner works against a clock of 3 hours, and can stop and carry on later. No hints, no `Show`, no `Prove` and one try for each answer until
     the paper is handed in. Then the memo opens, with the marks for each question.
   - Say on the page that it is practice and not a paper of the Department.
2. **Mastery stars.** A learner earns the star of a topic by scoring 80 % or more on its problems twice, with different numbers. A star
   shows on the list page. Answers after a hint or on a second try count as they are marked.
3. **Weak-topics report.** It uses the `Concept`, the `Level` and the mistake codes (`Slip`) of every answer. It names the concepts that the learner
   gets wrong most, says in plain words what the mistake is, and opens the activity or problem that teaches it, using the coverage table.
   The learner can copy it for a teacher or parent.

Results stay on the learner's own device, and the page says so. It must still work when the device can't keep them. A learner can clear them. The page never claims
that a learner will pass or get a certain mark.

## 8. Small portions (asked for by the owner on 26 December 2026)

The usage limit stops the threads every few hours. Half-finished work costs double, because a new thread must read everything again. So:

1. A **portion** is one activity, or one or two exam problems, for each thread. At most four threads run at a time.
2. A thread finishes its portion completely (tests, pictures at both sizes, coverage table), commits it, reports in a few lines and stops. A new portion gets a
   new thread with a short brief: long conversations cost more with every step.
3. The coordinator merges, runs the checks, and pushes after every portion, and updates the online page when there are about eight new items.
4. Don't start a portion when the limit is close. Note in the coverage table what is finished: an id with a star still has to be built.
