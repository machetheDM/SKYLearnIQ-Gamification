# SKYLearnIQ Gamification

- The product name is **SKYLearnIQ**. Voice typing often turns it into "Skyline Haiku" or "SkyLine IQ"; always read and write it as SKYLearnIQ.
- This repo extends the existing SKYLearnIQ platform (`machetheDM/skylearn-iq`: FastAPI backend, Expo learner app, .NET MAUI tutor app).
- Goal: a 3D game for each CAPS topic that learners play as their assessment. Grade 12 Physical Sciences (physics and chemistry) comes first, then Mathematics.
- `prototypes/momentum/` is a browser prototype of the first topic; its `missions.js` holds the physics and marking to port to Unity.
- `unity/` is the Unity 6.3 LTS version (Built-in render pipeline, UI Toolkit, no scene or prefab files to hand-edit). `Assets/Quest/Core` holds the rules with no Unity code; `Game` draws them. See `unity/README.md`.
- The virtual lab covers Grade 12 experiments and demonstrations. Each one is a C# class in `unity/Assets/Quest/Core/Lab/Experiments`, drawn by both Unity (`Game/Lab*.cs`) and the browser (`web/`, the same C# as WebAssembly). Read `docs/lab-authoring.md` before changing one.
- `docs/atp-coverage.md` shows which item covers each line of the ATP. Update it when you add or remove one.
- Exam problems (`Core/Lab/Exam`) turn the scenarios of NSC P1 and P2 papers into scenes with questions. Read `docs/exam-authoring.md`. Never copy a paper's words, diagrams or values, and keep the papers out of this repo.
- `blender/build_models.py` makes the Momentum game's models, and `blender/build_lab.py` makes the lab apparatus. Change the scripts, not the FBX, GLB or `Kit_*.g.cs` files.
- Mathematics activities and exam problems are in `Core/Lab/Maths`. Read `docs/maths-authoring.md`; `docs/atp-coverage-maths.md` shows what covers each line of the ATP.
- The Mathematics half is built. `Core/Lab/Maths/Papers` makes the mock papers and `Core/Lab/Maths/Mastery` the stars and the report on weak topics. `docs/maths-teacher-check.md` lists what a teacher must check and what was never tried; `docs/maths-portions.md` lists what could still be added.
- `docs/mathematics-master-prompt.md` is the plan for the Grade 12 Mathematics half. `docs/mathematics-grade-11-plan.md` is the plan for Grade 11; `Core/Lab/Maths/MathsGrades.cs` puts items on a grade's shelf. `tools/` has the set-up and checking scripts (see its README).
- After changing rules, run `dotnet run --project unity/Checks` and the comparison in `unity/README.md`. The browser and Unity versions must agree.
- **Build in small portions.** The usage limit stops cloud sessions, and the owner can't afford to do things twice. A portion is one activity, or one or two exam problems, for each thread, with at most four threads at a time. Finish, test, commit, merge and push each portion before the next one starts. See `docs/mathematics-master-prompt.md`, section 8.
- The owner wants high effort in every session and subagent. `.claude/settings.json` sets the default.
