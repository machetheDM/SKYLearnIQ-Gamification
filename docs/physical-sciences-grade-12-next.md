# To do next: Grade 12 Physical Sciences virtual lab

Changes the owner asked for after using the lab. The owner said "Start building" on 27 December 2026, so every item may be built now.
Add new points at the end of the list, with the owner's words, and mark an item as done when it is online.
This list is for Grade 12 only. Another grade gets its own file, for example `physical-sciences-grade-11-next.md`.

| No. | Topic | What | Asked on | Status |
| --- | --- | --- | --- | --- |
| 1 | Chemical equilibrium | Recreate the graph: practice on Le Chatelier's principle | 26 December 2026 | Built (`equilibrium-recreate-graph`); not on the online page yet |
| 2 | Acids and bases | A clear titration lab: instruments, end point, calculation | 26 December 2026 | Built in `titration-oxalic`: instruments, end point, the bead board of moles, and the calculation with fading help (a worked example, then gaps, then none) |
| 3 | Acids and bases | Two-step titration: the acid left over is neutralised in a second reaction | 26 December 2026 | Built (`titration-back`): the two reactions, the bar, the calculation, and five variations of the papers: a diprotic acid, a base in excess, the pH of the excess, a sample of a larger flask, an unknown metal |
| 4 | Acids and bases | A path through the whole topic, planned from the data of past papers | 26 December 2026 | Step A done on 28 December 2026 (`docs/exam-scenarios/acids-subquestions.md`), and the owner agreed the order. Step B: the excess trainer (`excess-trainer`), the pH trainer (`ph-trainer`) the titration extras (`titration-extras`) the definitions drill (`acids-definitions`) the strength board (`acids-strength`) conjugate pairs with hydrolysis (`acids-pairs`) and indicators with K<sub>w</sub> (`indicators-kw`) are done: the whole agreed order of step B. Still open: the diagnostic reports and the marking guidelines The diagnostic reports are still to read |
| 5 | Every topic with graphs | Recreate the graph, as in item 1: projectiles and the others | 26 December 2026 | Built: projectiles (`projectile-recreate-graph`), reaction rates (`rate-recreate-graph`), the photoelectric effect (`photoelectric-recreate-graph`), generators (`generator-recreate-graph`) and energy of a reaction (`energy-recreate-graph`): all the topics marked "Often". Every topic marked "Sometimes" is built too, on 28 December 2026: Maxwell–Boltzmann curves, circuits, momentum, Doppler, friction, electrostatics, the titration curve, vapour pressure, copper refining and work and energy |
| 6 | Organic chemistry, question 2 | Complete the table: names, formulae, series, forces, isomers | 27 December 2026 | Built: `organic-passports` (ten fields, one given, in all three ways, and names built from tiles) and `organic-draw-structure` (draw from a name, and draw isomers, with Not possible). The exam table with letters is `exam-organic-table`. Against the clock added on 28 December 2026 |
| 7 | Organic chemistry, question 3 | Explain boiling point, melting point and vapour pressure, point by point | 27 December 2026 | Built (`organic-four-steps`): the four steps, an answer to mark, heating to see which compound boils first, help that fades, and the data round |
| 8 | Organic chemistry, question 4 | Organic reactions made simple: Add, Take out, Swap | 27 December 2026 | Built: three moves and the base twins (`organic-three-moves`), the detective board (`organic-detective`) and the equation builder (`organic-equations`) |

## Where learners lose marks in Paper 2

The Department's diagnostic reports give the average mark for each question, and the mistakes that markers saw. The averages come
from samples of scripts, so use them to compare questions and not as exact national results.

| November paper | Q2 naming | Q3 physical properties | Q4 organic reactions | Q7 acids and bases |
| --- | --- | --- | --- | --- |
| 2020 | 57 % | 50 % | 46 % | 37 % |
| 2021 | 63 % | 49 % | 34 % | 46 % |
| 2022 | 50 % | 58 % | 50 % | 54 % |
| 2023 | 53 % | 51 % | 48 % | 40 % |
| 2024 | 65 % | 60 % | 49 % | 41 % |
| 2025 | 49 % | 55 % | 43 % | 35 % |
| **Mean** | **56 %** | **54 %** | **45 %** | **42 %** |

