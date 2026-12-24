# Writing an exam problem

An exam problem takes a scenario that NSC Physical Sciences papers ask again and again, and makes it a 3D scene. The learner
reads the problem, runs the scene and looks at it from all sides, and then answers questions like those in the paper. The
scene must make the questions easier to understand. That is its whole purpose.

Read `docs/lab-authoring.md` first: everything in it about scale, words, limits, the science and the pictures holds here too,
except the parts about tables and variables. Then read `Core/Lab/Exam/ExamProblem.cs`, and `Exam/BalconyBounce.cs` with its
test in `unity/Checks/ExamProjectile.cs`, which are the pattern to copy.

| What | Where |
| --- | --- |
| Problems, one class each | `unity/Assets/Quest/Core/Lab/Exam/<Name>.cs` |
| The topic's list | `Exam/<Topic>Exam.cs`: add `() => new <Name>()` |
| Models that only these problems need | `blender/lab/exam_<topic>.py`. Reuse the lab's own models first |
| Tests | `unity/Checks/Exam<Topic>.cs` |

## The problem

- Choose scenarios that come up often. Read the past questions first, with their diagrams and marking guidelines.
- **Write your own words, names and numbers.** The papers are copyright: don't copy their sentences, diagrams or values.
  `PastPapers` names the real questions with the same idea, so that a learner can go and practise them. Name a question only
  if you have read it and the idea is really the same.
- Take the values from `Random`, so that "Do it again" gives a new problem. Every set of values must be physically sensible
  and give answers of a normal size.
- `Problem` gives everything the learner needs to answer, in 2 to 5 short paragraphs, as a paper would. The scene shows the
  same values as labels where a diagram would have them.

## The scene

- The scene is the diagram come alive. Things move, flow or react as the numbers say, and arrows, labels and colours show
  what a printed diagram can't: forces, fields, currents, particles, energy, the moment of a collision.
- For motion, use `Timeline(end, rate, ...)`. It gives Play, slow motion and a time slider, and you place everything in `Pose`
  from `Now`. For scenes without a clock, use one to three controls that change what the learner needs to understand, such as
  a switch, the angle of a slope, the temperature or a molecule to look at.
- `Freeze`, `Run` and your own actions move the scene for a question. They call `also` last: set a control's `Value` or `Index`
  directly there, because `Set` calls its handler, which can stop the clip or replace the message.
- Only `<sub>` and `<sup>` work in text. `<b>` and `<i>` show as plain characters.

## The questions

- 4 to 8 questions for 8 to 24 marks, in the order and style of a paper: define or state, identify, calculate, explain, and
  "what happens if". Number them 1.1, 1.2, 1.2.1. Every problem starts at 1.1. Give about the marks that a paper gives.
- Learners can't write or draw here. A definition becomes a choice between close wordings, and an explanation a choice of
  reason. For a free-body diagram or a sketch graph, ask the learner to draw it on paper first, and then choose every
  statement that is true, or every force that acts (`Rights`).
- Use the definitions of the marking guidelines and exam guidelines. A definition that would lose marks must not be "right".
- `Show` moves the scene to the moment or the view that the question is about, and says in `Message` what to look at. At least
  half of the questions need it. It must help the learner think, and **must not give the answer**: hide readings with
  `ReadAfter`, and the clock with `known`.
- `Prove` runs after the question is closed, and shows in the scene that the answer is right. Its readings must match the
  `Working` to the last decimal.
- Wrong answers that examiners often see get a `Slip` with a hint. `Working` follows the marking guideline: formula,
  substitution, answer with unit.

## Tests

The shared contract test checks the form. Your own tests check the science for several seeds: work out each answer a second
way, for example from where things are in the scene, or from another equation, and compare. Take pictures of the Problem tab,
of the scene at each `Show`, and after `Prove`, at 1100x640 and 390x780. `web/shoot.js` has the steps `show` and `prove`.
