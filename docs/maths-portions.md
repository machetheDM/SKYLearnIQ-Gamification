# Portions of the Mathematics lab

Everything that was planned is built: 76 activities and 106 exam problems. `docs/atp-coverage-maths.md` shows what covers each line of the ATP. If more is needed, one line here is
one portion for one thread (see section 8 of `docs/mathematics-master-prompt.md`); delete the line when it is merged.

## Notes for the exam problems, from threads that read the papers

**Algebra** (question 1 of all papers from 2019 to 2026 was read, and 13 sittings from May/June 2018 to November 2025 were counted kind by kind: see `docs/exam-scenarios/maths-algebra.md`). All exam problems are built.

**Patterns** (13 sittings from May/June 2018 to November 2025 were counted kind by kind: see `docs/exam-scenarios/maths-patterns.md`). All exam problems are built.

**Functions** (13 sittings from May/June 2018 to November 2025 were counted kind by kind: see `docs/exam-scenarios/maths-functions.md`). All exam problems are built.

**Calculus** (Paper 1 from 2022 to 2026 was read, and 14 sittings from November 2016 to November 2025 were counted kind by kind: see `docs/exam-scenarios/maths-calculus.md`). All exam problems are built, with `exam-calculus-truck-and-tube` for a cost that depends on a speed and a tube rolled from a sheet.

**Finance** (question 6 or 7 of all papers from 2019 to 2026 was read, and 13 sittings from May/June 2018 to November 2025 were counted kind by kind: see `docs/exam-scenarios/maths-finance.md`). All activities are built. All exam problems are built. The same ideas return: finding r; n with logs; sinking funds; missed first
payments; the final payment; an extra payment that ends a loan earlier; withdrawals from a fund. For a teacher to check: the scale in loan-offers compares total rands only, and says that it leaves out that money now is worth more than money later. In pyramid-scheme, check the law (Consumer Protection Act, section 43, and 20% above the repo rate), and the figures of 63 million people and 8% a year at a bank. The number of payments (n with logs) and the balance are Level 3 in house-loan and Level 2 in exam-finance-home-loan: one of the two should change.

**Probability** (13 sittings from May/June 2018 to November 2025 were counted kind by kind: see `docs/exam-scenarios/maths-probability.md`). All exam problems are built.

**Statistics.** All activities are built. (questions 1 and 2 of the papers from November 2019 to June 2026 were read.) The exam problems, in this order:

All exam problems are built.

 For a teacher to check: the prediction question of regression-line accepts answers within 0,6 cups, so that rounded and
unrounded a and b both earn full marks. In predict-or-not, the y-intercept is explained although 0 km lies just outside the data.

**Euclid** (questions 8 to 11 of the papers from 2022 to June 2026 were read). All activities are built, except kite-sticks, a small optional one on the properties of quadrilaterals.
Prescribed proofs are Level 1, as the exam guidelines say. In a problem the learner can move the free points, and the sizes asked for stay hidden until Prove. The exam problems:


**Probability** (the last question of the papers from 2022 to 2026 was read). All activities are built. The exam problems, in this order:

All exam problems are built. Not placed: P(only A) from P(A and B) and P(only B) (November 2021, 4 marks).

**Patterns** (questions 2 and 3 of the papers from 2022 to 2026 were read). All activities are built. The exam problems, in this order:

All exam problems are built.

For a teacher to check in tile-border: 1.3 proves "increasing" with the first differences, where the November 2023 guideline uses the turning point or the derivative.

**Analytical.** All activities are built. The exam problems, in this order (question 4 of the papers from 2023 to 2026 was read):

All exam problems are built.

 For a teacher to check: the gradient "not defined" table in triangle-lines, question 5, and R − r < MN < R + r in
two-circles, question 1.

**Trigonometry** (questions 5 to 7 of the papers from 2022 to 2026 were read, and later every Paper 2 from 2018 to 2025: see docs/exam-scenarios/maths-trigonometry.md). All activities are built. The exam problems, in this order:

All exam problems are built.
Not placed yet: a long product of tan values (June 2025); sin 10° in k (November 2025); half angles in p with 45° (November 2024); 3 tan 4x = −2 cos 4x with "show that this is the only solution" (June 2023); an equation inside an arithmetic sequence (November 2025) or exponents with sin x < 0 (June 2026).