The reports are at https://www.education.gov.za/Resources/Reports.aspx ("Diagnostic Report", the book or part with Physical
Sciences). Read them for every topic before its item is built.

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
| What learners got wrong | From the marking guidelines, and the DBE diagnostic reports (see "Where learners lose marks") |

Then answer with counts and graphs: which ideas come every year, how many marks each is worth, which come together in one question,
what is new since 2021, and what was never asked. Each count must be checked a second time against the papers. Rank the work by
marks × how often × how badly it is answered. Show the owner a one-page summary and agree on the list before building. The table
holds our own words only: no text, diagrams or values from a paper.

**Done on 28 December 2026.** `docs/exam-scenarios/acids-subquestions.md` has the 104 sub-questions of 17 sittings (June 2018 to
November 2026), the counts, and a ranking for the owner to agree. The marking guidelines and the diagnostic reports are not read yet,
so the mistakes column is empty and the cognitive levels are our estimate.

### Step B. A path for the learner

Every line of the guidelines on acids and bases is in one of these steps. "To add" is our first idea; the data decides.

| Step | Lines of the ATP and guidelines | We have | To add |
| --- | --- | --- | --- |
| 1 | Arrhenius and Lowry–Brønsted definitions | `neutralisation`, `exam-acids-antacid`, `exam-acids-limestone`, `acids-definitions` | Done: `acids-definitions` |
| 2 | Ionisation and dissociation equations; monoprotic and diprotic acids | `neutralisation`, `exam-acids-water` | **Acid builder**: choose an acid, let it give its protons to water one at a time, and write each equation. Monoprotic and diprotic side by side |
| 3 | Conjugate pairs; ampholytes | `neutralisation`, `exam-acids-water`, `exam-acids-cleaner`, `acids-pairs` | Done: `acids-pairs` |
| 4 | Strong or weak, against concentrated or dilute | `strong-weak-acids`, `exam-acids-lamps`, `acids-strength` | Done: `acids-strength` |
| 5 | K<sub>a</sub> and K<sub>b</sub>; pH, conductivity and reaction rate compared | `ph-scale`, `strong-weak-acids`, `exam-acids-lamps` | Equal concentrations of HCl, H₂SO₄ and CH₃COOH: predict the order of the pH |
| 6 | Auto-ionisation, K<sub>w</sub>, the pH scale | `ph-scale`, `exam-acids-water`, `indicators-kw` | Done: `indicators-kw` |
| 7 | pH of strong acids and strong bases | `ph-scale`, `exam-acids-mixture`, `exam-acids-barium`, `ph-trainer` | Done: `ph-trainer` |
| 8 | Neutralisation equations | `neutralisation` | Practice with the reactions listed in the guidelines |
| 9 | Hydrolysis of salts | `hydrolysis-salts`, `exam-acids-cleaner`, `exam-acids-limestone`, `acids-pairs` | Done: `acids-pairs` |
| 10 | Titration: indicator, end point and equivalence point, apparatus, standard solution, calculation, purity | The four titration labs, `titration-extras` | Items 2 and 3, and `titration-extras` |
| 11 | Excess: concentration or pH after mixing | `exam-acids-mixture`, `exam-acids-barium`, `excess-trainer` | Done: `excess-trainer` |

The path ends with **exam practice**: new questions in the proportions that the data shows, marked like the NSC, with stars for each
step and a list of what to practise again.

**Stay inside the scope.** pH calculations are for strong acids and strong bases. For weak ones, learners compare and interpret
K<sub>a</sub> and K<sub>b</sub>. Check at step A what the papers do beyond this.

**Order agreed on 28 December 2026**, from the counts of step A: the excess trainer, the pH trainer, the titration extras (dilution
before titrating, water of crystallisation, reading a burette, errors), a drill of the nine definitions, the strength board, hydrolysis
and conjugate pairs, then indicators and K<sub>w</sub>.

**Done on 28 December 2026: the excess trainer** (`excess-trainer`). An acid in a beaker meets a base solution or a solid. A board on
the wall shows the H₃O⁺ that the acid can give (red) against what the other reactant can take (blue); the part that sticks out (orange)
is what is left, and the pH meter reads the mixture. The learner chooses the unknown (the pH of what is left, a starting
concentration, a mass, a percentage or a metal) and a monoprotic or diprotic acid, and gets new numbers each time. The questions use
the same five steps: a worked solution with gaps, then the pH with H₂SO₄ left over, the pH with Ba(OH)₂ left over, and four backwards
problems (a concentration from the final pH, a mass from a back titration, a percentage with only a sample of a flask titrated, and the
molar mass of a carbonate from the pH, with the metal to name). Each learner gets their own numbers; every slip has its own answer.

