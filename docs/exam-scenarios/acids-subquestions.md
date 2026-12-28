# Acids and bases: every sub-question, counted

Step A of item 4 in `docs/physical-sciences-grade-12-next.md`. It goes one level deeper than `acids.md`: one row for each sub-question of question 7 of Paper 2, with its marks.

**What was read.** The national question papers of 17 sittings, from June 2018 to November 2026: every November and June, except June 2020, when there was no June sitting. The papers were read on saexampapers.co.za in a browser on 28 December 2026. They are not in this repo, and the table holds our own words only: no text, diagrams or values from a paper.

**Check.** For every sitting the marks of the sub-questions add up to the total that the paper gives for question 7 (16 to 24 marks, 320 in all).

**Not yet read.** The marking guidelines and the diagnostic reports. So the column of mistakes is empty, and the cognitive level is our own estimate (1 recall, 2 one step, 3 two or three steps, 4 a long calculation or a new setting). The Department's site, where the reports are, is not reachable from here. The table under "Where learners lose marks" in the plan already shows that question 7 is the worst answered of the organic and acid questions in November (42 % on average from 2020 to 2025).

## Marks by kind of question

| Kind | Sub-questions | Marks | Share of the marks | Sittings with it | Marks per sitting |
| --- | --- | --- | --- | --- | --- |
| Excess and back titration | 15 | 99 | 31 % | 12 of 17 | 5.8 |
| Titration | 16 | 55 | 17 % | 9 of 17 | 3.2 |
| pH and concentration of ions | 12 | 54 | 17 % | 12 of 17 | 3.2 |
| Definitions | 15 | 27 | 8 % | 14 of 17 | 1.6 |
| Hydrolysis of salts | 12 | 26 | 8 % | 8 of 17 | 1.5 |
| Strong or weak, Ka, conductivity | 14 | 25 | 8 % | 12 of 17 | 1.5 |
| Conjugate pairs and ampholytes | 11 | 17 | 5 % | 8 of 17 | 1.0 |
| Indicators | 6 | 10 | 3 % | 5 of 17 | 0.6 |
| Kw and temperature | 3 | 7 | 2 % | 1 of 17 | 0.4 |
| **All** | **104** | **320** | | | **18.8** |

## What the counts say

1. **The calculations carry the question.** Sub-questions that ask for a calculation are worth 204 of the 320 marks (64 %). Every sitting has a calculation of 5 to 9 marks, nearly always at the end.
2. **Something is in excess in 14 of 17 sittings.** A back titration, or a pH or concentration after mixing, is asked every time except November 2024, June 2023 and June 2019, which ask a plain titration instead. With the pH or concentration of the excess, this is 137 of the 320 marks (43 %).
3. **The long calculation is often asked backwards.** The final pH or the amount left over is given, and the learner works back to a starting mass, concentration, percentage or the identity of a metal (November 2026, June 2026, November 2025, June 2025, November 2023, November 2022, June 2022, June 2021, November 2020, November 2019). Forwards it is a pH (June 2024, June 2018) or a concentration (November 2021).
4. **A definition comes almost every time** (14 of 17), usually first, for 1 or 2 marks. The ones asked: Lowry-Brønsted acid (4 times), Arrhenius acid (2), electrolyte (2), Arrhenius base, strong base, weak base, dilute acid, standard solution, hydrolysis (2).
5. **The opening 4 to 6 marks are reasoning about strength and pairs**: strong or weak and why (12 sittings), conjugate pairs and ampholytes (8), hydrolysis of a salt with its equation (8).
6. **New since 2021:** Kw at another temperature (June 2026, 7 marks), the indicator explained by Le Chatelier (November 2026), the best electrolyte from a table of Ka (June 2026), water of crystallisation (November 2024), a product diluted before the titration (June 2023), and the metal identified from its molar mass (November 2023, and June 2019 before it).
7. **Never asked in this window:** the pH of a weak acid, Kb, buffers, a pH curve of a titration in question 7. This matches the scope in the plan.
8. **Cognitive level.** Level 4 rows are 17 of 104 sub-questions but 121 of the 320 marks (38 %). Level 1 is 41 marks.

