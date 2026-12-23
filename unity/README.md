# SKYLearnIQ Quest in Unity

The Momentum and Impulse game for Android, with models made in Blender.

**Not opened in Unity yet.** The rules are tested, and the game code compiles against Unity 2021.3's libraries, but the shaders, styles and Android build have only been written. Expect to fix a few things the first time it opens.

## Open it

1. Install [Unity Hub](https://unity.com/download) and sign in. The free Personal licence is enough to start.
2. In Hub, install **Unity 6.3 LTS** (any 6000.3 version). Tick **Android Build Support** with its **SDK & NDK Tools** and **OpenJDK**.
3. Get this repository onto the computer, for example with GitHub Desktop, and choose the branch that has the `unity` folder.
4. In Hub, choose **Add > Add project from disk** and pick the `unity` folder. The first opening takes several minutes.
5. Wait for "SKYLearnIQ Quest is ready" in the Console, then press **Play**. If it doesn't appear, use the menu **SKYLearnIQ Quest > Set up project**.

Unity creates `.meta` files, a scene and settings the first time. Commit them.

## Put it on a phone

Choose **SKYLearnIQ Quest > Build Android app**. The app is saved as `unity/Builds/SKYLearnIQ-Quest.apk`. Copy it to the phone and open it.

Test on a low-cost phone early.

## What is where

| Place | Job |
|---|---|
| `Assets/Quest/Core` | Physics, marking, feedback, attempts and crash timing. No Unity code. |
| `Assets/Quest/Game` | The 3D yard, the screen, controls and sound |
| `Assets/Quest/Resources/Quest` | Models, fonts, shaders and `Quest.uss` (colours and layout) |
| `Assets/Quest/Editor` | Project setup, model import settings and the Android build |
| `Checks` | Tests that run without Unity |
| `../blender/build_models.py` | Makes all the models |

To add a topic, write its missions like `MomentumMissions.cs`. `Attempt` handles the marks.

## Test the rules

These need the .NET 8 SDK, and Node for the second one. The second checks that Unity and the browser version agree on every setting.

```bash
dotnet run --project unity/Checks
```

```bash
dotnet run --project unity/Checks -- dump | node unity/Checks/compare.js
```

## Change a model

Edit `blender/build_models.py`, then run this. Unity picks up the new files by itself.

```bash
blender --background --python blender/build_models.py
```

Keep the part names: Unity folds `Nose`, spins `Wheel_*` and tips `Dummy_*`.

## Choices to know about

- **Built-in render pipeline.** It needs no extra packages and is light on cheap phones. Unity has deprecated it but supports it until at least the end of 2028. Moving to URP means changing the shaders and `Paints.cs`.
- **Fonts.** Barlow (SIL Open Font License, in `OFL.txt`), with two missing symbols added by `blender/add_font_glyphs.py`.
- **Marks stay in the game.** Learners can copy their results. Nothing is sent to SKYLearnIQ yet.
