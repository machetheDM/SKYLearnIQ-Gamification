# To do next: Grade 12 Physical Sciences virtual lab

Changes the owner asked for after using the lab. **Nothing here is built yet. Start an item only when the owner says so.**
Add new points at the end of the list, with the owner's words, and mark an item as done when it is online.
This list is for Grade 12 only. Another grade gets its own file, for example `physical-sciences-grade-11-next.md`.

| No. | Topic | What | Asked on | Status |
| --- | --- | --- | --- | --- |
| 1 | Chemical equilibrium | Recreate the graph: practice on Le Chatelier's principle | 26 December 2026 | To do, design agreed |
| 2 | Acids and bases | A clear titration lab: instruments, end point, calculation | 26 December 2026 | To do |
| 3 | Acids and bases | Two-step titration: the acid left over is neutralised in a second reaction | 26 December 2026 | To do |
| 4 | Acids and bases | A path through the whole topic, planned from the data of past papers | 26 December 2026 | To do; do step A first |
| 5 | Every topic with graphs | Recreate the graph, as in item 1: projectiles and the others | 26 December 2026 | To do, after item 1 |

## 1. Chemical equilibrium: recreate the graph

**What the owner asked for.** "Create the practice work or tutorial for Le Chatelier's Principle application: here a learner is
given a sampled graph (i.e. for concentration/moles/rate vs time/progress) and now they are asked to recreate the same graph by
changing variables/factors in every disturbance time like the one in this image."

**Why.** "It teaches learners how to read, analyse and interpret the graphs and also understand better how this principle works."

**The image** was the Scene tab of `exam-equilibrium-three-changes` ("Three changes on one graph"): the given graph with
t₁, t₂ and t₃ on the upper screen, and the learner's own test on the lower screen. There the learner tries one change at a time,
and nothing checks whether the two graphs match. The new activity goes further: the learner builds the whole graph.

### Design (agreed by the owner on 26 December 2026)

1. The learner sees the balanced equation, the sign of ΔH and a finished graph with a disturbance at t₁, t₂ and t₃.
2. For each time, the learner chooses the factor and its direction: add or remove a substance, make the volume smaller or
   larger, heat or cool, add a catalyst.
3. The learner runs it. The container reacts, and the learner's graph is drawn over the given one, so that a difference is
   easy to see.
4. If a part does not match, the learner gets a hint about what to read on the graph, not the answer. For example: "At t₂ all
   the curves jump. Which change does that?" Then the learner changes that disturbance and tries again.
5. When a part matches, the learner says why: which reaction is favoured, and what happens to the yield and to K<sub>c</sub>.

**Three kinds of graph**, because the same change looks different on each. These patterns must be tested in the rules:

| Change | Concentration–time | Moles–time | Rate–time |
| --- | --- | --- | --- |
| Add a reactant | That curve jumps up, then all change slowly | The same pattern | Forward rate jumps up; reverse rate rises slowly |
| Smaller volume (gases) | All curves jump up, then change slowly | No jump, only a slow change | Both rates jump up; the side with fewer moles of gas is favoured |
| Higher temperature | No jump, only a slow change | No jump, only a slow change | Both rates jump up; the endothermic reaction jumps more |
| Catalyst | No change | No change | Both rates jump up equally |

With equal moles of gas on both sides, a change in volume does not shift the equilibrium: the concentrations jump and then stay
constant, the moles do not change, and both rates change equally.

**Levels.** One disturbance; two or three disturbances with named curves; three disturbances with curves X, Y and Z without
names, as in the exam. New reactions and graphs each time, for practice without end. A "show me" example comes first.

**Use what exists.** `exam-equilibrium-three-changes`, `exam-equilibrium-two-rates` (rate–time), `equilibrium-kc` and the shared
equilibrium code in `RatesEquilibriumTools.cs` and `KcSimulation.cs`.

**Take care.**
- Compare the learner's choices and the shape of the graph, not single points on the curves.
- Sometimes two different changes give a similar graph. Accept every correct one, or make the given graph clear enough.
- Both graphs must be readable on a phone. In the owner's picture they are small, so give the graph more room here.