**Done on 28 December 2026: the pH trainer** (`ph-trainer`). A ladder of four boxes on the wall: c, then [H₃O⁺] or [OH⁻] (× 2 for
H₂SO₄ and Ba(OH)₂), then K<sub>w</sub> for a base, then the pH. Forwards the learner fills it from c to the pH; backwards from the
pH that the meter reads down to c, with the inverse of each step on the arrows. Questions: the ladder for Ba(OH)₂ with gaps, the pH of
H₂SO₄ and of NaOH, c of HCl from its pH, [OH⁻] from a pH, c of Ba(OH)₂ and of H₂SO₄ from the pH, and HCl against H₂SO₄ at the same
concentration.

**Done on 28 December 2026: the titration extras** (`titration-extras`), in four parts on one bench. Diluted first: 25 cm³ of an
acid is made up to 250 cm³ and 25 cm³ of it is titrated, so the stock is ten times the answer. Water of crystallisation: oxalic acid
crystals are weighed, made up to 250 cm³ and titrated, for M and then x. Burette readings: the volume is final minus first. Mistakes:
six common ones, each run on the bench, with a bar for the true volume and one for the volume with the mistake, and whether the
answer comes out higher, lower or the same.

**Done on 28 December 2026: the definitions drill** (`acids-definitions`). Sixteen definitions of the guidelines in three groups, in
our own words with the key words in orange, and how often each was asked from 2018 to 2026. Hide the key words to test, or press Test
me for one of the nine that the papers asked. A question with two gaps for each of the nine, and one on strong against concentrated.

**Done on 28 December 2026: the strength board** (`acids-strength`). Sort the twelve acids and bases of the guidelines into strong
acid, weak acid, strong base and weak base, with a reason for each mistake; place eight solutions on a board of strength against
concentration; and close the switch on 0,1 mol·dm⁻³ HCl, H₂SO₄ and CH₃COOH to see the lamps follow the ions. A table of K<sub>a</sub>
values backs questions on the stronger acid, the stronger conjugate base, the brightest lamp and the lower pH.

**Done on 28 December 2026: conjugate pairs, ampholytes and salts** (`acids-pairs`). Label the four species of eight equations and see
the two pairs joined on the board; let five ampholytes react with an acid and with a base; dissolve eight salts, predict and measure
the pH, and see the equation of the ion that reacts with water. Questions on the roles, a conjugate, finding and writing an
ampholyte, the pH of a salt with its reason, the hydrolysis equation and the salt at the equivalence point.

**Done on 28 December 2026: indicators and K<sub>w</sub>** (`indicators-kw`). An indicator as the equilibrium HIn ⇌ In⁻ + H₃O⁺: add
acid or base a drop at a time and watch the two colours on the board, with Le Chatelier's principle in each message. Warm pure water
from 10 to 60 °C and read K<sub>w</sub>, [H₃O⁺] and the pH, which drops while the water stays neutral. Choose an indicator from a table of
ranges and the pH at four equivalence points. These are the two ways that the papers of 2026 asked for the first time.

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
| Energy of a reaction | Potential energy graph; Maxwell–Boltzmann curves | Exothermic or endothermic, activation energy, catalyst, temperature. A catalyst moves the E<sub>a</sub> line; a higher temperature changes the curve | Often | `energy-profile`; built: `energy-recreate-graph`, `maxwell-recreate-graph` |
| Photoelectric effect | E<sub>k(max)</sub> against frequency | The metal moves the intercept. The gradient is always h. Brighter light changes nothing on this graph | Often | `photoelectric` |
| Generators | Emf against time | Speed changes the height and the period. Field and turns change only the height. Starting position; slip rings or commutator | Often | `ac-dc-generator` |
| Momentum | Velocity or momentum against time; force against time | Masses, velocities, contact time. The area under F–t is the impulse | Sometimes | `momentum-change`; built: `momentum-recreate-graph` |
| Electric circuits | Potential difference against current | Emf is the intercept; internal resistance is the size of the gradient | Sometimes | `internal-resistance`; built: `circuit-recreate-graph` |
| Doppler effect | Detected frequency against time, or against speed | Speed, frequency of the source, moving nearer or away | Sometimes | `exam-siren-drives-past`; built: `doppler-recreate-graph` |
| Newton's laws | Friction against applied force | Mass and surfaces, up to the moment of slipping and after it | Sometimes | `newton-friction`; built: `friction-recreate-graph` |
| Electrostatics | Field or force against distance, or against 1/r² | Size of the charge | Sometimes | `exam-field-distance`; built: `field-recreate-graph` |
| Work and energy | Kinetic and potential energy against time or height | Height, mass, friction on or off | Sometimes | built: `slope-recreate-graph` |
| Organic molecules | Vapour pressure against temperature; heating curve | The compound: chain length, branches, functional group | Sometimes | `heating-curve`; built: `vapour-recreate-graph` |
| Electrochemistry | Emf against concentration; mass of an electrode against time | Concentrations; current | Sometimes | `cell-goes-flat`; built: `plating-recreate-graph` |
| Acids and bases | pH against volume of base | Strong or weak, concentration, which one is in the burette | Rare | `indicator-choice`; built: `ph-recreate-curve` |

