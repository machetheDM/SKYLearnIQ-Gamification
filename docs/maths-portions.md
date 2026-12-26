# The next portions of the Mathematics lab

One line is one portion for one thread (see section 8 of `docs/mathematics-master-prompt.md`). Take the top open line of a topic. When it is merged, delete the
line. `docs/atp-coverage-maths.md` shows what is built: an id with a star is not.

## Notes for the exam problems, from threads that read the papers

**Algebra** (question 1 of all papers from 2019 to 2026 was read). Order: garden-path and two-pumps (in place of picture-frame; drafts are on the local branch
`drafts-algebra-exam`, never compiled), safe-depth, hidden-quadratic, surd-tiles, ladder-surd, two-paths, drone-net, digits-and-powers.

**Calculus** (Paper 1 from 2022 to 2026 was read). Order: first-principles with a small helper file, rules, tangent-road, cubic-graph, find-cubic, cubic-concave,
derivative-graph, water-tank, rectangle-under-curve with the shortest distance to a curve, motion, filling-dam. The papers also ask, so cover them somewhere:
f·f″ < 0; the largest vertical distance between f and f′; a line y = mx + t that cuts a cubic three times; a common tangent; distance from a given s′(t).

**Finance** (question 6 or 7 of all papers from 2019 to 2026 was read). Activities first: loan-offers (a balance scale that weighs two offers; it must ask for the
total interest paid on a loan, and name that in the coverage table), then pyramid-scheme. Then the exam problems. The same ideas return: finding r; n with logs; sinking funds; missed first
payments; the final payment; an extra payment that ends a loan earlier; withdrawals from a fund.

**Statistics.** Next: predict-or-not, then the exam problems. For a teacher to check: the prediction question of regression-line accepts answers within 0,6 cups, so that rounded and
unrounded a and b both earn full marks.

**Euclid** (questions 8 to 11 of the papers from 2022 to June 2026 were read). Activities first: similar-shadows (it has the last of the seven examinable proofs: equiangular triangles are
similar), then pythagoras-similar. Drafts of both, never compiled, are on the local branch `drafts-euclid` in `drafts/euclid`. A small activity kite-sticks, on the properties of quadrilaterals, is optional.
Prescribed proofs are Level 1, as the exam guidelines say. In a problem the learner can move the free points, and the sizes asked for stay hidden until Prove. The exam problems:

1 chord-lengths: water in a round pipe. Proof (midpoint), OM, depth, rising water on both sides of O, circle on OB, radius.  Nov 2023 Q8, Nov 2022 Q9
2 circle-angles: round window. Diameter, same segment, opp angles, centre, ext angle, equal chords, table of reasons.  Nov 2022 Q8, Jun 2026 Q9, Jun 2022 Q9
3 centre-proof: clock face. Proof, 30 degree hours, algebra with reflex angle, rhombus OAQB gives 60.  Nov 2025 Q9, Nov 2023 Q8
4 cyclic-proof: proof, trapezium in a circle in terms of x, AFOD cyclic by same seg.  Jun 2026 Q9, Jun 2023 Q9
5 tangent-chord: rope and pulley. Proof, two tangents, length, kite gives DB parallel to OS.  Jun 2023 Q8, Nov 2025 Q9
6 prove-cyclic: tangent and midpoint of chord; two altitudes.  Nov 2022 Q9, Jun 2026 Q10, Jun 2024 Q10
7 prove-tangent: AB parallel to the tangent at C, P on AB produced, CP cuts at Q: CA is a tangent to circle AQP, CA^2 = CQ.CP.  Nov 2023 Q10
8 proportion (merge with proportion-proof): farm with fences. Proof, EC, parallelogram DEFB, areas 2pq/(p+q)^2.  Nov 2024 Q10, Nov 2025 Q11, Jun 2023 Q8
9 similar-circle (merge with similar-proof): dam, tangent path and secant paths. Proof, PT^2 = PA.PB, second secant, areas.  Nov 2025 Q11, Jun 2025 Q10, Jun 2022 Q10
10 last-rider: bisector AD of angle A, tangent at D parallel to BC, AB.AC = AD.AE = AE^2 + BE.EC, DB^2 = DE.DA.  Nov 2024 Q11, Jun 2026 Q11, Nov 2022 Q10

**Probability** (the last question of the papers from 2022 to 2026 was read). Next: finish number-plates (`NumberPlates.cs` with its tests and models is written, but not listed in `ProbabilityMaths.cs`, and no pictures were
taken), then seats-in-a-row (models exist; words with repeated letters treated as the same and as different). Name the extra ATP points in the coverage table: why P(A and B) is taken away, three
events with an unknown x, proving independence, "at least one". Then the exam problems.

**Patterns.** Next: geometric-strips, the examinable proof of the geometric sum (the models PatternsMarket and PatternsRail exist). Then the exam problems; the papers must still be read as pictures.

**Analytical.** All activities are built. Next: the exam problems, beginning with triangle-farm. For a teacher to check: the gradient "not defined" table in triangle-lines, question 5, and R − r < MN < R + r in
two-circles, question 1.

**Trigonometry.** Next activities, one per portion: `tower-two-observers`, then `twelve-matches`. Then about 11 exam problems, `exam-trig-…`. No activity asks for a ratio in terms of a letter for a given angle, such as
sin 40° = p; `reduction-mirrors` has questions in terms of k that must be compared with it. Put it in `exam-trig-reduction`.

**Functions.** Next activities, one per portion: `compare-graphs` (a gannet on a line and a dolphin on a parabola; the learner marks where f ≥ g and where f·g < 0, the longest vertical distance, and f(x) = k; the models
FunctionsSea, FunctionsDolphin and FunctionsGannet exist), then `average-gradient-road` (the cable of a gondola is the average gradient; FunctionsPass and FunctionsGondola exist). Add a coverage row for the notation
f(−x), −f(x), f(x + a) and x = f(y). Then the exam problems. For a teacher to check: `log-ladder` says one step of magnitude is 10 times more shaking, which is true for shaking and not for energy.