## 2. Acids and bases: a clear titration lab

**What the owner asked for.** "A clear titration lab needs to be there where there is end point, labelling of instruments, and
their titration calculation (I don't know what's the best approach to this)."

**What we have.** `titration-oxalic` (formal), `titration-vinegar`, `standard-solution` and `indicator-choice`. They show the
end point and mark the calculation. **What is missing:** the instruments have no names in the scene and no activity asks for
them, although the exam guidelines say that learners must "identify the apparatus from a diagram". The calculation is only in
the Questions tab, away from the scene.

**Suggested design.** Improve `titration-oxalic` with three parts, so that there is one clear titration lab and not a fifth one.

1. **Know your instruments.** The learner puts name cards on the burette, tap, retort stand and clamp, pipette, conical flask,
   white tile, funnel and volumetric flask, and then says what each one is for. After that the names can be switched on or off.
2. **Do the titration.** Rinse, fill, read the meniscus, add drops, swirl. The scene shows the moment of the end point (the
   indicator changes) next to the equivalence point (acid and base have reacted completely). Going past the end point is
   possible, and shows what it does to the answer. Safety and reliable results: a rough run, then runs that agree.
3. **Calculate next to the scene.** Recommended approach: the same five steps every time, each marked on its own.
   1. Write the balanced equation.
   2. Write what is given under each substance: c, V in dm³, n.
   3. Calculate n of the substance with both c and V known: n = cV.
   4. Use the mole ratio of the equation.
   5. Calculate what is asked: c, m, percentage purity or x in a hydrate.

   A board shows the moles as beads that pair up in the ratio, so that the learner sees why step 4 is needed. Help fades: first
   a worked example, then some steps filled in, then none. The formula c<sub>a</sub>V<sub>a</sub>/c<sub>b</sub>V<sub>b</sub> =
   n<sub>a</sub>/n<sub>b</sub> comes second, as a check, because it does not work when a reactant is in excess (item 3).

Combinations from the guidelines: strong acid with strong base, strong acid with weak base, weak acid with strong base.

## 3. Acids and bases: the two-step titration

**What the owner asked for.** "The two step titration practical work too": the first reaction takes place, and the excess reagent
is then neutralised in another reaction. "That's two chemical reactions calculation, and its demonstration on the lab for
learners to easily get what's happening here."

**What we have.** One exam problem, `exam-acids-antacid`, tells this story with beads. There is no practical that the learner
does by hand. Our table of past papers has this kind of question in November 2020, June 2021, November 2023 and June 2026.

**Suggested design.** A new experiment. Books call it a back titration; the page explains the name once.

1. **Reaction 1.** The learner weighs an impure solid (limestone, eggshell or a tablet) and adds a known amount of acid, more than
   enough. Bubbles come and stop. Some acid is left, and the learner must say how we know.
2. **Reaction 2.** The learner titrates the acid that is left with a base, to the end point.
3. **One bar holds the idea**: n(acid added) = n(used in reaction 1) + n(left for reaction 2). It fills with colours while the two
   reactions run, first in pictures and then with the learner's own numbers.
4. **The calculation has two columns**, one for each reaction, in the colours of the bar:
   n added → n left (from reaction 2) → n used = added − left → ratio of reaction 1 → mass or percentage purity.

Example with checked numbers: 50 cm³ of 0,4 mol·dm⁻³ HCl is 0,02 mol. The acid left needs 20 cm³ of 0,25 mol·dm⁻³ NaOH, so
0,005 mol is left and 0,015 mol was used. CaCO<sub>3</sub> : HCl is 1 : 2, so there was 0,0075 mol or 0,75 g of
CaCO<sub>3</sub>. In a sample of 1 g that is 75 %.

**Then the variations of the papers:** a diprotic acid; a base in excess that is titrated with acid; the pH of the excess instead of
a titration; a sample taken from a larger flask; find M and name the unknown metal.

**Mistakes to catch with a hint:** forgets to subtract; uses the ratio of the wrong reaction; uses the acid left as the acid used;
cm³ and dm³; forgets that only a sample was titrated.

## 4. Acids and bases: the whole topic, planned from the data