**Take care.**
- One graph can have more than one correct setting. A v–t graph, for example, does not show the starting height unless the ball lands.
  Ask only for what the graph can show, or accept every correct answer.
- Count the past questions again, for each sub-question, before the order is final (the method of item 4, step A).

**Suggested order:** the shared graph screen with chemical equilibrium (item 1), then projectiles, then the other topics marked
"Often", then the rest.

**Built on 27 December 2026: projectiles** (`projectile-recreate-graph`). Position–time and velocity–time graphs of a ball launched
from a tower. The learner sets the positive direction, the zero point (on position graphs only, because a velocity graph doesn't
show it), how the ball starts, the height of 10, 15 or 20 m, and the bounce. The settings that a round gives are shown but
locked. Levels: one setting, then two, four and all five, then a graph with points P, Q and R. A test checks that no other launch
gives the same graph. Still to do here: the other topics marked "Often", and acceleration–time graphs, which show too little
to set a launch from (they are asked about in a question).

**Built on 27 December 2026: reaction rates** (`rate-recreate-graph`). The volume of hydrogen against time for zinc and acid. The
learner sets the form and mass of the zinc and the concentration and temperature of the acid. The acid is always in excess, so the
flat part shows the zinc, and the start gradient shows the rate. Levels: one setting at a time, then two, then all four. Several
settings can give the same rate, so every setting that makes the same graph is accepted.

**Built on 27 December 2026: the photoelectric effect** (`photoelectric-recreate-graph`). E<sub>k(max)</sub> against frequency. The
learner picks the metal, which moves the threshold frequency, and the brightness, which changes nothing on this graph; either
brightness is accepted.

**Built on 27 December 2026: generators** (`generator-recreate-graph`). Emf against time. The learner sets slip rings or a split
ring, the speed, the turns, the field and the position of the coil at the start. The speed changes the period and the peak; the
turns and the field change only the peak, so they can stand in for each other, and every setting that makes the same graph is
accepted.

**Built on 27 December 2026: energy of a reaction** (`energy-recreate-graph`). A potential energy diagram. The learner sets ΔH, the
activation energy and the catalyst; a catalyst lowers the peak by 40 kJ·mol⁻¹ and leaves ΔH as it is, so it can stand in for a
lower activation energy. A reaction whose peak is not above the products is refused. The topics marked "Sometimes" followed on
28 December 2026; see below.

**Added on 29 December 2026, at the owner's request: colours on structural formulas.** Where a structure is shown to teach, the
atoms and bonds of the functional group are drawn in magenta and the branches (carbon atoms off the main chain, with their H atoms)
in orange, with a key under the formula. It is on in `organic-draw-structure`, `organic-passports`, `exam-organic-branch`, and in
`exam-organic-carbonyl` once the group is known. It stays off where finding the group or the chain is the learner's task, as in
`name-the-molecule`.

