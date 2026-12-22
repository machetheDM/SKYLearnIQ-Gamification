// Run with: node --test prototypes/momentum/missions.test.js
const test = require("node:test"), assert = require("node:assert/strict");
const M = require("./missions.js");
const close = (a, b, e = 1e-6) => assert.ok(Math.abs(a - b) <= e, `${a} is not ${b}`);
const each = fn => M.missions.forEach(m => m.variants.forEach((d, i) => fn(m, d, `${m.id} #${i}`)));
const picks = m => m.choice ? m.choice.options : [undefined];
const steps = c => Array.from({ length: Math.round((c.max - c.min) / c.step) + 1 }, (_, i) => +(c.min + i * c.step).toFixed(4));

test("every answer can be set on its control and is marked correct", () => each((m, d, name) => {
  const a = m.answer(d);
  assert.ok(steps(m.control).some(s => Math.abs(s - a) < 1e-9), `${name}: ${a} is not on the control`);
  assert.ok(picks(m).some(p => m.judge(d, a, p).ok), name);
}));

test("only the right setting is accepted, and never the starting one", () => each((m, d, name) => {
  const good = steps(m.control).flatMap(s => picks(m).filter(p => m.judge(d, s, p).ok).map(() => s));
  assert.equal(good.length, m.id === "crumple" ? 2 : 1, `${name}: ${good}`);
  assert.ok(!good.includes(m.control.start), name);
}));

test("momentum is conserved in both vehicle collisions", () => each((m, d) => {
  const s = m.run(d, 1);
  if (s.kind !== "pair") return;
  close(s.m1 * s.v1 + s.m2 * s.v2, s.m1 * s.u1 + s.m2 * s.u2);
  assert.ok(s.u2 >= s.u1, "vehicles must not pass through each other");
  assert.ok(M.kinetic(s.m1, s.u1) + M.kinetic(s.m2, s.u2) <= M.kinetic(s.m1, s.v1) + M.kinetic(s.m2, s.v2) + 1e-6, "energy must not be created");
}));

test("force × time equals the change in momentum", () => each((m, d) => {
  const s = m.run(d, m.answer(d));
  close(M.force(s) * s.dt, s.m1 * (s.u1 - s.v1), 1e-3);
}));

test("a crumple zone at the answer meets the limit and fits the taxi", () => {
  const m = M.missions.find(x => x.id === "crumple");
  for (const d of m.variants) {
    const s = m.run(d, m.answer(d));
    close(Math.abs(M.force(s)), d.limit, 1e-3);
    assert.equal(s.hurt, false);
    close(M.motion(s, 9).x1, m.zone(d, m.answer(d)));
    assert.ok(m.zone(d, m.answer(d)) <= M.NOSE);
  }
});

test("motion is continuous and matches a numerical integration", () => each((m, d) => {
  const s = m.run(d, m.answer(d)); let x = 0, h = 1e-5;
  for (let t = 0; t < s.dt; t += h) x += M.motion(s, t + h / 2).w1 * h;
  close(M.motion(s, s.dt).x1, x, 1e-3);
}));

test("common mistakes get their own feedback", () => {
  const by = id => M.missions.find(m => m.id === id), code = (id, a, p) => by(id).judge(by(id).variants[0], a, p).code;
  assert.equal(code("momentum", 16.5), "empty-mass");
  assert.equal(code("impulse", 35000), "sign");
  assert.equal(code("impulse", -25000), "ignored-bounce");
  assert.equal(code("impulse", -30000), "stopped-only");
  assert.equal(code("crumple", 0.05), "too-short");
  assert.equal(code("crumple", 0.15), "not-shortest");
  assert.equal(code("crumple", 0.25), "too-long");
  assert.equal(code("conservation", 12), "unchanged");
  assert.equal(code("conservation", 6), "halved");
  assert.equal(code("collision", 5, "Elastic"), "type");
  assert.equal(code("collision", -5, "Inelastic"), "sign");
  assert.equal(code("collision", 15, "Inelastic"), "sign-before");
});

test("both collision types appear, and marks add up to 20", () => {
  const m = M.missions.find(x => x.id === "collision");
  assert.deepEqual([...new Set(m.variants.map(d => m.elastic(d)))].sort(), [false, true]);
  assert.equal(M.missions.reduce((n, x) => n + x.marks, 0), 20);
  assert.deepEqual([1, 2, 3].map(t => M.award(5, t)), [5, 3, 1]);
});
