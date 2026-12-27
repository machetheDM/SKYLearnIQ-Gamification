# Writing a virtual lab experiment

Each experiment is one C# class with no Unity code. The class owns the science, the 3D scene, the controls, the table, the
graph and the marked questions. Unity and the browser only draw it, so both versions always agree.

Read these first: `unity/Assets/Quest/Core/Lab/Experiment.cs`, `Scene.cs`, `Shape.cs`, `Controls.cs`, `Graph.cs`,
`Question.cs`. Then read `Experiments/OxalicTitration.cs` and `unity/Checks/LabAcids.cs`, which are the pattern to copy.

## Files for a topic

| What | Where |
| --- | --- |
| Experiments, one class each | `unity/Assets/Quest/Core/Lab/Experiments/<Name>.cs` |
| The topic's list | `Experiments/<Topic>Lab.cs`: add `() => new <Name>()` |
| Models that only this topic needs | `blender/lab/<topic>.py`, using `blender/lab/kit.py` as `common.py` does |
| Tests | `unity/Checks/Lab<Topic>.cs` |

Don't edit shared files (the lab engine, `common.py`, `kit.py`, the web page, other topics). If you need a change there, say
so in your report. Model names must be unique across topics.

## Commands

```bash
$BPY blender/build_lab.py -- <topic>                      # models → FBX, GLB and Kit_<topic>.g.cs
$BPY blender/build_lab.py -- <topic> --preview /tmp/x.png # and a contact sheet (add --only A,B for close-ups)
dotnet run --project unity/Checks -- <word>               # tests whose name contains the word, such as an experiment id
web/build.sh                                              # browser version into web/dist
node web/shoot.js <id> <folder> "shot; press start; run 3; shot; record; tab questions; shot" 1100x640
```

`$BPY` is a Python with Blender's `bpy` module, or `blender -b -P`.

## Space and scale

- x is right, y is up, z is away from the viewer. The bench top is y = 0 and is clear from about x −6 to 6 and z −3 to 3.
- On the bench 1 unit is 10 cm. A road or sky scene may use another scale. Say so in a comment.
- In Blender, z is up and the front faces −y. Blender (x, y, z) is lab (x, z, y).
- Name each moving part with `join("Name", [...], pivot)`. Code moves it with `prop["Name"].Move/Turn/Scale/Colour/Glow/Visible`.
- `anchor("Name", x, y, z)` records a point for wires, spouts and displays. `glassware(...)` or `holds(...)` lets code fill a vessel.
- `Scene.Room` is the model behind everything. The default is "Bench". A scenario can use its own, or "" for none.
- Wires are `Scene.Cable(a.Anchor("Red"), b.Anchor("Black"), "DC2626")`. Rebuild a Shape only when it changes.

## The science comes first

- Use the real equations and real constants at Grade 12 level, and check numbers against the CAPS data sheet
  (g = 9,8 m·s⁻², c = 3,0 × 10⁸ m·s⁻¹, h = 6,63 × 10⁻³⁴ J·s, e = 1,6 × 10⁻¹⁹ C, standard reduction potentials and so on).
- The learner must be able to get it wrong: a poor endpoint, too few runs, a lamp left on. Give small, believable measuring
  errors with `Wobble`, and choose unknown values from `Random`, so each attempt differs.
- Measured results must lead to the right conclusion within the tolerance of the questions. Test this for several seeds.
- `Model` says honestly where the virtual version is simpler than the real one. `Safety` gives the real hazards.
- Don't claim that something is an official CAPS requirement in text. `Kind` is Formal, Informal or Demonstration as briefed.
- What the learner sees must match the numbers: speed, liquid level, colour, needle, brightness.

## What makes it good

- The learner does something and sees it happen in 3D within a second. Long experiments run faster than real time; show the
  experiment's own clock.
- One to four controls at a time. Hide or disable what can't be used. Mark the next step with `main: true`.
- `Message` says what just happened or what to do next, in one or two short sentences.
- Tapping the apparatus works the matching control (`prop.Tap`). Tapping a slider's prop raises it by one step.
- Set the camera with `Scene.Look` so that the apparatus fills the view at 1100 × 640 and at 390 × 780. Nothing important
  may sit behind the readings at the top left.
- Experiments: a table with real units, a graph where the CAPS experiment has one, and 4 to 6 questions worth about 8 to 14
  marks, moving from recall to calculation to conclusion or error analysis. Demonstrations: 3 or 4 questions, no table needed.
- Wrong answers that show a known misconception get a `Slip` with a short code and a hint that doesn't give the answer away.
- The engine shuffles the options for each attempt. Write the right one first, or set `KeepOrder` when the order matters. Code that changes `Right` while the experiment runs needs `KeepOrder` too. In tests, compare the words of `Options[Right]`, not its place.
- Questions must not be answered by the readings, the message or the method.
- `Graph.Draw` picks the axes. Label them as quantity (unit), as in NSC papers.
- For "recreate the graph" work, use `GraphBoard` (see `equilibrium-recreate-graph`): the given graph is a wide pale line and the
  learner's own is a thin dark line over it. On a phone it shows either the graph or the apparatus; hide the apparatus when
  `ShowsBeside` is false. Science items may also use the newer answers of the Mathematics engine (`Check`, `Steps`, `Gaps`, `Reply`).

## Words

- Plain English for second-language readers: short sentences, common words, CAPS terms, South African spelling and examples.
- Numbers shown to learners use a decimal comma: use `Quest.Text.Num`. Units look like mol·dm⁻³ and m·s⁻¹.
- `<sub>` and `<sup>` work in descriptions, labels and questions. Signs in the 3D scene need Unicode: use ², ₂, ⁺ and so on.

## Limits

- Cheap phones run this: at most 150 props and shapes, 400 dots, 5 000 triangles for a prop and 60 000 for a scene.
- C# 9, no packages, no Unity types, no `DateTime`, no threads. Unity 6 and .NET 8 must both compile it.
- `Tick(0)` runs once at the start, and `Tick` can be called with any dt up to 0,05.

## Checks before you finish

1. `dotnet run --project unity/Checks -- <id>` passes for each experiment. The contract test presses everything at random.
2. Your own tests do each experiment as a careful learner would and get the expected physics or chemistry, for several seeds.
3. Look at pictures of every experiment at the start, in the middle, at the end and on the questions tab, at 1100x640 and
   390x780. Fix anything that is cut off, floating, overlapping, unreadable or unlike the real apparatus.