## Ranking, for the owner to agree

Ranked by marks × how often. How badly each part is answered still has to come from the diagnostic reports; until then the long calculations rank highest, since question 7 as a whole is the worst answered.

| Rank | Work | Why | We have |
| --- | --- | --- | --- |
| 1 | **Excess, forwards and backwards**: one trainer for the five unknowns (starting concentration, mass, percentage, metal, and the pH of what is left), with the aliquot and the total volume | 137 marks, 14 of 17 sittings | `titration-back` and its variations; problems `exam-acids-mixture`, `-barium`, `-limestone`, `-antacid` |
| 2 | **pH trainer**: pH from c, c from pH, [OH-] from pH, with 2H₃O⁺ from a diprotic acid and 2OH⁻ from Ba(OH)₂ | 54 marks, 12 sittings | `ph-scale` |
| 3 | **Titration extras**: dilution before the titration, water of crystallisation, reading a burette, errors | 55 marks, 9 sittings | `titration-oxalic`, `titration-vinegar` |
| 4 | **Definitions drill**: the nine definitions above, word for word as the marking guidelines want them | 27 marks, 14 sittings | spread over the exam problems |
| 5 | **Strength board**: strong or weak against concentrated or dilute, Ka tables, conductivity | 25 marks, 12 sittings | `strong-weak-acids` |
| 6 | **Hydrolysis and pairs**: is the salt acidic or basic, its equation, conjugate pairs and ampholytes | 43 marks together, 8 sittings each | `hydrolysis-salts`, `neutralisation` |
| 7 | Indicators and Kw | 17 marks; Kw and the indicator explained by Le Chatelier are both new in 2026 | `indicator-choice` |

## Every sub-question

