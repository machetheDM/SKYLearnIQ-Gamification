// Screen, controls and scoring.
{
  const { missions, num, signed, force, award, level, TRIES, NOSE } = Missions;
  const $ = id => document.getElementById(id);
  const fresh = set => ({ set, i: 0, tries: 0, log: [], answers: [], outcome: null, value: null, pick: null, ended: false });
  let S = fresh(0), view = null, quiet = false, ghost = null, playing = false;

  const mission = () => missions[S.i];
  const data = () => mission().variants[S.set];
  const tie = t => t.replace(/(\d) (?=(kg|m|N|s|J)\b)/g, "$1\u00a0"); // keep a number and its unit on one line
  const show = v => { const c = mission().control; return (c.signed ? signed(v) : num(v)) + " " + c.unit; };

  // ---- sound, made in code so there is nothing to download
  let audio = null;
  const wake = () => { try { audio = audio || new (window.AudioContext || window.webkitAudioContext)(); audio.resume(); } catch { audio = null; } };
  function bang(soft) {
    if (!audio || quiet) return;
    const t = audio.currentTime, len = soft ? 0.35 : 0.9, buf = audio.createBuffer(1, audio.sampleRate * len, audio.sampleRate), d = buf.getChannelData(0);
    for (let i = 0; i < d.length; i++) d[i] = (Math.random() * 2 - 1) * Math.pow(1 - i / d.length, 3);
    const n = audio.createBufferSource(), f = audio.createBiquadFilter(), g = audio.createGain();
    n.buffer = buf; f.type = "lowpass"; f.frequency.value = soft ? 260 : 1500; g.gain.value = 0.5; n.connect(f); f.connect(g); g.connect(audio.destination); n.start(t);
  }
  function chime(good) {
    if (!audio || quiet) return;
    (good ? [523, 659, 784] : [294, 233]).forEach((hz, i) => {
      const o = audio.createOscillator(), g = audio.createGain(), t = audio.currentTime + i * 0.13;
      o.frequency.value = hz; o.type = "triangle"; g.gain.setValueAtTime(0.16, t); g.gain.exponentialRampToValueAtTime(0.001, t + 0.35); o.connect(g); g.connect(audio.destination); o.start(t); o.stop(t + 0.36);
    });
  }

  // ---- force-time graph
  const pulse = s => ({ F: Math.abs(force(s)), dt: s.dt });
  function graph(s, t) {
    const box = $("graph"), now = pulse(s), W = 220, H = 96, L = 6, B = 18, span = s.limit ? 0.3 : 0.2;
    const top = Math.max(now.F, ghost ? ghost.F : 0, s.limit || 0) * 1.2, X = v => L + Math.min(v / span, 1) * (W - L - 6), Y = F => H - B - F / top * (H - B - 6);
    const upto = Math.max(0, Math.min(t, now.dt)), rect = (p, w, c) => `<rect class="${c}" x="${X(0)}" y="${Y(p.F)}" width="${X(w) - X(0)}" height="${Y(0) - Y(p.F)}"/>`;
    box.innerHTML = (ghost ? rect(ghost, ghost.dt, "ghost") : "") + (upto ? rect(now, upto, "now") : "") +
      (s.limit ? `<line class="limit" x1="${X(0)}" x2="${W - 6}" y1="${Y(s.limit)}" y2="${Y(s.limit)}"/><text class="limit" x="${W - 6}" y="${Y(s.limit) - 4 < 12 ? Y(s.limit) + 13 : Y(s.limit) - 4}" text-anchor="end">Safe limit</text>` : "") +
      `<path class="axis" d="M${X(0)} 4V${Y(0)}H${W - 4}"/><text x="${W - 6}" y="${H - 4}" text-anchor="end">${num(span)} s</text><text x="${L}" y="${H - 4}">0</text>`;
    $("area").textContent = upto >= now.dt && (mission().id !== "impulse" || S.log[S.i]) ? `${num(now.F, 0)} N × ${num(now.dt)} s = ${num(now.F * now.dt, 0)} N·s` : "Force × time = impulse";
  }

  // ---- screens
  function progress() {
    $("steps").innerHTML = missions.map((m, i) => {
      const r = S.log[i], state = r ? (r.got ? "won" : "lost") : i === S.i && !S.ended ? "here" : "";
      return `<li class="${state}"${state === "here" ? ' aria-current="step"' : ""}><span>${m.concept}${r ? `: ${r.got} of ${r.marks}` : ""}</span></li>`;
    }).join("");
    $("score").textContent = `${S.log.reduce((n, r) => n + r.got, 0)} / 20 marks`;
  }
  function limits() {
    const m = mission(), c = m.control, v = S.value;
    $("value").textContent = show(v); $("dial").setAttribute("aria-valuetext", show(v));
    $("dial").value = v; $("less").disabled = v <= c.min; $("more").disabled = v >= c.max;
    if (m.zone) {
      const z = m.zone(data(), v);
      $("extra").textContent = `Crumple zone: ${num(z)} m of the ${num(NOSE)} m in front of the driver`;
      if (view && !playing && !S.outcome) view.zone(z > NOSE + 1e-9 ? 0xe0342b : 0xffd21f);
    } else $("extra").textContent = "";
  }
  function setValue(v) { const c = mission().control; S.value = +Math.min(c.max, Math.max(c.min, v)).toFixed(4); limits(); }

  function render() {
    const over = S.ended; $("play").hidden = over; $("end").hidden = !over; document.body.classList.toggle("over", over);
    progress(); if (over) { $("hud").hidden = true; $("speed").textContent = ""; return finish(); }
    const m = mission(), d = data(), c = m.control;
    $("title").textContent = m.title; $("concept").textContent = `${m.concept}, ${m.marks} marks`;
    $("brief").textContent = tie(m.brief(d));
    $("given").innerHTML = m.given(d).map(([k, v]) => `<div><dt>${k}</dt><dd>${v}</dd></div>`).join("");
    $("note").textContent = m.note || "";
    $("dialLabel").textContent = c.label; Object.assign($("dial"), { min: c.min, max: c.max, step: c.step });
    if (S.value == null) S.value = c.start; limits();
    $("choice").hidden = !m.choice;
    if (m.choice) {
      $("choiceLabel").textContent = m.choice.label;
      $("options").innerHTML = m.choice.options.map(o => `<button type="button" id="pick-${o}" aria-pressed="${S.pick === o}" data-pick="${o}">${o}</button>`).join("");
    }
    controls();
    if (view && !playing) { view.setup({ ...m.run(d, S.value), boardLabel: label(m) }); limits(); }
    $("hud").hidden = m.id === "momentum"; $("speed").textContent = "";
    if (m.id !== "momentum") graph(m.run(d, S.value), -1);
  }
  const label = m => ({ momentum: "Momentum at impact", impulse: "Change in momentum", crumple: "Net force on taxi" })[m.id] || "";
  function controls() {
    const m = mission(), o = S.outcome, left = TRIES - S.tries, closed = o && (o.ok || !left);
    $("set").hidden = !!o; $("result").hidden = !o;
    $("go").disabled = playing || (m.choice && !S.pick);
    $("go").textContent = playing ? "Testing…" : m.choice && !S.pick ? "Choose the collision type" : "Run crash test";
    for (const id of ["dial", "less", "more"]) $(id).disabled = playing || $(id).disabled && id !== "dial";
    if (!playing) { limits(); $("dial").disabled = false; }
    $("options").querySelectorAll("button").forEach(b => { b.disabled = playing; });
    $("left").textContent = `${left} ${left === 1 ? "test" : "tests"} left. This one is worth ${award(m.marks, S.tries + 1)} of ${m.marks} marks.`;
    if (!o) return;
    $("result").className = o.ok ? "good" : "bad";
    $("head").textContent = o.head; $("why").textContent = tie(o.text);
    $("earned").textContent = o.ok ? `${award(m.marks, S.tries)} of ${m.marks} marks` : closed ? `0 of ${m.marks} marks. Here is how to work it out.` : `${left} ${left === 1 ? "test" : "tests"} left`;
    $("working").hidden = !closed; $("working").innerHTML = closed ? m.working(data()).map(l => `<li>${l}</li>`).join("") : "";
    $("next").textContent = !closed ? "Adjust and test again" : S.i === missions.length - 1 ? "See my results" : "Next mission";
  }

  function crash() {
    if (playing) return; wake();
    const m = mission(), d = data(), s = m.run(d, S.value), out = m.judge(d, S.value, S.pick);
    playing = true; controls();
    const settle = () => {
      if (!playing) return; playing = false;
      S.tries++; S.answers.push({ value: S.value, pick: S.pick, code: out.code }); S.outcome = out;
      if (out.ok || S.tries >= TRIES) S.log[S.i] = { id: m.id, concept: m.concept, marks: m.marks, got: out.ok ? award(m.marks, S.tries) : 0, tries: S.tries, answers: S.answers };
      ghost = m.id === "crumple" && !out.ok ? pulse(s) : null;
      if (s.kind !== "pair" && view && (m.id !== "impulse" || out.ok || S.tries >= TRIES)) view.board(label(m), s.board, s.boardUnit, out.ok ? "#4ade80" : "#ff8a80");
      if (m.id === "impulse" && S.log[S.i]) graph(s, 9); // the area is the answer, so it waits until the mission is over
      chime(out.ok); progress(); controls(); $("head").focus({ preventScroll: true }); $("result").scrollIntoView({ block: "nearest" });
    };
    if (!view) { graph(s, 9); return settle(); }
    view.onHit = q => bang(q.kind === "bounce");
    $("scene").scrollIntoView({ block: "nearest" });
    view.play(s, (t, now, slow) => {
      if (m.id !== "momentum") graph(s, t);
      $("speed").textContent = (s.kind === "pair" && t > 0 ? "" : `Taxi ${s.kind === "wall" ? num(now.w1, 1) : signed(now.w1, 1)} m·s⁻¹`) + (slow ? (s.kind === "pair" ? "Slow motion" : ", slow motion") : "");
    }, settle);
  }
  function next() {
    const closed = !!S.log[S.i];
    S.outcome = null;
    if (closed) { S.i++; S.tries = 0; S.answers = []; S.value = S.pick = null; ghost = null; if (S.i >= missions.length) { S.i = missions.length - 1; S.ended = true; } }
    render(); $("panel").scrollTop = 0;
  }

  const total = () => { const got = S.log.reduce((n, r) => n + r.got, 0); return { got, pct: Math.round(got / 20 * 100) }; };
  function finish() {
    const { got, pct } = total(), weak = S.log.filter(r => r.got < r.marks / 2 + 0.01).map(r => r.concept);
    $("pct").textContent = pct + "%"; $("sum").textContent = `${got} of 20 marks, NSC level ${level(pct)}`;
    $("advice").textContent = weak.length ? `Revise next: ${weak.join("; ")}.` : got === 20 ? "Every mission solved on the first test." : "All five concepts are in good shape. Play again to solve each one on the first test.";
    $("bars").innerHTML = S.log.map(r => `<li><span>${r.concept}</span><b>${r.got} / ${r.marks}</b><i><u style="width:${r.got / r.marks * 100}%"></u></i></li>`).join("");
    $("copied").textContent = "";
  }
  const report = () => { const { got, pct } = total(); return [`SKYLearnIQ Quest: Momentum and Impulse`, `${got}/20 (${pct}%), number set ${S.set + 1}`, ...S.log.map(r => `${r.concept}: ${r.got}/${r.marks}, ${r.tries} ${r.tries === 1 ? "test" : "tests"} (${r.answers.map(a => a.code).join(", ")})`)].join("\n"); };

  // ---- events
  $("dial").addEventListener("input", e => setValue(+e.target.value));
  $("less").addEventListener("click", () => setValue(S.value - mission().control.step));
  $("more").addEventListener("click", () => setValue(S.value + mission().control.step));
  $("options").addEventListener("click", e => { const p = e.target.dataset.pick; if (!p || playing) return; S.pick = p; $("options").querySelectorAll("button").forEach(b => b.setAttribute("aria-pressed", b.dataset.pick === p)); controls(); });
  $("go").addEventListener("click", crash);
  $("next").addEventListener("click", next);
  $("sound").addEventListener("click", () => { quiet = !quiet; $("sound").textContent = quiet ? "Sound off" : "Sound on"; $("sound").setAttribute("aria-pressed", !quiet); });
  $("again").addEventListener("click", () => { const sets = missions[0].variants.length; S = fresh((S.set + 1 + Math.floor(Math.random() * (sets - 1))) % sets); ghost = null; render(); });
  $("copy").addEventListener("click", async () => { try { await navigator.clipboard.writeText(report()); $("copied").textContent = "Copied. Paste it into a message to your teacher."; } catch { $("copied").textContent = report(); } });

  // ---- start
  const begin = saved => {
    if (saved && saved.S && saved.S.log) S = saved.S;
    try { view = createView($("scene")); } catch (e) { console.error(e); $("no3d").hidden = false; }
    window.quest = { state: () => S, busy: () => playing };
    render();
    if (document.fonts && document.fonts.ready) document.fonts.ready.then(() => { if (!playing && !S.outcome && !S.ended) render(); });
  };
  const hot = window.claude && window.claude.hot;
  if (hot && hot.snapshot) hot.snapshot(() => ({ S }));
  if (hot && hot.ready) hot.ready(begin); else begin(hot && hot.data);
}
