// Physics and marking for the Momentum and Impulse missions. No drawing code here,
// so it can be tested with Node and later ported to C# for Unity.
// Convention: + is to the right, towards the barrier. Forces are average net forces.
(function (root) {
  "use strict";

  // 2500 -> "2 500", 0.1 -> "0,1", as printed in NSC papers.
  const num = (n, dp = 2) => {
    const [whole, frac] = String(+(Math.abs(n) * (1 + 1e-12)).toFixed(dp)).split(".");
    return (n < 0 ? "−" : "") + whole.replace(/\B(?=(\d{3})+$)/g, "\u00a0") + (frac ? "," + frac : "");
  };
  const signed = (n, dp) => (n > 0 ? "+" : "") + num(n, dp);
  const V = "m·s⁻¹", P = "kg·m·s⁻¹";
  const near = (a, b, tol) => Math.abs(a - b) <= tol + 1e-9;

  // ---- Motion -------------------------------------------------------------
  // Each body's contact face is at x = 0 when t = 0. Velocity changes evenly
  // during the contact time dt, so the net force is constant.
  const place = (v, u, dt, t) =>
    t <= 0 ? v * t
      : t <= dt ? v * t + (u - v) * t * t / (2 * dt)
        : (v + u) / 2 * dt + u * (t - dt);
  const speed = (v, u, dt, t) => t <= 0 ? v : t >= dt ? u : v + (u - v) * t / dt;

  function motion(s, t) {
    const x1 = place(s.v1, s.u1, s.dt, t), w1 = speed(s.v1, s.u1, s.dt, t);
    if (s.m2 == null) return { x1, w1, x2: 0, w2: 0, squash: Math.max(0, x1), peak: peakSquash(s, t) };
    const x2 = place(s.v2, s.u2, s.dt, t), w2 = speed(s.v2, s.u2, s.dt, t);
    return { x1, w1, x2, w2, squash: Math.max(0, x1 - x2), peak: peakSquash(s, t) };
  }
  // The deepest overlap reached up to time t.
  function peakSquash(s, t) {
    if (t <= 0) return 0;
    const v = s.v1 - (s.v2 || 0), u = s.u1 - (s.u2 || 0);
    const turn = u < 0 ? s.dt * v / (v - u) : s.dt;
    return Math.max(0, place(v, u, s.dt, Math.min(t, turn)));
  }
  const force = s => s.m1 * (s.u1 - s.v1) / s.dt;
  const kinetic = (m, v) => m * v * v / 2;

  // ---- Missions -----------------------------------------------------------
  const NOSE = 1.2; // metres of taxi in front of the driver

  const missions = [
    {
      id: "momentum", title: "Hit the sensor", concept: "Momentum", marks: 3,
      variants: [
        { empty: 1800, n: 10, each: 70, target: 30000 },
        { empty: 1950, n: 15, each: 70, target: 45000 },
        { empty: 1980, n: 6, each: 70, target: 24000 },
        { empty: 1900, n: 10, each: 60, target: 20000 }],
      mass: d => d.empty + d.n * d.each,
      answer(d) { return d.target / this.mass(d); },
      brief: d => `The barrier sensor must be checked at a momentum of exactly ${num(d.target)} ${P}. Choose how fast to launch the loaded taxi.`,
      given: d => [["Empty taxi", num(d.empty) + " kg"], ["Test dummies", `${d.n} × ${d.each} kg`], ["Momentum needed", `${num(d.target)} ${P}`]],
      control: { label: "Launch speed", unit: V, min: 2, max: 25, step: 0.5, start: 5 },
      run(d, a) { return { kind: "wall", m1: this.mass(d), v1: a, u1: 0, dt: 0.09, board: num(this.mass(d) * a, 0), boardUnit: P }; },
      judge(d, a) {
        const m = this.mass(d), got = num(m * a, 0) + " " + P;
        if (near(a, this.answer(d), 0.01)) return ok("Sensor checked", `${num(m)} kg at ${num(a)} ${V} gives exactly ${got}.`);
        if (near(a, d.target / d.empty, 0.26)) return no("empty-mass", "Too much momentum", `The sensor read ${got}. It looks like you used the empty taxi. The dummies move too, so their mass counts.`);
        return a > this.answer(d)
          ? no("too-fast", "Too much momentum", `The sensor read ${got}. Momentum is mass × velocity, so launch slower.`)
          : no("too-slow", "Too little momentum", `The sensor read ${got}. Momentum is mass × velocity, so launch faster.`);
      },
      working(d) {
        const m = this.mass(d);
        return [`m = ${num(d.empty)} + ${d.n}(${d.each}) = ${num(m)} kg`, "p = mv", `${num(d.target)} = (${num(m)})v`, `v = ${num(this.answer(d))} ${V}`];
      }
    },
    {
      id: "impulse", title: "Catch the bounce", concept: "Change in momentum", marks: 4,
      variants: [
        { m: 2500, vi: 12, back: 2 }, { m: 2000, vi: 10, back: 3 },
        { m: 3000, vi: 8, back: 2 }, { m: 2400, vi: 15, back: 5 }],
      answer: d => d.m * (-d.back - d.vi),
      brief: d => `This time the barrier is rubber. The taxi hits it at ${num(d.vi)} ${V} and bounces straight back at ${num(d.back)} ${V}. Set the recorder to the taxi's change in momentum.`,
      given: d => [["Taxi", num(d.m) + " kg"], ["Before", `${num(d.vi)} ${V} right`], ["After", `${num(d.back)} ${V} left`]],
      note: "Right is positive.",
      control: { label: "Change in momentum", unit: P, min: -60000, max: 60000, step: 1000, start: 0, signed: true },
      run(d) { return { kind: "bounce", m1: d.m, v1: d.vi, u1: -d.back, dt: 0.15, board: num(this.answer(d)), boardUnit: P }; },
      judge(d, a) {
        const right = this.answer(d);
        if (near(a, right, 1)) return ok("Recorder matched", `The taxi's momentum changed by ${num(right)} ${P}. The minus sign means the push was to the left.`);
        if (near(a, -right, 1)) return no("sign", "Right size, wrong direction", "The barrier pushes the taxi to the left, and right is positive. What does that do to the sign?");
        if (near(Math.abs(a), d.m * (d.vi - d.back), 1)) return no("ignored-bounce", "The bounce was missed", `You treated both velocities as if they pointed the same way. After the bounce the velocity is −${num(d.back)} ${V}.`);
        if (near(Math.abs(a), d.m * d.vi, 1)) return no("stopped-only", "The taxi did more than stop", `That is only enough to stop it. The barrier also threw it back at ${num(d.back)} ${V}.`);
        return no("other", "Recorder missed it", "Work out final momentum minus initial momentum, and give the velocity after the bounce a minus sign.");
      },
      working(d) {
        return ["Δp = mv<sub>f</sub> − mv<sub>i</sub>", `= (${num(d.m)})(−${num(d.back)}) − (${num(d.m)})(${num(d.vi)})`, `= ${num(this.answer(d))} ${P}`, `= ${num(-this.answer(d))} ${P} to the left`];
      }
    },
    {
      id: "crumple", title: "Build the crumple zone", concept: "Impulse, force and time", marks: 4,
      variants: [
        { m: 2500, v: 12, limit: 300000 }, { m: 2400, v: 15, limit: 300000 },
        { m: 2000, v: 10, limit: 250000 }, { m: 3000, v: 10, limit: 200000 }],
      answer: d => d.m * d.v / d.limit,
      brief: d => `Now save the passengers. The taxi hits solid concrete and stops. Set how long the crumple zone takes to fold, so the net force is no more than ${num(d.limit)} N. Use the shortest safe time: a longer zone costs more.`,
      given: d => [["Loaded taxi", num(d.m) + " kg"], ["Speed at impact", `${num(d.v)} ${V}`], ["Largest safe force", num(d.limit) + " N"]],
      control: { label: "Stopping time", unit: "s", min: 0.02, max: 0.3, step: 0.01, start: 0.03 },
      zone: (d, a) => d.v * a / 2,
      run(d, a) { return { kind: "wall", m1: d.m, v1: d.v, u1: 0, dt: a, limit: d.limit, board: num(d.m * d.v / a, 0), boardUnit: "N", hurt: d.m * d.v / a > d.limit * 1.0001 || this.zone(d, a) > NOSE + 1e-9 }; },
      judge(d, a) {
        const best = this.answer(d), F = num(d.m * d.v / a, 0) + " N";
        if (a < best - 1e-9) return no("too-short", "Too stiff: the passengers are hurt", `The net force was ${F}. The taxi must lose the same momentum either way, so spread it over a longer time.`);
        if (a <= best + 0.0101) return ok("Everyone walks away", `Stopping in ${num(a)} s keeps the net force at ${F}.`);
        if (this.zone(d, a) > NOSE + 1e-9) return no("too-long", "The zone folded into the driver", `The force was only ${F}, but the zone needed ${num(this.zone(d, a))} m and the taxi has ${num(NOSE)} m. Try a shorter time.`);
        return no("not-shortest", "Safe, but longer than it needs to be", `The net force was ${F}, well under the limit. Find the time where the force just reaches the limit.`);
      },
      working(d) {
        return ["F<sub>net</sub>Δt = Δp = mv<sub>f</sub> − mv<sub>i</sub>", `(−${num(d.limit)})Δt = 0 − (${num(d.m)})(${num(d.v)})`, `Δt = ${num(d.m * d.v)} ÷ ${num(d.limit)}`, `Δt = ${num(this.answer(d))} s`];
      }
    },
    {
      id: "conservation", title: "Track the wreck", concept: "Conservation of momentum", marks: 4,
      variants: [
        { m1: 2500, v1: 12, m2: 1250 }, { m1: 2400, v1: 15, m2: 1200 },
        { m1: 3000, v1: 12, m2: 1000 }, { m1: 2000, v1: 14, m2: 800 }],
      answer: d => d.m1 * d.v1 / (d.m1 + d.m2),
      brief: d => `The taxi runs into the back of a parked car and the two lock together. Set the camera drone's speed so that it stays right above the wreck.`,
      given: d => [["Taxi", `${num(d.m1)} kg at ${num(d.v1)} ${V}`], ["Parked car", num(d.m2) + " kg"], ["Friction", "Ignore it"]],
      control: { label: "Drone speed", unit: V, min: 0, max: 20, step: 0.5, start: 3 },
      run(d, a) { const u = this.answer(d); return { kind: "pair", other: "car", m1: d.m1, v1: d.v1, u1: u, m2: d.m2, v2: 0, u2: u, dt: 0.12, drone: a, watch: 1 }; },
      judge(d, a) {
        const u = this.answer(d);
        if (near(a, u, 0.01)) return ok("Drone locked on", `The wreck moves at ${num(u)} ${V}. More mass is moving, so it is slower, but the total momentum is still ${num(d.m1 * d.v1)} ${P}.`);
        if (near(a, d.v1, 0.01)) return no("unchanged", "The drone flew ahead", "That is the taxi's speed before the crash. Now the same momentum has to move the car's mass as well.");
        if (near(a, d.v1 / 2, 0.01)) return no("halved", "The drone lost the wreck", "The speed only halves if the two masses are equal. Use the total momentum and the total mass.");
        return a > u ? no("too-fast", "The drone flew ahead", "Total momentum before equals total momentum after. After the crash, the moving mass is taxi plus car.")
          : no("too-slow", "The drone fell behind", "Total momentum before equals total momentum after. After the crash, the moving mass is taxi plus car.");
      },
      working(d) {
        return ["Σp<sub>before</sub> = Σp<sub>after</sub>", `(${num(d.m1)})(${num(d.v1)}) + 0 = (${num(d.m1)} + ${num(d.m2)})v`, `${num(d.m1 * d.v1)} = ${num(d.m1 + d.m2)}v`, `v = ${num(this.answer(d))} ${V} to the right`];
      }
    },
    {
      id: "collision", title: "Solve the head-on", concept: "Elastic and inelastic collisions", marks: 5,
      variants: [
        { m1: 2500, v1: 10, m2: 2000, v2: -5, u1: 2 }, { m1: 3000, v1: 6, m2: 1500, v2: -6, u1: -2 },
        { m1: 3000, v1: 8, m2: 2000, v2: -7, u1: 0 }, { m1: 2000, v1: 8, m2: 2000, v2: -4, u1: -4 }],
      answer: d => (d.m1 * d.v1 + d.m2 * d.v2 - d.m1 * d.u1) / d.m2,
      before: d => kinetic(d.m1, d.v1) + kinetic(d.m2, d.v2),
      after(d) { return kinetic(d.m1, d.u1) + kinetic(d.m2, this.answer(d)); },
      elastic(d) { return near(this.before(d), this.after(d), 1); },
      brief: () => "The taxi and a bakkie meet head-on. Both have test bumpers. The taxi's velocity after the crash is known. Set the drone to follow the bakkie, then decide what type of collision it was.",
      given: d => [["Taxi", `${num(d.m1)} kg at ${signed(d.v1)} ${V}`], ["Bakkie", `${num(d.m2)} kg at ${signed(d.v2)} ${V}`], ["Taxi afterwards", `${signed(d.u1)} ${V}`]],
      note: "Right is positive. Ignore friction.",
      control: { label: "Bakkie's velocity after", unit: V, min: -15, max: 15, step: 0.5, start: 0, signed: true },
      choice: { label: "Type of collision", options: ["Elastic", "Inelastic"] },
      run(d, a) { return { kind: "pair", other: "bakkie", m1: d.m1, v1: d.v1, u1: d.u1, m2: d.m2, v2: d.v2, u2: this.answer(d), dt: 0.12, drone: a, watch: 2, springy: this.elastic(d) }; },
      judge(d, a, pick) {
        const u = this.answer(d), vOk = near(a, u, 0.01), type = this.elastic(d) ? "Elastic" : "Inelastic", tOk = pick === type;
        if (vOk && tOk) return ok("Case closed", `The bakkie moves at ${signed(u)} ${V}. Kinetic energy ${this.elastic(d) ? "stayed at " + num(this.before(d)) + " J, so the collision is elastic" : `dropped from ${num(this.before(d))} J to ${num(this.after(d))} J, so the collision is inelastic`}.`);
        if (vOk) return no("type", "Velocity right, type wrong", "Momentum is conserved in both types. Compare the total kinetic energy before and after.");
        const wrongSign = (d.m1 * d.v1 + d.m2 * -d.v2 - d.m1 * d.u1) / d.m2;
        const more = tOk ? " The collision type is right." : "";
        if (near(a, -u, 0.01) && u) return no("sign", "The drone flew the wrong way", "The size is right. Check which way the bakkie ends up moving." + more);
        if (near(a, wrongSign, 0.01)) return no("sign-before", "The drone lost the bakkie", "Before the crash the bakkie moves left, so its momentum is negative." + more);
        return no("other", "The drone lost the bakkie", "Add the momenta before the crash, with signs. Take away the taxi's momentum after it, and the rest belongs to the bakkie." + more);
      },
      working(d) {
        const u = this.answer(d), b = n => `(${num(n)})`;
        return ["Σp<sub>before</sub> = Σp<sub>after</sub>", `${b(d.m1)}${b(d.v1)} + ${b(d.m2)}${b(d.v2)} = ${b(d.m1)}${b(d.u1)} + ${b(d.m2)}v`, `v = ${signed(u)} ${V}`,
          `ΣE<sub>k</sub> before = ${num(this.before(d))} J`, `ΣE<sub>k</sub> after = ${num(this.after(d))} J`, this.elastic(d) ? "Equal, so elastic" : "Not equal, so inelastic"];
      }
    }
  ];
  const ok = (head, text) => ({ ok: true, code: "correct", head, text });
  const no = (code, head, text) => ({ ok: false, code, head, text });

  // Full marks on the first test, half (rounded up) on the second, 1 on the third.
  const award = (marks, tries) => tries === 1 ? marks : tries === 2 ? Math.ceil(marks / 2) : 1;
  const level = pct => pct >= 80 ? 7 : pct >= 70 ? 6 : pct >= 60 ? 5 : pct >= 50 ? 4 : pct >= 40 ? 3 : pct >= 30 ? 2 : 1;

  const api = { missions, motion, force, kinetic, num, signed, award, level, NOSE, TRIES: 3 };
  if (typeof module !== "undefined" && module.exports) module.exports = api; else root.Missions = api;
})(this);
