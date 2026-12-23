// Checks that the C# port agrees with the browser prototype on every setting of every mission.
//   dotnet run --project unity/Checks -- dump | node unity/Checks/compare.js
const { missions, motion, force } = require("../../prototypes/momentum/missions.js");
const rows = JSON.parse(require("fs").readFileSync(0, "utf8"));
let checks = 0, bad = 0;
const same = (what, a, b) => {
  checks++;
  const ok = typeof a === "number" ? Math.abs(a - b) <= 1e-6 * Math.max(1, Math.abs(b)) : a === b;
  if (!ok && bad++ < 10) console.log(`${what}\n  C#: ${a}\n  JS: ${b}`);
};
for (const r of rows) {
  const m = missions.find(x => x.id === r.Id), d = m.variants[r.set], name = `${r.Id} set ${r.set + 1}`;
  same(name, r.Answer, m.answer(d)); same(name, r.Brief, m.brief(d)); same(name, r.Note, m.note || "");
  same(name, r.Title + r.Concept + r.Marks, m.title + m.concept + m.marks);
  same(name, JSON.stringify(r.Given), JSON.stringify(m.given(d))); same(name, r.Working.join("\n"), m.working(d).join("\n"));
  for (const t of r.Tests) {
    const j = m.judge(d, t.v, t.p || undefined), s = m.run(d, t.v), at = `${name} at ${t.v} ${t.p}`;
    same(at, [t.Ok, t.Code, t.Head, t.Why].join("|"), [j.ok, j.code, j.head, j.text].join("|"));
    same(at, t.BoardValue, s.board || ""); same(at, t.Hurt, !!s.hurt); same(at, t.Force, force(s));
    [-0.2, 0.05, 0.1, 0.7].forEach((time, i) => { const q = motion(s, time); [q.x1, q.x2, q.w1, q.w2, q.squash, q.peak].forEach((v, k) => same(`${at}, t = ${time}, #${k}`, t.At[i][k], v)); });
  }
}
console.log(`${rows.length} missions, ${checks} comparisons, ${bad} differences`);
process.exit(bad || rows.length !== 20 ? 1 : 0);