**Added on 29 December 2026, at the owner's request: the functional group as a structural formula** in `molecule-builder`. A card
beside the model draws the group with open bonds and names it (formyl, carbonyl, carboxyl, hydroxyl, ester group, C=C, C≡C, halogen),
because papers ask for the structural formula of the functional group.

## Items 6 to 8: what the organic questions ask

Based on 13 sittings read in full with this purpose (November 2019 to June 2026), marking guidelines of the newest ones, and six
diagnostic reports (2020 to 2025). `python3 tools/exam_marks.py` prints the counts; every question adds up to its total in the
paper. The coding was done once: check it again before building. Older sittings are in `docs/exam-scenarios/organic.md`, by kind
of scenario only.

**Questions 2, 3 and 4 together are about 49 of the 150 marks of Paper 2, almost a third.** Definitions alone are about 4 marks in
each paper, and markers take off a mark for each key word that is missing.

**Built on 28 December 2026: Maxwell–Boltzmann curves** (`maxwell-recreate-graph`). The number of particles against their kinetic
energy, with the activation energy marked. The learner sets the temperature (the peak drops and moves right, and the area stays the
same), the amount of gas (the area) and the catalyst (only the E<sub>a</sub> line moves). Each graph has one setting. After a match the
learner says what the area to the right of E<sub>a</sub> shows and why heating speeds up a reaction.

**Built on 28 December 2026: emf and internal resistance** (`circuit-recreate-graph`). The potential difference across a battery
against the current. The learner sets the emf (where the line meets the V axis), the internal resistance (the size of the gradient)
and the smallest resistance of the rheostat (where the line ends). Each graph has one setting. After a match the learner says what the
intercept and the gradient mean.

**Built on 28 December 2026: force against time in a collision** (`momentum-recreate-graph`). The force of a wall on a 0,5 kg ball.
The learner sets the speed before and the bounce (the area, which is the impulse) and the padding of the wall (the contact time: the
same impulse spread over longer has a lower peak). A ball that stops from 4 m·s⁻¹ and one that bounces back from 2 m·s⁻¹ give the
same graph, so every setting that makes the graph is right.

**Built on 28 December 2026: an ambulance drives past** (`doppler-recreate-graph`). The frequency heard beside a road against time.
The learner sets the siren (the middle of the drop), the speed (how far the frequency moves up and down) and where the listener stands
(how sharp the drop is). Each graph has one setting. Questions on the frequency as it approaches, and the speed from the high and low
frequencies.

**Built on 28 December 2026: friction against the pull** (`friction-recreate-graph`). Friction rises with the pull, drops when the
block slips, and stays flat. The learner sets the block, the surface (the ratio of the peak to the flat part is μs ÷ μk) and a mass
on top. A 2 kg block alone and a 1 kg block with 1 kg on top make the same graph, because only N counts.

**Built on 28 December 2026: field against 1/r²** (`field-recreate-graph`). A straight line through the origin with gradient kQ. The
learner sets the charge, whether a neutral sphere of the same size touched it first (half the charge), and how close the probe goes
(where the line ends). A 4 nC sphere that was touched makes the same graph as a 2 nC one.

**Built on 28 December 2026: a titration curve** (`ph-recreate-curve`). pH against the volume of 0,1 mol·dm⁻³ NaOH, worked out from
the balance of charges in the flask. The learner sets the acid (HCl or CH₃COOH), its concentration and its volume. A weak acid starts
higher, rises gently with pH = pK<sub>a</sub> halfway, and has its equivalence point above 7; the steep part is where caVa = cbVb.

**Built on 28 December 2026: vapour pressure and boiling point** (`vapour-recreate-graph`). The vapour pressure of an organic liquid
against temperature, with the line at 101,3 kPa. The learner sets the series (alkane, aldehyde or alcohol: the kind of force), the
chain length and a methyl branch. Eighteen compounds, each with its own graph; the hints go from the biggest effect to the smallest.


**Built on 28 December 2026: the mass of an electrode in copper refining** (`plating-recreate-graph`). The mass of one copper
electrode against time. The learner sets which electrode is weighed (the cathode gains, the anode loses), the current (the
gradient, from m = MIt ÷ 2F) and when the current is switched off (the line goes flat). The board now stands on the bench when
its axis starts above zero; the Doppler graph uses this too.

