# Grade 10 Mathematics lab: what the papers ask, and the build order

Checked on 1 January 2027 against the CAPS for Mathematics (Grades 10 to 12, section 4 gives the Grade 10 papers), the
2023/24 Annual Teaching Plan for Grade 10 (the DBE list of ATPs has no 2027 one for Mathematics), and 12 November papers
with memos: Paper 1 from 2018, 2019, 2022, 2024 (two) and 2025; Paper 2 from 2019, 2020, 2022, 2024 (two) and 2025
(Eastern Cape, Gauteng and North West provincial papers, and school papers). Grade 10 has no national diagnostic report, so the
mistakes come from the memos' notes and from the Eastern Cape chief markers' reports on Grade 12, where they name Grade 10 work.
The words here are ours. The papers stay out of this repo.

## The papers

Each paper is 100 marks in 2 hours. Levels: knowledge 20%, routine 35%, complex 30%, problem solving 15%.

| Paper 1 | CAPS | Papers (average) | Paper 2 | CAPS | Papers (average) |
| --- | --- | --- | --- | --- | --- |
| Algebra, exponents, equations, inequalities | 30 | 34 | Trigonometry | 40 | 40 |
| Functions and graphs | 30 | 29 | Euclidean geometry | 30 with measurement | 20 |
| Number patterns | 15 | 12 | Statistics | 15 | 17 |
| Probability | 15 | 13 | Analytical geometry | 15 | 15 |
| Finance and growth | 10 | 11 | Measurement | (in the 30) | 8 |

## Clusters (question kinds that are asked the same way)

Paper 1
- Factorising: common factor, difference of squares, trinomials, grouping (with a change of sign), sum and difference of cubes. Every paper, 6 to 9 marks.
- Algebraic fractions: multiply, divide, add with a lowest common denominator, cubic denominators. Every paper, 4 to 5 marks.
- Exponents: simplify with prime bases, factorise out a power, rational exponents. Every paper, 5 to 8 marks.
- Equations: quadratic by factors, linear with fractions, literal (change the subject), exponential with the same base, x^(3/2) = k. 8 to 12 marks.
- Simultaneous linear equations, and word problems (banknotes, ages). 4 to 8 marks.
- Linear inequalities: reverse the sign, interval notation, number line, count the integers. 3 to 5 marks.
- Numbers: surd between two integers, recurring decimal to a fraction, undefined or non-real. Some papers, 3 to 7 marks.
- Linear patterns from numbers or pictures (dots, squares, matches): next terms, T_n, a term, which term equals or first passes a value. 10 to 16 marks.
- Parabola y = ax² + q, hyperbola y = a/x + q, exponential y = a·b^x + q, line: sketch, find a, b, q, m, c, asymptotes, domain, range, axes of symmetry of the hyperbola.
- Reading two graphs: f = g, f > g, f·g ≤ 0, x·f(x) ≥ 0, a vertical or horizontal length, where a point lies on both.
- Transformations with a and q only: −f(x), f(x) + k, reflection in an axis, the new equation and range.
- Finance: simple against compound growth, hire purchase (deposit, balance, simple interest, insurance each month), inflation and population growth, exchange rates, n in months or quarters.
- Probability: two- and three-set Venn diagrams with counts or probabilities and an unknown x; P(A or B), P(only A), P(neither), P(A′); mutually exclusive and complementary tests; relative frequency.