| Sitting | No. | Marks | Kind | Line of the ATP | How it is asked | Given and asked, and what makes it hard | Level |
| --- | --- | --- | --- | --- | --- | --- | --- |
| November 2026 | 7.1.1 | 1 | Definitions | Arrhenius and Lowry-Brønsted; terms | Define | Hydrolysis | 1 |
| November 2026 | 7.1.2 | 3 | Hydrolysis of salts | Hydrolysis of salts | Equation | Hydrolysis of an ammonium salt | 2 |
| November 2026 | 7.2.1 | 1 | Strong or weak, Ka, conductivity | Strong and weak; Ka; conductivity | Choose | Is ammonia strong or weak | 1 |
| November 2026 | 7.2.2 | 3 | Titration | Titration: calculation, apparatus, standard solution | Calculate | Given c and V, asked n of the acid | 2 |
| November 2026 | 7.2.3 | 8 | Excess and back titration | Titration: purity; excess | Calculate | Gas from a food sample into acid, excess by a diprotic base: asked % of the salt in the sample. Ratios 1 : 2 twice | 4 |
| November 2026 | 7.3.1 | 1 | Indicators | Indicators; end point | Choose | Indicator colour as base is added | 2 |
| November 2026 | 7.3.2 | 3 | Indicators | Indicators; end point | Explain | Le Chatelier on the indicator equilibrium | 3 |
| June 2026 | 7.1.1 | 3 | Kw and temperature | Auto-ionisation; Kw | Explain | Kw rises with T: exothermic or endothermic | 3 |
| June 2026 | 7.1.2 | 2 | Kw and temperature | Auto-ionisation; Kw | Calculate | Given Kw at a higher T, asked [H3O+] of pure water | 2 |
| June 2026 | 7.1.3 | 2 | Kw and temperature | Auto-ionisation; Kw | Choose and reason | pH of water as T rises, from the pH formula | 3 |
| June 2026 | 7.2.1 | 2 | Conjugate pairs and ampholytes | Conjugate pairs; ampholytes | Equation | Water as an acid with an ampholyte ion | 2 |
| June 2026 | 7.2.2 | 2 | Conjugate pairs and ampholytes | Conjugate pairs; ampholytes | Equation | Water as a base with the same ion | 2 |
| June 2026 | 7.3.1 | 1 | Definitions | Arrhenius and Lowry-Brønsted; terms | Define | Electrolyte | 1 |
| June 2026 | 7.3.2 | 2 | Strong or weak, Ka, conductivity | Strong and weak; Ka; conductivity | Choose and reason | Best electrolyte from a table of Ka | 2 |
| June 2026 | 7.4.1 | 5 | Excess and back titration | Titration: purity; excess | Calculate | Antacid of two hydroxides in excess acid, excess by NaOH: asked n(OH-) in the tablet | 3 |
| June 2026 | 7.4.2 | 5 | Excess and back titration | Titration: purity; excess | Calculate | Equal moles of the two hydroxides: asked mass of one | 4 |
| November 2025 | 7.1.1 | 2 | Strong or weak, Ka, conductivity | Strong and weak; Ka; conductivity | Choose and reason | Stronger of two ions from their Ka | 2 |
| November 2025 | 7.1.2 | 1 | Conjugate pairs and ampholytes | Conjugate pairs; ampholytes | Formula | Conjugate base | 1 |
| November 2025 | 7.1.3 | 1 | Conjugate pairs and ampholytes | Conjugate pairs; ampholytes | Identify | An ampholyte in three ionisation steps | 2 |
| November 2025 | 7.1.4 | 1 | Hydrolysis of salts | Hydrolysis of salts | Choose | A salt solution acidic or basic | 2 |
| November 2025 | 7.1.5 | 3 | Hydrolysis of salts | Hydrolysis of salts | Equation | Hydrolysis to explain it | 2 |
| November 2025 | 7.2.1 | 4 | pH and concentration of ions | pH of strong acids and bases; excess | Calculate | Given final pH (base in excess), asked [OH-] | 3 |
| November 2025 | 7.2.2 | 8 | Excess and back titration | Titration: purity; excess | Calculate | Backwards: asked n of a diprotic base in the stock, from what reacted and what is left, with an aliquot | 4 |
| June 2025 | 7.1 | 2 | Definitions | Arrhenius and Lowry-Brønsted; terms | Define | Arrhenius acid | 1 |
| June 2025 | 7.2.1 | 1 | Strong or weak, Ka, conductivity | Strong and weak; Ka; conductivity | Identify | A weak diprotic acid from a table of formulae | 1 |
| June 2025 | 7.2.2 | 1 | Hydrolysis of salts | Hydrolysis of salts | Identify | A salt solution with pH 7 | 2 |
| June 2025 | 7.2.3 | 1 | Conjugate pairs and ampholytes | Conjugate pairs; ampholytes | Identify | An ampholyte | 1 |
| June 2025 | 7.2.4 | 2 | Hydrolysis of salts | Hydrolysis of salts | Identify | The base that gives pH above 7 with a weak acid | 3 |
| June 2025 | 7.3 | 6 | Titration | Titration: calculation, apparatus, standard solution | Calculate | Titration: find x in HxY, then the equation | 3 |
| June 2025 | 7.4 | 9 | Excess and back titration | Titration: purity; excess | Calculate | Impure carbonate in excess acid, final pH given: asked mass of impurities | 4 |
| November 2024 | 7.1 | 2 | Definitions | Arrhenius and Lowry-Brønsted; terms | Define | Weak base | 1 |
| November 2024 | 7.2 | 1 | Conjugate pairs and ampholytes | Conjugate pairs; ampholytes | Formula | Conjugate acid | 1 |
| November 2024 | 7.3.1 | 1 | Titration | Titration: calculation, apparatus, standard solution | Read | Burette readings from a table | 1 |
| November 2024 | 7.3.2 | 1 | Titration | Titration: calculation, apparatus, standard solution | Read | Burette readings from a table | 1 |
| November 2024 | 7.4 | 2 | Indicators | Indicators; end point | Explain | Why methyl orange, from the pH at the equivalence point | 2 |
| November 2024 | 7.5 | 5 | Titration | Titration: calculation, apparatus, standard solution | Calculate | Titration with ratio 1 : 2: asked c of the base | 3 |
| November 2024 | 7.6 | 5 | Titration | Titration: calculation, apparatus, standard solution | Calculate | Water of crystallisation x in a hydrate | 4 |
| June 2024 | 7.1.1 | 3 | Titration | Titration: calculation, apparatus, standard solution | Calculate | Standard solution: given mass and V, asked c | 2 |
| June 2024 | 7.1.2 | 1 | Hydrolysis of salts | Hydrolysis of salts | Choose | pH of a carbonate solution | 2 |
| June 2024 | 7.1.3 | 2 | Hydrolysis of salts | Hydrolysis of salts | Equation | Hydrolysis to explain it | 2 |
| June 2024 | 7.1.4 | 2 | Indicators | Indicators; end point | Choose and reason | Indicator from a table of pH ranges | 2 |
| June 2024 | 7.2.1 | 2 | Definitions | Arrhenius and Lowry-Brønsted; terms | Define | Dilute acid | 1 |
| June 2024 | 7.2.2 | 8 | pH and concentration of ions | pH of strong acids and bases; excess | Calculate | Given moles of a diprotic acid and a base, asked pH of the mixture (base in excess) | 4 |
| November 2023 | 7.1 | 2 | Definitions | Arrhenius and Lowry-Brønsted; terms | Define | Strong base | 1 |
| November 2023 | 7.2.1 | 3 | Excess and back titration | Titration: purity; excess | Calculate | n of the base that took up the excess acid | 2 |
| November 2023 | 7.2.2 | 5 | pH and concentration of ions | pH of strong acids and bases; excess | Calculate | pH of the acid left after step 1 | 3 |
| November 2023 | 7.3 | 8 | Excess and back titration | Titration: purity; excess | Calculate | Back titration: given % purity, identify the metal in MCO3 | 4 |
| June 2023 | 7.1.1 | 2 | Definitions | Arrhenius and Lowry-Brønsted; terms | Define | Electrolyte | 1 |
| June 2023 | 7.1.2 | 2 | Strong or weak, Ka, conductivity | Strong and weak; Ka; conductivity | Choose and reason | Brighter bulb: diprotic against monoprotic strong acid | 2 |
| June 2023 | 7.1.3 | 2 | Strong or weak, Ka, conductivity | Strong and weak; Ka; conductivity | Choose and reason | Brighter bulb: strong against weak acid | 2 |
| June 2023 | 7.2.1 | 3 | Titration | Titration: calculation, apparatus, standard solution | Calculate | Standardise an acid against a carbonate, ratio 1 : 2 | 3 |
| June 2023 | 7.2.2 | 2 | Titration | Titration: calculation, apparatus, standard solution | Choose and reason | Error: water left in the burette | 3 |
| June 2023 | 7.2.3 | 7 | Titration | Titration: calculation, apparatus, standard solution | Calculate | Household product diluted, then titrated: asked mass per dm3 of the product | 4 |
| June 2023 | 7.2.4 | 3 | Hydrolysis of salts | Hydrolysis of salts | Choose and equation | pH at the end point, with the hydrolysis equation | 3 |
| November 2022 | 7.1.1 | 2 | Definitions | Arrhenius and Lowry-Brønsted; terms | Define | Lowry-Bronsted acid | 1 |
| November 2022 | 7.1.2 | 1 | Strong or weak, Ka, conductivity | Strong and weak; Ka; conductivity | Reason | Why the acid is weak | 1 |
| November 2022 | 7.1.3 | 2 | Conjugate pairs and ampholytes | Conjugate pairs; ampholytes | Formula | The two bases in an equation | 2 |
| November 2022 | 7.2.1 | 3 | Titration | Titration: calculation, apparatus, standard solution | Calculate | n = cV | 2 |
| November 2022 | 7.2.2 | 4 | pH and concentration of ions | pH of strong acids and bases; excess | Calculate | Given pH of the mixture, asked [OH-] | 3 |
| November 2022 | 7.2.3 | 6 | Excess and back titration | Titration: purity; excess | Calculate | Backwards: asked the starting c of the acid from the base left over | 4 |
| June 2022 | 7.1.1 | 2 | Definitions | Arrhenius and Lowry-Brønsted; terms | Define | Lowry-Bronsted acid | 1 |
| June 2022 | 7.1.2 | 2 | Strong or weak, Ka, conductivity | Strong and weak; Ka; conductivity | Choose and reason | Stronger acid from pH at equal c | 2 |
| June 2022 | 7.1.3 | 2 | Strong or weak, Ka, conductivity | Strong and weak; Ka; conductivity | Choose and reason | [H3O+] against [HX] for a small Ka | 3 |
| June 2022 | 7.2.1 | 3 | pH and concentration of ions | pH of strong acids and bases; excess | Calculate | Given final pH, asked [H3O+] | 2 |
| June 2022 | 7.2.2 | 7 | Excess and back titration | Titration: purity; excess | Calculate | Backwards: asked starting c of the base, acid in excess, volumes add | 4 |
| November 2021 | 7.1.1 | 2 | Definitions | Arrhenius and Lowry-Brønsted; terms | Define | Lowry-Bronsted acid | 1 |
| November 2021 | 7.1.2 | 2 | Conjugate pairs and ampholytes | Conjugate pairs; ampholytes | Identify and reason | The ampholyte in two ionisation steps | 2 |
| November 2021 | 7.1.3 | 3 | Strong or weak, Ka, conductivity | Strong and weak; Ka; conductivity | Choose and explain | Lower conductivity, from the Ka of the two steps | 3 |
| November 2021 | 7.2.1 | 3 | pH and concentration of ions | pH of strong acids and bases; excess | Calculate | Given pH, asked c of a strong acid | 2 |
| November 2021 | 7.2.2 | 8 | Excess and back titration | Titration: purity; excess | Calculate | Acid and carbonate mixed: asked c of the excess acid, volumes add | 4 |
| June 2021 | 7.1 | 1 | Definitions | Arrhenius and Lowry-Brønsted; terms | Define | Standard solution | 1 |
| June 2021 | 7.2.1 | 4 | Titration | Titration: calculation, apparatus, standard solution | Calculate | Given mass in a volumetric flask, asked c | 2 |
| June 2021 | 7.2.2 | 4 | pH and concentration of ions | pH of strong acids and bases; excess | Calculate | pH of a strong base | 3 |
| June 2021 | 7.3 | 8 | Excess and back titration | Titration: purity; excess | Calculate | Back titration with the base just made: asked starting c of the acid | 4 |
| November 2020 | 7.1.1 | 2 | Strong or weak, Ka, conductivity | Strong and weak; Ka; conductivity | Choose and reason | Weak or strong | 1 |
| November 2020 | 7.1.2 | 3 | pH and concentration of ions | pH of strong acids and bases; excess | Calculate | Given pH, asked [H3O+] | 2 |
| November 2020 | 7.1.3 | 1 | Hydrolysis of salts | Hydrolysis of salts | Choose | pH of the salt of a weak acid | 2 |
| November 2020 | 7.1.4 | 3 | Hydrolysis of salts | Hydrolysis of salts | Equation | Hydrolysis to explain it | 3 |
| November 2020 | 7.2.1 | 3 | Excess and back titration | Titration: purity; excess | Calculate | n of the excess acid from the base used | 2 |
| November 2020 | 7.2.2 | 8 | Excess and back titration | Titration: purity; excess | Calculate | Back titration: % carbonate in a sample, acid given as % in vinegar with a density | 4 |
| November 2019 | 7.1 | 2 | Strong or weak, Ka, conductivity | Strong and weak; Ka; conductivity | Choose and reason | Strong or weak from Ka | 2 |
| November 2019 | 7.2 | 2 | Conjugate pairs and ampholytes | Conjugate pairs; ampholytes | Formula | The two bases in an equation | 2 |
| November 2019 | 7.3.1 | 7 | pH and concentration of ions | pH of strong acids and bases; excess | Calculate | pH of the acid left, from the back titration | 3 |
| November 2019 | 7.3.2 | 6 | Excess and back titration | Titration: purity; excess | Calculate | Back titration: starting mass of an insoluble hydroxide | 4 |
| June 2019 | 7.1 | 2 | Definitions | Arrhenius and Lowry-Brønsted; terms | Define | Arrhenius base | 1 |
| June 2019 | 7.2 | 2 | Strong or weak, Ka, conductivity | Strong and weak; Ka; conductivity | Explain | Weak base against strong base | 2 |
| June 2019 | 7.3 | 3 | Hydrolysis of salts | Hydrolysis of salts | Equation | Hydrolysis of a hydrogencarbonate | 2 |
| June 2019 | 7.4.1 | 3 | pH and concentration of ions | pH of strong acids and bases; excess | Calculate | pH of a strong acid from c | 2 |
| June 2019 | 7.4.2 | 1 | Indicators | Indicators; end point | Reason | Why methyl orange | 2 |
| June 2019 | 7.4.3 | 6 | Titration | Titration: calculation, apparatus, standard solution | Calculate | Titration: identify the metal from the molar mass | 4 |
| November 2018 | 7.1.1 | 2 | Definitions | Arrhenius and Lowry-Brønsted; terms | Define | Lowry-Bronsted acid | 1 |
| November 2018 | 7.1.2 | 1 | Conjugate pairs and ampholytes | Conjugate pairs; ampholytes | Formula | Conjugate base of hydronium | 1 |
| November 2018 | 7.1.3 | 2 | Conjugate pairs and ampholytes | Conjugate pairs; ampholytes | Formula | The ampholyte in two steps | 2 |
| November 2018 | 7.2.1 | 2 | Definitions | Arrhenius and Lowry-Brønsted; terms | Define | Hydrolysis of a salt | 1 |
| November 2018 | 7.2.2 | 3 | Hydrolysis of salts | Hydrolysis of salts | Explain and equation | How a carbonate rock neutralises acid rain | 3 |
| November 2018 | 7.3.1 | 3 | pH and concentration of ions | pH of strong acids and bases; excess | Calculate | Given pH, asked [H3O+] | 2 |
| November 2018 | 7.3.2 | 7 | Excess and back titration | Titration: purity; excess | Calculate | Base added to a lake: from moles of H3O+ before and after, asked mass | 4 |
| June 2018 | 7.1 | 1 | Titration | Titration: calculation, apparatus, standard solution | Name | The procedure (titration) | 1 |
| June 2018 | 7.2 | 1 | Titration | Titration: calculation, apparatus, standard solution | State | Job of the burette | 1 |
| June 2018 | 7.3 | 2 | Definitions | Arrhenius and Lowry-Brønsted; terms | Define | Arrhenius acid | 1 |
| June 2018 | 7.4 | 1 | Strong or weak, Ka, conductivity | Strong and weak; Ka; conductivity | Reason | Why the acid is strong | 1 |
| June 2018 | 7.5 | 1 | Indicators | Indicators; end point | Choose | Indicator colour change at the end point | 2 |
| June 2018 | 7.6 | 4 | Titration | Titration: calculation, apparatus, standard solution | Calculate | Volume needed, ratio 1 : 2 | 3 |
| June 2018 | 7.7 | 7 | pH and concentration of ions | pH of strong acids and bases; excess | Calculate | End point overshot: pH of the excess, volumes add | 4 |