**Built on 28 December 2026: energy of a trolley down a slope** (`slope-recreate-graph`). Ep and Ek against the distance down a
30° slope, from rest. The learner sets the height of the top, the mass and the friction. Ep falls from mgh to zero at the bottom;
Ek rises as (mg sin 30° − f) × distance, so friction makes it end below mgh. With this, every "Sometimes" topic of item 5 is built.

## 6. Organic question 2: complete the table

**What the owner asked for.** "Another kind of assessment that requires a learner to complete a table of different organic
compounds", with the columns: IUPAC name, structural formula, condensed structural formula, saturated or unsaturated, homologous
series, type of intermolecular force, general formula, and structural isomer (whichever is possible: functional, chain, positional).

**The pattern in question 2** (about 19 marks). In 12 of the 13 sittings it starts with a table of 5 to 8 compounds with letters, and each
compound is shown in a different way: a name, a structure, a condensed or a molecular formula. So the owner's table is the
question itself, turned around.

| What is asked | Share of the marks | Sittings of 13 |
| --- | --- | --- |
| IUPAC name from a structure | 30 % | 13 |
| Isomers: find, draw or name one | 21 % | 13 |
| Draw a structure from a name or condensed formula | 9 % | 9 |
| Definitions (unsaturated, functional isomer, hydrocarbon) | 9 % | 8 |
| Homologous series, functional group, general formula | 7 % | 9 |
| Find a compound in the table, such as an alcohol or an unsaturated one | 6 % | 9 |
| Empirical or molecular formula, volumes of gas | 7 % | 5 |
| Combustion equation; primary, secondary or tertiary; making an ester | the rest | |

**What learners get wrong**, from the reports:
- Hyphens and commas in names; numbering from the wrong end; substituents not in alphabetical order.
- Giving the halogen preference over an alkyl group. All substituents count the same.
- Numbers where none belong (butan-1-al), and "butan-2-ene" for but-2-ene.
- Reading condensed formulae, such as (CH₃)₂ or (CH₂)₃. The reports say: change it to a structural formula first.
- They can define functional isomers but can't find them. They draw the same molecule turned around and call it an isomer.
- The name of the series in the place of the functional group: ketone for carbonyl, alcohol for hydroxyl.
- Missing H atoms or bonds; more or fewer than four bonds on a C atom.

**Suggested design: "Molecule passports".** Each compound is a card with its 3D molecule and the owner's eight fields.

1. **One field is given, and the learner fills in the rest.** Every time another field is given, so that learners practise in all
   directions: from name to structure, from condensed formula to name, and so on.
2. **Names are built from tiles or typed**, with hyphens and commas, and each kind of mistake has its own hint.
3. **Structures are drawn on a grid.** Each C atom shows how many of its four bonds are used.
4. **Isomers are drawn.** The program names the drawing. If the name is the same, it turns the two molecules until they fit on each
   other: "This is the same molecule." "Not possible" is a right answer when no isomer of that kind exists.
5. **Levels**: one card with help; a table of six cards with gaps; then an exam table with letters and questions, against the clock.

**Fields to add to the owner's eight**, because the papers ask them: the name of the functional group; the molecular formula; and
primary, secondary or tertiary for alcohols and haloalkanes.

**Take care.**
- Saturated means no multiple bonds **between C atoms** in the chain (exam guidelines). An aldehyde with C=O is saturated.
- Forces: London only for alkanes, alkenes and alkynes; also dipole–dipole for haloalkanes, aldehydes, ketones and esters; also
  hydrogen bonds for alcohols (one site) and carboxylic acids (two sites). The field asks for the strongest one, and then for all.
- Functional isomers in CAPS: aldehyde with ketone, carboxylic acid with ester. Limits: 8 C atoms, three alkyl groups (methyl or
  ethyl), no rings.
- A table of eleven columns doesn't fit on a phone. Show one card at a time there, and the full table on a wide screen.

**Built on 28 December 2026: against the clock** (in `organic-passports`, mode *Against the clock*). Six new passports in 12 minutes,
with no hints. Each passport is handed in once and marked field by field. At the end, or when the time is up, the learner sees the
score and the fields to practise again, most missed first. A round records nothing in the table; practice does.

**Use what exists.** The naming code of `name-the-molecule` already names a drawn molecule; `molecule-builder` makes the models and
isomers; `exam-organic-table` and `exam-organic-carbonyl` are the exam step.