Paper 2
- Trigonometry ratios: sin, cos, tan and the reciprocals from a triangle; a ratio given, the others by a sketch in the right quadrant (x, y, r with signs); special angles without a calculator. About 20 marks.
- Trigonometric equations for 0° to 90°: sin θ = k, 2cot 2θ = 3, 7 sec x − 11 = 0, with the angle halved at the end. About 6 to 9 marks.
- Two dimensions: angles of elevation and depression, two right triangles with a common side, the difference of two distances. 6 to 15 marks.
- Graphs of y = a sin x + q, a cos x + q, a tan x + q: a and q, amplitude, period, range, intervals, number of solutions, a reflection. 8 to 17 marks.
- Euclidean geometry: angles with reasons; properties and tests of the special quadrilaterals; proofs that the opposite sides, opposite angles and diagonals of a parallelogram behave as they do (congruent triangles); the midpoint theorem and its converse with lengths in x; riders that prove a parallelogram, rectangle, rhombus or kite.
- Statistics: mean, median, mode, quartiles, interquartile range, five-number summary, box and whisker, skewness, stem and leaf; grouped data: estimated mean with midpoints, modal class, median and percentile class from cumulative frequency, histogram and frequency polygon; a missing value from a mean.
- Analytical geometry: distance in surd form, midpoint and a missing end, gradient, parallel and perpendicular, collinear points, proving a right angle, kite or parallelogram, area of a triangle.
- Measurement: surface area and volume of prisms and cylinders, pyramids (square or equilateral base) and cones with the slant height, spheres; a dimension multiplied by k; composite solids (a hole cut out, an open cylinder).

Some provincial papers ask things outside the Grade 10 CAPS (similar triangles, sin 2x graphs, sin(x + y)). The lab follows the CAPS.

## Mistakes to build into the hints

Sign left the same when dividing an inequality by a negative; endpoints wrong when counting integers; one root of a quadratic only;
multiplying out an equation that was already factorised; adding powers wrongly (2^x + 2² is not 2^(x+2)); roots not written as powers;
range that includes the asymptote; brackets of an interval; term number n mixed up with the term T_n; n in years when the rate is monthly
or quarterly; a monthly fee added before dividing; interest on the cash price instead of the balance; middle region of a Venn diagram
not filled first; median position n/2 instead of (n + 1)/2; Q1 − Q3; a midpoint found by subtracting; the angle drawn in the wrong quadrant;
calculator in radians; 2θ not halved; a kite named with opposite equal sides; a geometry statement without a reason; assuming a midpoint
without checking; the radius taken as the diameter; an open cylinder given two ends; rounding before the last step.

## What the Grade 12 lab already has that fits Grade 10

On the Grade 10 shelf as they are, because every question in them is Grade 10 work: `algebra-tiles`, `simple-or-compound`,
`many-tries`, `kite-sticks` and `shape-prover` (`Grades.AlsoGrade10`). Others are close but ask some Grade 11 or 12 questions, so the
Grade 10 portions make their own versions: `power-blocks` (the k-method), `venn-field` (independent events), `box-and-whisker`
(outliers), `move-the-mean` (standard deviation), `histogram-to-ogive` (ogives), `town-map` (equations of lines), `unit-circle-wheel`
(angles past 90° from a ratio), `graph-shifter`, `compare-graphs`, `water-jet-parabola`, `hyperbola-share` and `exponential-pond` (the shift p).

The Grade 10 page is made with `web/build.sh publish-maths-10`. An item made for Grade 10 alone has the marker `IGrade10` and a topic
from `Grades.Grade10Topics`; it is kept out of the Grade 12 shelf, its stars and its mock papers.

## Build order (one portion at a time, tested and pushed)

0. Grade 10 shelf: a Grade 10 marker, the shelved items above, a publish target and a private preview page.
1. Trigonometry ratios board: reciprocals, special angles without a calculator, the sketch method with signs, equations for 0° to 90°.
2. Trigonometry in two dimensions: elevation and depression, two triangles with a common side.
3. Trigonometric graphs with a and q only.
4. Algebra workbench: factorising (with cubes) and algebraic fractions.
5. Equations and inequalities: linear, quadratic, literal, exponential, simultaneous, word problems, interval notation.
6. Functions with a and q: parabola, hyperbola, exponential and line, with reading two graphs.
7. Quadrilaterals and the midpoint theorem, with the three parallelogram proofs.
8. Statistics: grouped data and stem and leaf.
9. Analytical geometry proofs of shapes (mostly from the shelf).
10. Probability with mutually exclusive and complementary events (mostly from the shelf).
11. Linear number patterns from pictures.
12. Finance: hire purchase, inflation and exchange rates.
13. Measurement: solids, scaling by k and composite solids.
14. Grade 10 exam problems for each cluster, and Grade 10 mock papers of 100 marks with the CAPS weights and levels.