For a teacher to check: in trig-reduction, 3 marks for the half angle, and Level 3 for the 5-mark expression; in trig-general-solution, `k ∈ ℤ` is named in the feedback and takes no mark off, and there is no Level 4
question.

**Functions** (questions 4 to 6 of the papers from 2022 to 2026 were read). All activities are built. The exam problems, in this order:

All exam problems of the plan are built.

For a teacher to check: log-ladder says one step of magnitude is 10 times more shaking, which is true for shaking and not for energy. In functions-line-parabola, 1.7 has 2 marks because it uses 1.6. "Where is f increasing?" accepts x < p and
x ≤ p, as the guideline of May/June 2022 does; that of May/June 2026 (4.2) names only x < p.

## The check in step 5

218 points of the ATP, the Grade 11 work and the guidelines, and the 61 accepted reasons, were compared with the questions in the code. The gaps that were found are filled.
No point that is examined is without a question. Rows with "(activity only)" in the coverage table have no exam problem that asks them. The 13 Papers 1 and
the 13 Papers 2 from November 2019 to June 2026 were read by a program from scans, so a question in them can have been missed.

What could still be added, in small portions:

- Done: learners pick all 62 accepted reasons of section 4.1 as a right answer somewhere. The test "maths euclid: learners pick every accepted reason of section 4.1 as a right answer somewhere" keeps it so.
- Done: `exam-patterns-two-facts` 1.2 asks the full proof of the sum of a geometric series (4 marks, lines in order), as `geometric-strips` does.
- More questions of Level 1 for Calculus and Probability (see the table). Done so far: "Derivative of a cubic" (2 marks, Level 1) opens `exam-calculus-tangent-road` and `exam-calculus-cubic-concave`, is 1.2 of `exam-calculus-cubic-graph`, and is 1.1.2 of `exam-calculus-filling-dam` (`D'(t)`). "A rate read from the graph of f′" (1 mark) opens `exam-calculus-derivative-graph`. "Three independent events together" (2 marks, Level 1) is 1.4 of `exam-probability-rain-traffic`. "A probability from equal chances" (1 mark, Level 1) is 1.2 of `exam-probability-pin-codes` and of `exam-probability-seating`. "The complement of an event" (1 mark) is 1.1.1 of `exam-probability-events`. Other topics of Paper 1: 1.1 of `exam-patterns-diver-depth` (what makes a pattern quadratic), `exam-finance-home-loan` (the monthly rate) and `exam-algebra-surd-tiles` (the area of tile 1), 1 mark each.

### Marks of the exam problems

The paper asks 20 / 35 / 30 / 15 % at levels 1 to 4. The mock papers choose single questions, so they are nearer to that than this table. Since December 2026 a mock paper may be at most 3 marks from the 30 marks of level 1 (`PaperPlan.LevelTolerance`): 100 papers have 28,5 (Paper 1) and 30 (Paper 2) on average.

| Topic | Problems | Marks | In the paper | Level 1 % | Level 2 % | Level 3 % | Level 4 % |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Algebra | 9 | 179 | 25 | 12 | 25 | 45 | 19 |
| Patterns | 9 | 173 | 25 | 14 | 21 | 48 | 16 |
| Functions | 12 | 233 | 35 | 15 | 41 | 28 | 16 |
| Finance | 8 | 159 | 15 | 12 | 35 | 33 | 19 |
| Calculus | 14 | 284 | 35 | 9 | 37 | 42 | 12 |
| Probability | 9 | 179 | 15 | 12 | 30 | 41 | 16 |
| **Paper 1** | 61 | 1207 | 150 | 12 | 32 | 39 | 16 |
| Statistics | 7 | 129 | 20 | 22 | 29 | 40 | 9 |
| Analytical | 11 | 230 | 40 | 15 | 32 | 36 | 17 |
| Trigonometry | 14 | 270 | 50 | 13 | 24 | 49 | 14 |
| Euclid | 13 | 255 | 40 | 22 | 25 | 38 | 15 |
| **Paper 2** | 45 | 884 | 150 | 17 | 27 | 41 | 15 |