## 7. Organic question 3: explain a physical property, point by point

**What the owner asked for.** "Physical properties that determine the b.p., m.p., v.p. of organic compounds": "train learners to know
the general point forms which need to be identified when answering questions in these sub-questions."

**The pattern in question 3** (about 12 marks).

| What is asked | Share of the marks | Sittings of 13 |
| --- | --- | --- |
| **Explain** a difference or a trend | **41 %** | **13** |
| Define boiling point, vapour pressure, melting point or homologous series | 15 % | 13 |
| Choose or read a value, a curve or a phase | 12 % | 9 |
| Name a compound from the data | 8 % | 5 |
| Variables, and why a comparison is fair | 6 % | 7 |
| Name or compare a force | 5 % | 4 |
| Trend or conclusion | 5 % | 5 |
| Another air pressure or temperature; draw a curve | 3 % | 4 |
| Homologous series, functional group or a structure | the rest | |

**The points that earn the marks.** The explanations are marked in the same way year after year, and the diagnostic reports of 2021 to
2025 ask teachers to teach these steps:

| Step | Same homologous series | Different homologous series |
| --- | --- | --- |
| First ask | What changed: chain length or branches? | What changed: the functional group |
| 1. **Structure or type** | Compare the chain length, branches or surface area | Name the strongest force in **each** compound |
| 2. **Strength** | Whose intermolecular forces are stronger? | Whose intermolecular forces are stronger? |
| 3. **Energy** | Who needs more energy **to overcome the intermolecular forces**? | The same |
| 4. **Property** | So the boiling or melting point is higher, or the vapour pressure is lower | The same |

An alcohol and a carboxylic acid both have hydrogen bonds. There, step 1 is the number of sites: one against two or more.

**What learners get wrong**, from the reports:
- "Breaking bonds". Say "overcoming intermolecular forces". This costs marks every year.
- "The molecule is stronger". The **forces** are stronger.
- They name the forces but don't compare them, or leave out the energy.
- With three compounds they write "stronger" and not "strongest".
- Key words missing in definitions: temperature, equilibrium, closed system.
- Negative temperatures: −90 °C is lower than −70 °C.
- A conclusion the wrong way round, or "directly proportional" when the line doesn't pass through the origin.

**Suggested design: "Four steps to full marks".**

1. **Spot what changed.** Two or three molecules appear. The learner says what is different and what is the same (the controlled
   variable).
2. **See it.** The molecules lie against each other; the learner pulls them apart and feels the difference in energy. Then they boil
   or evaporate in closed flasks.
3. **Build the answer.** The learner fills the four steps with word cards: stronger or strongest, overcome or break, force or bond.
   Each step gets its tick, as in a marking guideline, and a wrong card gets the reason why it costs a mark.
4. **Mark somebody else.** An answer of an imaginary learner has one mistake. Find it and correct it.
5. **Less help each time**: all steps shown, then only their names, then an empty page. At the end the learner writes the answer on
   paper and ticks it off against the four steps.
6. **Data round**: a table or graph with the short questions: phase, variables, conclusion, which curve, another air pressure.

**Use what exists.** `intermolecular-forces`, `boiling-points`, `heating-curve`, `exam-organic-forces`, `exam-organic-branch`.

## 8. Organic question 4: organic reactions made simple

**What the owner asked for.** "Same with question 4: organic reactions. Go through question 4 from previous questions to see the
pattern", and "come with your own approach that can simplify things for them."

**The pattern in question 4** (about 17 marks). Usually a flow diagram or a chain of reactions with unknown compounds. This is the
organic question with the lowest average.

| What is asked | Share of the marks | Sittings of 13 |
| --- | --- | --- |
| Balanced equation with structural or condensed formulae | 25 % | 9 |
| Type of reaction, often two terms | 15 % | 13 |
| IUPAC name of an unknown compound | 14 % | 11 |
| Structure of an unknown compound | 13 % | 10 |
| Condition, catalyst or method | 10 % | 11 |
| Inorganic reactant or product | 5 % | 8 |
| Definitions, cracking formulae, primary or tertiary, bromine water, combustion | the rest | |