**What the owner asked for.** pH, the types of acids and bases and their strengths, monoprotic and diprotic, and ionisation
reactions, "scaled to CAPS ATP and exam guidelines while looking at the previous question papers so you can spot the pattern of
how the questions appear". Group the information from all the papers like a data scientist, "so we can decide the kind of work
that can make learners easily understand this topic and ace its exam with stars. Make sure all the points on the ATP are covered."

### Step A. The data, before anything is built

`docs/exam-scenarios/acids.md` already groups 27 sittings of Paper 2 (February 2014 to June 2026) by kind of scenario. It
counts sittings only. Go one level deeper, with **one row for each sub-question**:

| Column | Examples |
| --- | --- |
| Sitting, number, marks | November 2024, 7.2.1, 3 marks |
| Line of the ATP or guidelines | Conjugate pairs; K<sub>w</sub>; hydrolysis |
| How it is asked | Define; give a reason; write an equation; calculate; choose; read a graph |
| Given and asked | Given pH, asked mass |
| Steps, and what makes it hard | 5 steps; ratio 1 : 2; excess; total volume |
| Cognitive level | 1 to 4, as in the guidelines |
| What learners got wrong | From the marking guidelines, and the DBE diagnostic reports if we can get them |

Then answer with counts and graphs: which ideas come every year, how many marks each is worth, which come together in one question,
what is new since 2021, and what was never asked. Each count must be checked a second time against the papers. Rank the work by
marks × how often × how badly it is answered. Show the owner a one-page summary and agree on the list before building. The table
holds our own words only: no text, diagrams or values from a paper.

### Step B. A path for the learner

Every line of the guidelines on acids and bases is in one of these steps. "To add" is our first idea; the data decides.

| Step | Lines of the ATP and guidelines | We have | To add |
| --- | --- | --- | --- |
| 1 | Arrhenius and Lowry–Brønsted definitions | `neutralisation`, `exam-acids-antacid`, `exam-acids-limestone` | Fast practice of the exact definitions |
| 2 | Ionisation and dissociation equations; monoprotic and diprotic acids | `neutralisation`, `exam-acids-water` | **Acid builder**: choose an acid, let it give its protons to water one at a time, and write each equation. Monoprotic and diprotic side by side |
| 3 | Conjugate pairs; ampholytes | `neutralisation`, `exam-acids-water`, `exam-acids-cleaner` | Pairs game, with both equations of an ampholyte |
| 4 | Strong or weak, against concentrated or dilute | `strong-weak-acids`, `exam-acids-lamps` | Sort the listed acids and bases on a 2 × 2 board |
| 5 | K<sub>a</sub> and K<sub>b</sub>; pH, conductivity and reaction rate compared | `ph-scale`, `strong-weak-acids`, `exam-acids-lamps` | Equal concentrations of HCl, H₂SO₄ and CH₃COOH: predict the order of the pH |
| 6 | Auto-ionisation, K<sub>w</sub>, the pH scale | `ph-scale`, `exam-acids-water` | Decide after the data |
| 7 | pH of strong acids and strong bases | `ph-scale`, `exam-acids-mixture`, `exam-acids-barium` | **pH trainer**: forwards and backwards, with 2H₃O⁺ from H₂SO₄ and 2OH⁻ from Ba(OH)₂ |
| 8 | Neutralisation equations | `neutralisation` | Practice with the reactions listed in the guidelines |
| 9 | Hydrolysis of salts | `hydrolysis-salts`, `exam-acids-cleaner`, `exam-acids-limestone` | Decide after the data |
| 10 | Titration: indicator, end point and equivalence point, apparatus, standard solution, calculation, purity | The four titration labs | Items 2 and 3 |
| 11 | Excess: concentration or pH after mixing | `exam-acids-mixture`, `exam-acids-barium` | Item 3, then the same five steps for mixtures |

The path ends with **exam practice**: new questions in the proportions that the data shows, marked like the NSC, with stars for each
step and a list of what to practise again.

**Stay inside the scope.** pH calculations are for strong acids and strong bases. For weak ones, learners compare and interpret
K<sub>a</sub> and K<sub>b</sub>. Check at step A what the papers do beyond this.

