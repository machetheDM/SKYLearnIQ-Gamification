# To do next: Grade 12 Physical Sciences virtual lab

Changes the owner asked for after using the lab. **Nothing here is built yet. Start an item only when the owner says so.**
Add new points at the end of the list, with the owner's words, and mark an item as done when it is online.

| No. | Topic | What | Asked on | Status |
| --- | --- | --- | --- | --- |
| 1 | Chemical equilibrium | Recreate the graph: practice on Le Chatelier's principle | 26 December 2026 | To do |

## 1. Chemical equilibrium: recreate the graph

**What the owner asked for.** "Create the practice work or tutorial for Le Chatelier's Principle application: here a learner is
given a sampled graph (i.e. for concentration/moles/rate vs time/progress) and now they are asked to recreate the same graph by
changing variables/factors in every disturbance time like the one in this image."

**Why.** "It teaches learners how to read, analyse and interpret the graphs and also understand better how this principle works."

**The image** was the Scene tab of `exam-equilibrium-three-changes` ("Three changes on one graph"): the given graph with
t₁, t₂ and t₃ on the upper screen, and the learner's own test on the lower screen. There the learner tries one change at a time,
and nothing checks whether the two graphs match. The new activity goes further: the learner builds the whole graph.

### Suggested design (to confirm when we build it)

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