| Reaction | Sittings of 13 |
| --- | --- |
| Haloalkane to alcohol (hydrolysis) | 10 |
| Haloalkane to alkene (dehydrohalogenation) | 10 |
| Alkene with a hydrogen halide; cracking | 6 each |
| Ester; alcohol to alkene; alkene with hydrogen; alkene with bromine | 5 each |
| Alkane with a halogen; alkene with water | 4 each |
| Alcohol with a hydrogen halide; combustion | 2 each |

**The big find: a haloalkane with a strong base was in all 13 papers.** The same two chemicals give two different products, and only
the condition decides: dilute and mild heat, or concentrated and heat. The reports mention lost marks on these conditions again
and again, because learners leave out "dilute", "concentrated" or "strong".

**What else learners get wrong**, from the reports:
- They start a flow diagram at the first arrow. Often the key is in the middle or at the end.
- They write the wrong kind of formula: structural, condensed or molecular.
- Hydrolysis, hydration and hydrogenation are mixed up. So are halogen, halide and haloalkane.
- The equation has no arrow, or no inorganic reactant or product, or shows the minor product.
- The definition of cracking: **longer** chain **hydrocarbons** broken into **shorter, more useful** molecules. This part of November
  2024 had an average of 28 %.

### Our approach: three moves and a detective

**1. Three moves, and look only at the C–C bonds.** Every reaction in the flow diagrams is one of these, except the ester (Join) and
combustion (Burn).

| Move | What happens to the molecule | Exam word | Products |
| --- | --- | --- | --- |
| **Add** | C=C becomes C–C. Two pieces click on | Addition | One |
| **Take out** | C–C becomes C=C. A small molecule leaves, or a long chain breaks | Elimination | Two or more |
| **Swap** | Stays saturated. One piece changes places | Substitution | Two |

So the learner asks: "Was it saturated before? Is it saturated after?" Unsaturated to saturated is addition; saturated to unsaturated
is elimination; saturated to saturated is substitution. **The second term comes from the piece**: hydrogen is hydrogenation, water is
hydration, a halogen is halogenation, HX is hydrohalogenation. With "de-" in front, the same piece is taken out.

**2. The base twins.** Two flasks with the same haloalkane and NaOH stand side by side. **Dilute** has plenty of water: swap, and an
alcohol forms. **Concentrated** and hot: take out, and an alkene forms. The learner runs both until the pair is easy to remember.

**3. The detective method for flow diagrams.**
1. Read the whole diagram first. Mark every box that you know.
2. Write the homologous series on each box, from the formula, the name or the condition.
3. Count the C atoms. The number stays the same, except in cracking and esters.
4. Start where you know most, and go forwards or backwards.
5. Name the move on each arrow, and then its condition.
6. Look at the question again: structural, condensed or molecular formula? Major product? Arrow and inorganic product written?

**4. Major product**, with one picture for each. Adding HX or H₂O: the H atom goes to the C atom of the double bond that already has
more H atoms. Taking out: the double bond forms towards the C atom that has fewer H atoms.

**Suggested activities**
- **Three moves**: the learner snaps pieces on and off a 3D molecule and names the move. Fast rounds follow.
- **Base twins**, as above.
- **Detective board**: a new flow diagram each time, made from the reaction map, with some boxes and arrows hidden. The learner solves
  it in any order. Each hint points to the next clue. It grows from two arrows to six.
- **Equation builder**: reactant + inorganic reactant → product + inorganic product, with the condition on the arrow, marked point by
  point as in the marking guidelines.

**Use what exists.** `reaction-map` has 12 reactions with reagents and conditions: hide parts of it for the detective board. Also
`cracking`, `alkane-alkene-bromine`, `esters`, `exam-organic-flow`, `exam-organic-major` and `exam-organic-cracking`.

**Take care.** Accept every condition and form of a name that the marking guidelines accept. Check the conditions against CAPS and the
guidelines, not against summaries: a table in the 2022 report gives an alkane as the product of dehydration, but it is an alkene.

### Order for items 6 to 8

Build the passports (item 6) first, because names and formulae are also needed in questions 3 and 4. Then the reactions (item 8),
where learners lose the most marks. Then the explanations (item 7), the smallest of the three. For learners the order is 6, 7, 8,
as in the paper. All three share one **exact words** trainer for definitions: the learner finds the missing key word, and sees which
mark it costs.