**Suggested order:** step A, then item 2, item 3, and the rest of the path.

## 5. Every topic with graphs: recreate the graph

**What the owner asked for.** "The same approach we talked about in chemical equilibrium should be applied also in topics that
have graphs in them, i.e. in projectiles (for velocity/position time graphs) etc."

**Why it fits.** The exam guidelines ask learners to draw graphs from data, to interpret them, and to draw sketch graphs from given
information. For projectiles they must also describe the motion from a given x–t, v–t or a–t graph.

### One pattern for all topics

1. The learner gets a finished graph and an empty scene, and sets the scene so that it makes the same graph.
2. The learner runs it. The new graph is drawn over the given one.
3. A hint says what to read: the starting value, the gradient, the area, where the line crosses an axis, a jump, or the final
   value. It never gives the answer.
4. The learner says what each feature means. For example: "The gradient of the v–t graph is the acceleration."
5. Levels: one thing to set; then several; then an exam graph with letters in the place of names.

**The other way round** can use the same screen: the learner sees the motion or reaction first and sketches the graph.

Build the graph screen, the matching and the hints **once**, with item 1, so that each topic only adds its scene and its rules.

### Topics

"Often" means five or more of the past sittings in `docs/exam-scenarios` ask for a graph of this kind.

| Topic | Graph | What the learner sets, and what it changes | Past papers | Build on |
| --- | --- | --- | --- | --- |
| **Projectiles** (first) | Position, velocity and acceleration against time | Starting height, starting velocity up or down, positive direction, zero point, speed after a bounce. The gradient of v–t stays 9,8 m·s⁻² in size before and after a bounce | Often | `projectile-equations`, `ball-thrown-up` |
| Reaction rates | Volume of gas, or mass, against time | Concentration, temperature, surface area, catalyst: the gradient. Amount of the limiting reactant: the final value | Often | `rate-gas-syringe` |
| Energy of a reaction | Potential energy graph; Maxwell–Boltzmann curves | Exothermic or endothermic, activation energy, catalyst, temperature. A catalyst moves the E<sub>a</sub> line; a higher temperature changes the curve | Often | `energy-profile` |
| Photoelectric effect | E<sub>k(max)</sub> against frequency | The metal moves the intercept. The gradient is always h. Brighter light changes nothing on this graph | Often | `photoelectric` |
| Generators | Emf against time | Speed changes the height and the period. Field and turns change only the height. Starting position; slip rings or commutator | Often | `ac-dc-generator` |
| Momentum | Velocity or momentum against time; force against time | Masses, velocities, contact time. The area under F–t is the impulse | Sometimes | `momentum-change` |
| Electric circuits | Potential difference against current | Emf is the intercept; internal resistance is the size of the gradient | Sometimes | `internal-resistance` |
| Doppler effect | Detected frequency against time, or against speed | Speed, frequency of the source, moving nearer or away | Sometimes | `exam-siren-drives-past` |
| Newton's laws | Friction against applied force | Mass and surfaces, up to the moment of slipping and after it | Sometimes | `newton-friction` |
| Electrostatics | Field or force against distance, or against 1/r² | Size of the charge | Sometimes | `exam-field-distance` |
| Work and energy | Kinetic and potential energy against time or height | Height, mass, friction on or off | Sometimes | To choose |
| Organic molecules | Vapour pressure against temperature; heating curve | The compound: chain length, branches, functional group | Sometimes | `heating-curve` |
| Electrochemistry | Emf against concentration; mass of an electrode against time | Concentrations; current | Sometimes | `cell-goes-flat` |
| Acids and bases | pH against volume of base | Strong or weak, concentration, which one is in the burette | Rare | `indicator-choice` |

**Take care.**
- One graph can have more than one correct setting. A v–t graph, for example, does not show the starting height unless the ball lands.
  Ask only for what the graph can show, or accept every correct answer.
- Count the past questions again, for each sub-question, before the order is final (the method of item 4, step A).

**Suggested order:** the shared graph screen with chemical equilibrium (item 1), then projectiles, then the other topics marked
"Often", then the rest.
