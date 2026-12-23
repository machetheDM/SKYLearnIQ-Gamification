# SKYLearnIQ Gamification

- The product name is **SKYLearnIQ**. Voice typing often turns it into "Skyline Haiku" or "SkyLine IQ"; always read and write it as SKYLearnIQ.
- This repo extends the existing SKYLearnIQ platform (`machetheDM/skylearn-iq`: FastAPI backend, Expo learner app, .NET MAUI tutor app).
- Goal: a 3D game for each CAPS topic that learners play as their assessment. Grade 12 Physical Sciences (physics and chemistry) comes first, then Mathematics.
- `prototypes/momentum/` is a browser prototype of the first topic; its `missions.js` holds the physics and marking to port to Unity.
- `unity/` is the Unity 6.3 LTS version (Built-in render pipeline, UI Toolkit, no scene or prefab files to hand-edit). `Assets/Quest/Core` holds the rules with no Unity code; `Game` draws them. See `unity/README.md`.
- `blender/build_models.py` makes every 3D model and exports it into the Unity project. Change the script, not the FBX files.
- After changing rules, run `dotnet run --project unity/Checks` and the comparison in `unity/README.md`. The browser and Unity versions must agree.
- The owner wants high effort in every session and subagent. `.claude/settings.json` sets the default.
