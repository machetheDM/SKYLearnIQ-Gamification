# Momentum crash lab (prototype)

The first SKYLearnIQ Quest topic: Grade 12 momentum and impulse, as five crash-test missions worth 20 marks.

**Play:** open `index.html` in a browser. Everything except the two web fonts works offline.
**Test:** `node --test prototypes/momentum/missions.test.js`

| Mission | Concept | Marks |
|---|---|---|
| Hit the sensor | p = mv | 3 |
| Catch the bounce | Δp, with direction | 4 |
| Build the crumple zone | F<sub>net</sub>Δt = Δp | 4 |
| Track the wreck | Conservation of momentum | 4 |
| Solve the head-on | Elastic and inelastic collisions | 5 |

The first test earns full marks, the second half (rounded up), the third 1. Each mission has four number sets.

| File | Job |
|---|---|
| `missions.js` | Physics, numbers, marking and feedback. No drawing code, so this is the part to port to C# for Unity. |
| `view.js` | The 3D yard (Three.js r128, in `vendor/`). To be replaced by Unity and Blender models. |
| `game.js` | Screen, controls and scoring |

Simplifications: the net force is constant during contact, and friction is ignored. Each result keeps the concept, marks, number of tests and a code for the mistake made (such as `sign` or `empty-mass`), ready to map onto the SKYLearnIQ `answers` and `scores` tables. It is not connected to the API yet.

The Unity version is in `unity/`.
