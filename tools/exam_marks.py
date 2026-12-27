"""What Questions 2, 3 and 4 (organic chemistry) of Physical Sciences P2 ask, mark by mark, in 13 sittings.

    python3 tools/exam_marks.py

Each word is one sub-question: the skill and its marks. The script stops if a question doesn't add up to its total in the paper.
Our own coding, done once by reading the papers and marking guidelines. No text or values of a paper are here.

name     IUPAC name                       iso      draw or name an isomer         pickiso  find isomers in the table
draw     structural or condensed formula  series   homologous series, functional group, general formula
pick     find a compound in the table     pst      primary, secondary, tertiary   def      definition
eq       balanced equation (organic)      comb     combustion equation            calc     formula or amount to calculate
type     type of reaction                 cond     condition, catalyst or method  inorg    inorganic reactant or product
obs      bromine water                    expl     explain or give a reason       imf      name or compare a force
var      variables, fair comparison       trend    trend or conclusion            read     choose or read a value, curve or phase
pres     other pressure or temperature    sketch   draw a curve
"""
# sitting: question: sub-questions
D={
'Jun 2026':{2:'def2 pick1 pickiso1 pick1 name3 name3 def2 iso2 iso2 pst2 comb3',3:'imf3 def2 var1 imf1 expl1 expl4',4:'type2 cond1 draw2 type1 name2 type2 inorg1 type1 cond1 cond1 eq4'},
'Nov 2025':{2:'pick1 pickiso1 pick1 name3 name3 name3 iso4 type1 calc5',3:'def1 series2 draw2 name2 imf1 imf1 expl2 pres1',4:'name2 inorg1 type2 inorg1 draw2 cond1 def2 obs1 draw2 obs3'},
'Jun 2025':{2:'def2 pick1 pickiso1 series2 pst2 name3 iso2 type1 draw2 calc1 iso2',3:'def2 series1 name2 var1 trend1 expl2 read1 expl4',4:'type1 type1 name2 eq4 cond1 eq5 comb3'},
'Nov 2024':{2:'pick1 pick1 pick1 name3 name3 def2 pickiso1 cond1 type1 draw2 name2',3:'def2 read1 expl3 read1 expl4',4:'def2 pst2 draw3 calc1 inorg1 type1 cond1 type1 eq5 eq3 name2'},
'Jun 2024':{2:'def2 pick1 pickiso2 pst1 iso2 series1 draw2 name3 name3 name2 comb3',3:'def2 read1 expl3 read1 expl2 pres1',4:'cond1 type1 cond2 eq5 name2 inorg1 name2 type1 cond1 name2 type1 pst1'},
'Nov 2023':{2:'def1 name2 name2 draw2 draw3 series1 series1 name2 pickiso1 pickiso1',3:'def2 trend2 expl2 series1 expl2 read1 name2 expl3',4:'def2 calc3 comb3 def2 type1 draw3 inorg1 inorg1 cond1 type2'},
'Jun 2023':{2:'def2 pick1 name3 iso2 name2 comb3 def2 iso4 calc6',3:'def2 expl4 read1 read1 read1 read1 expl1',4:'type1 obs1 draw2 name2 eq6 name2 type1 type1 name2'},
'Nov 2022':{2:'pickiso1 iso1 series1 series1 name3 name2 name2 type1 calc3',3:'series1 var1 expl4 def2 trend2 name3 pres1',4:'pst2 cond1 type1 eq5 draw2 inorg1 type1 type1 cond1'},
'Jun 2022':{2:'pick1 pick1 pickiso1 pickiso1 name3 draw3 series1 series1 iso2 iso2 comb3',3:'def2 trend1 expl3 var2 var1 imf1 expl2',4:'type1 name2 inorg1 cond2 draw2 cond1 obs1 type1 calc3 draw3'},
'Nov 2021':{2:'def2 pick1 series1 pickiso2 name3 series1 def2 series1 iso2 name1 draw1 inorg1',3:'def2 trend2 imf1 read1 read1 var2 read1 expl3',4:'type1 pst2 draw3 type1 series1 type1 name2 eq4 type1 name2 eq3'},
'Jun 2021':{2:'pick1 pickiso1 pick1 series1 name3 iso2 iso2 name2 series1 type1 calc2 draw2',3:'def2 var1 read1 expl4 read1 read1 sketch2',4:'cond1 inorg1 type1 inorg1 name2 eq8'},
'Nov 2020':{2:'series1 iso2 name3 draw2 pst2 type1 name1',3:'def2 series1 expl3 read1 expl4 name2 name2',4:'def2 draw2 type1 calc1 name2 eq5 cond2'},
'Nov 2019':{2:'series1 draw3 def2 iso2 iso2 pst2 name2 name2',3:'def2 var1 expl4 read2 expl3',4:'series1 type1 type1 type1 cond2 name2 draw2 draw2 cond1'}}
# marks of questions 2, 3 and 4 in the paper
TOT={'Jun 2026':(22,12,18),'Nov 2025':(22,12,17),'Jun 2025':(19,14,17),'Nov 2024':(18,11,22),'Jun 2024':(22,10,20),'Nov 2023':(16,15,19),'Jun 2023':(25,11,18),'Nov 2022':(15,14,15),'Jun 2022':(19,12,17),'Nov 2021':(18,13,21),'Jun 2021':(19,12,14),'Nov 2020':(12,15,15),'Nov 2019':(16,12,13)}
# reactions in question 4 (HX: alcohol with a hydrogen halide; bromine: an alkene with bromine)
R={
'Jun 2026':'halogenation hydrolysis ester HX dehydrohalogenation dehydration hydrogenation',
'Nov 2025':'hydrohalogenation hydrolysis dehydration dehydrohalogenation cracking bromine',
'Jun 2025':'dehydration hydrogenation hydration halogenation hydrolysis combustion',
'Nov 2024':'cracking halogenation dehydrohalogenation hydrohalogenation',
'Jun 2024':'ester dehydrohalogenation hydrogenation hydration HX',
'Nov 2023':'cracking combustion hydrohalogenation hydrolysis dehydration dehydrohalogenation',
'Jun 2023':'bromine hydrohalogenation hydrolysis dehydration ester',
'Nov 2022':'dehydrohalogenation hydration hydrolysis',
'Jun 2022':'dehydrohalogenation ester cracking bromine',
'Nov 2021':'hydrolysis dehydrohalogenation hydrohalogenation hydrogenation cracking bromine',
'Jun 2021':'halogenation hydrolysis dehydrohalogenation hydrogenation',
'Nov 2020':'cracking bromine hydrohalogenation hydrolysis',
'Nov 2019':'dehydrohalogenation hydration hydrolysis ester'}
import collections, re

if __name__ == "__main__":
    for q in (2, 3, 4):
        marks, sittings, count, total = collections.Counter(), collections.defaultdict(set), collections.Counter(), 0
        for sitting, d in D.items():
            parts = [re.match(r"([a-z]+)(\d+)", w).groups() for w in d[q].split()]
            sum_ = sum(int(m) for _, m in parts)
            assert sum_ == TOT[sitting][q - 2], (sitting, q, sum_)
            total += sum_
            for skill, m in parts:
                marks[skill] += int(m); sittings[skill].add(sitting); count[skill] += 1
        print(f"Question {q}: {total} marks, {total / len(D):.1f} in a paper")
        for skill, m in marks.most_common():
            print(f"  {skill:8} {m:3} marks {100 * m / total:3.0f} %   {len(sittings[skill]):2} of {len(D)} sittings   {count[skill]} sub-questions")
    print("Reactions in question 4:", ", ".join(f"{r} {n}" for r, n in collections.Counter(w for v in R.values() for w in v.split()).most_common()))
    print("Haloalkane with a base:", sum("hydrolysis" in v or "dehydrohalogenation" in v for v in R.values()), "sittings;",
          "any isomer question in question 2:", sum("iso" in d[2] for d in D.values()), "sittings")
