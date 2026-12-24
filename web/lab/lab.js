// The page around the 3D bench: the list of experiments, controls, table, graph and questions.
const $ = id => document.getElementById(id);
// Text from the lab may use <sub> and <sup> and nothing else.
const T = s => String(s).replace(/&/g, "&amp;").replace(/</g, "&lt;").replace(/&lt;(\/?su[bp])>/g, "<$1>").replace(/"/g, "&quot;")
  .replace(/(\d) (?=(?:kg|g|m|cm|mm|km|N|s|min|h|J|kJ|W|kW|V|Ω|A|C|µC|nC|Hz|K|°C|kPa|mol|dm|cm³|dm³|eV|T)(?![\w]))/g, "$1\u00a0");      // a number stays with its unit
let lab, view, info = null, tab = "prepare", last = 0, shown = "", subject = "All", busy = false, slow = 0;

const KIND = { Formal: "Formal experiment", Informal: "Informal experiment", Demonstration: "Demonstration", Exam: "Exam problem" };
const list = items => items.map(i => `<li>${T(i)}</li>`).join("");

// ---- the list of experiments
let all = [], exam = false;
function home() {
  info = null; $("home").hidden = false; $("lab").hidden = $("back").hidden = true;
  const names = exam ? { All: "All", Physics: "Paper 1: physics", Chemistry: "Paper 2: chemistry" } : { All: "All", Physics: "Physics", Chemistry: "Chemistry" };
  $("sorts").innerHTML = ["Experiments", "Exam problems"].map((n, i) => `<button type="button" id="sort-${i}" data-e="${i}" aria-pressed="${!!i === exam}">${n}</button>`).join("");
  $("papers").innerHTML = Object.entries(names).map(([s, n]) => `<button type="button" id="pick-${s}" data-s="${s}" aria-pressed="${s === subject}">${n}</button>`).join("");
  const here = all.filter(e => (e.kind === "Exam") === exam && (subject === "All" || e.subject === subject)), topics = [...new Set(here.map(e => e.topic))];
  $("topics").innerHTML = topics.map(t => `<section class="topic"><h2>${T(t)}</h2><div class="cards">${here.filter(e => e.topic === t).map(e => `<button type="button" class="card" data-open="${T(e.id)}"><i>${KIND[e.kind]}</i><b>${T(e.title)}</b><span>${T(e.aim)}</span></button>`).join("")}</div></section>`).join("");
}
$("subjects").onclick = e => { const d = e.target.dataset; if (d.s) subject = d.s; else if (d.e) exam = d.e === "1"; else return; home(); };
$("topics").onclick = e => { const c = e.target.closest("[data-open]"); if (c) location.hash = c.dataset.open; };
$("back").onclick = () => { location.hash = ""; };

// ---- one experiment
async function open(id, seed = 1 + Math.floor(Math.random() * 1e6)) {
  busy = true; info = JSON.parse(lab.Open(id, seed)); exam = info.kind === "Exam"; shownAt = -1; $("lab").classList.toggle("exam", exam);
  $("back").textContent = exam ? "All exam problems" : "All experiments";
  $("home").hidden = true; $("lab").hidden = $("back").hidden = false;
  $("title").innerHTML = T(info.title); $("topic").textContent = `${info.topic}, ${KIND[info.kind].toLowerCase()}`;
  $("prepare").innerHTML = (exam ? `<div class="problem">${info.problem.map(p => `<p>${T(p)}</p>`).join("")}</div>` : `<p>${T(info.aim)}</p>`) + `<h3>What to do</h3><ol>${list(info.method)}</ol>`
    + (info.variables.length ? `<h3>Variables</h3><dl class="facts">${info.variables.map(([k, v]) => `<dt>${T(k)}</dt><dd>${T(v)}</dd>`).join("")}</dl>` : "")
    + (info.safety.length ? `<h3>Safety in a real laboratory</h3><ul>${list(info.safety)}</ul>` : "")
    + (info.sheet.length ? `<h3>Data sheet</h3><ul>${list(info.sheet)}</ul>` : "")
    + (exam ? `<h3>Practise on the real papers</h3><p>These past questions use the same idea. This problem has its own words and numbers.</p><ul>${list(info.past)}</ul>` : "")
    + `<h3>About this model</h3><p>${T(info.model)}</p><button type="button" class="main wide" id="begin" style="margin-top:16px">${exam ? "See the scene" : "Go to the bench"}</button>`;
  $("begin").onclick = () => show("do");
  for (const k in picks) delete picks[k];
  $("questions").innerHTML = $("controls").innerHTML = ""; shown = ""; show("prepare");
  try { await view.open(info); } catch (e) { console.error(e); $("message").textContent = "The 3D bench could not load. Check your connection and open the experiment again."; }
  busy = false; last = 0; panel();
}
function show(t) {
  tab = t;
  const names = { prepare: exam ? "Problem" : "Prepare", do: exam ? "Scene" : info.kind === "Demonstration" ? "Watch" : "Experiment", questions: "Questions" };
  $("tabs").innerHTML = Object.entries(names).map(([k, n]) => `<button type="button" role="tab" id="tab-${k}" data-t="${k}" aria-selected="${k === t}">${n}</button>`).join("");
  for (const k in names) $(k).hidden = k !== t;
  $("panel").scrollTop = 0;
}
$("tabs").onclick = e => { if (e.target.dataset.t) show(e.target.dataset.t); };
const act = (kind, id, value = "") => { lab.Act(kind, String(id), String(value)); panel(); };

function panel() {
  if (!info) return;
  const s = JSON.parse(lab.State());
  const readings = s.readings.map(([n, v]) => `<div><dt>${T(n)}</dt><dd>${T(v)}</dd></div>`).join(""); if ($("readings").innerHTML !== readings) $("readings").innerHTML = readings;
  if ($("message").textContent !== s.message) $("message").textContent = s.message;
  if ($("say") && $("say").textContent !== s.message) $("say").textContent = s.message;
  controls(s.controls);
  const key = JSON.stringify([s.rows, s.graph, s.questions, s.open, s.full]); if (key === shown) return; shown = key;
  $("results").innerHTML = (info.columns.length ? `<button type="button" class="wide main" id="record"${s.full ? " disabled" : ""}>Record these readings</button>` : "")
    + (s.rows.length ? `<h3>Results</h3><div class="scroll"><table><thead><tr>${info.columns.map(c => `<th>${T(c)}</th>`).join("")}<th></th></tr></thead><tbody>${s.rows.map((r, i) => `<tr>${r.map(c => `<td>${T(c)}</td>`).join("")}<td>${s.canDelete ? `<button type="button" data-del="${i}" aria-label="Delete row ${i + 1}">✕</button>` : ""}</td></tr>`).join("")}</tbody></table></div>` : "")
    + (s.graph ? graph(s.graph) : "");
  questions(s);
}
$("results").onclick = e => { if (e.target.id === "record") act("record", ""); else if (e.target.dataset.del) act("delete", e.target.dataset.del); };

function controls(cs) {
  const shape = cs.map(c => c.id + c.type + (c.options || "")).join();
  if ($("controls").dataset.shape !== shape || !$("controls").innerHTML) {
    $("controls").dataset.shape = shape;
    $("controls").innerHTML = cs.map(c => c.type === "slider" ? `<div class="control"><label for="c-${c.id}"><span></span><output></output></label><div class="slide"><button type="button" data-nudge="-1" data-id="${c.id}" aria-label="Less">−</button><input type="range" id="c-${c.id}" data-id="${c.id}" min="${c.min}" max="${c.max}" step="${c.step}"><button type="button" data-nudge="1" data-id="${c.id}" aria-label="More">+</button></div></div>`
      : c.type === "choice" ? `<div class="control"><div class="name">${T(c.label)}</div><div class="options">${c.options.map((o, i) => `<button type="button" id="c-${c.id}-${i}" data-id="${c.id}" data-pick="${i}">${T(o)}</button>`).join("")}</div></div>`
        : `<div class="control"><button type="button" class="wide" id="c-${c.id}" data-id="${c.id}" data-press="1"></button></div>`).join("");
  }
  for (const c of cs) {
    if (c.type === "slider") { const i = $("c-" + c.id), box = i.closest(".control"); if (document.activeElement !== i || +i.value !== c.value) i.value = c.value; box.querySelector("span").innerHTML = T(c.label); box.querySelector("output").textContent = c.text; i.setAttribute("aria-valuetext", c.text); box.querySelectorAll("button,input").forEach(b => { b.disabled = !c.on; }); }
    else if (c.type === "choice") c.options.forEach((_, i) => { const b = $(`c-${c.id}-${i}`); b.setAttribute("aria-pressed", i === c.index); b.disabled = !c.on; });
    else { const b = $("c-" + c.id); if (b.innerHTML !== T(c.label)) b.innerHTML = T(c.label); b.disabled = !c.on; b.classList.toggle("main", !!c.main && !!c.on); }
  }
}
$("controls").addEventListener("input", e => { if (e.target.type === "range") act("set", e.target.dataset.id, e.target.value); });
$("controls").addEventListener("click", e => { const b = e.target.closest("button"); if (!b) return; const d = b.dataset; if (d.nudge) act("nudge", d.id, d.nudge); else if (d.pick) act("set", d.id, d.pick); else act("press", d.id); });

function graph(g) {
  const W = 380, H = 250, L = 52, B = 44, R = 12, P = 12, X = v => (L + v * (W - L - R)).toFixed(1), Y = v => (H - B - v * (H - B - P)).toFixed(1);
  const pairs = p => { const o = []; for (let i = 0; i < p.length; i += 2) o.push([p[i], p[i + 1]]); return o; };
  return `<h3>${T(g.title || "Graph")}</h3><svg viewBox="0 0 ${W} ${H}" role="img" aria-label="${T(g.y)} against ${T(g.x)}">`
    + g.xt.map(([a, t]) => `<path class="grid" d="M${X(a)} ${Y(0)}V${Y(1)}"/><text x="${X(a)}" y="${H - B + 16}" text-anchor="middle">${T(t)}</text>`).join("")
    + g.yt.map(([a, t]) => `<path class="grid" d="M${X(0)} ${Y(a)}H${X(1)}"/><text x="${L - 6}" y="${+Y(a) + 4}" text-anchor="end">${T(t)}</text>`).join("")
    + `<path class="axis" d="M${X(0)} ${Y(1)}V${Y(0)}H${X(1)}"/><text x="${(L + W) / 2}" y="${H - 6}" text-anchor="middle">${T(g.x)}</text><text transform="translate(12 ${(H - B) / 2 + 6}) rotate(-90)" text-anchor="middle">${T(g.y)}</text>`
    + g.lines.map(l => `<polyline fill="none" stroke="#${l.c}" stroke-width="2" points="${pairs(l.p).map(([a, b]) => X(a) + "," + Y(b)).join(" ")}"/>`).join("")
    + g.marks.map(l => pairs(l.p).map(([a, b]) => `<circle cx="${X(a)}" cy="${Y(b)}" r="4" fill="#${l.c}"/>`).join("")).join("") + `</svg>`
    + (g.keys.length > 1 ? `<div class="keys">${g.keys.map(([c, n]) => `<span><i style="background:#${c}"></i>${T(n)}</span>`).join("")}</div>` : "");
}

let shownAt = -1;                    // the question whose moment the scene shows
const picks = {};                    // options ticked but not yet checked, by question
function answers(q, i) {
  if (q.number) return `<form class="type" data-q="${i}"><input id="q-${i}" inputmode="text" autocomplete="off" aria-label="Your answer" value="${T(q.typed)}"${q.closed ? " disabled" : ""}><span>${T(q.unit)}</span>${q.closed ? "" : `<button class="main">Check</button>`}</form>`;
  const on = k => q.many ? (q.closed ? q.chosen : picks[i] || q.chosen).includes(k) : k === q.picked, right = k => q.closed && (q.many ? q.rights.includes(k) : k === q.right);
  return `<div class="options">${q.options.map((o, k) => `<button type="button" id="q-${i}-${k}" data-q="${i}" data-o="${k}"${q.many ? ` data-many="1"` : ""} aria-pressed="${on(k)}"${q.closed ? " disabled" : ""}>${T(o)}${right(k) ? " ✓" : ""}</button>`).join("")}</div>`
    + (q.many && !q.closed ? `<button type="button" class="main wide" id="qc-${i}" data-check="${i}">Check</button>` : "");
}
function questions(s) {
  if (!s.open) { $("questions").innerHTML = `<p>Record ${s.needed} ${s.needed === 1 ? "row" : "rows"} of results first. You have ${s.rows.length}.</p>`; return; }
  const typed = {}; $("questions").querySelectorAll("input").forEach(i => { typed[i.id] = i.value; }); const focus = document.activeElement && document.activeElement.id;
  const reread = $("reread") && $("reread").open;
  $("questions").innerHTML = (exam ? `<details id="reread"${reread ? " open" : ""}><summary>Read the problem again</summary><div class="problem">${info.problem.map(p => `<p>${T(p)}</p>`).join("")}</div></details>` : "")
    + s.questions.map((q, i) => `<div class="question"><p>${T(q.at) || i + 1 + "."} ${T(q.ask)} <span class="marks">(${q.marks})</span></p>`
    + (q.show ? `<button type="button" class="show" id="qs-${i}" data-show="${i}">Show me in the scene</button>` : "")
    + answers(q, i)
    + (q.feedback ? `<div class="feedback ${q.closed ? (q.got ? "good" : "bad") : ""}" role="status">${T(q.feedback)}${q.closed ? `<br><b>${q.got} of ${q.marks} ${q.marks === 1 ? "mark" : "marks"}</b>` : ""}${q.working.length ? `<ul>${list(q.working)}</ul>` : ""}</div>` : "")
      + (q.prove ? `<button type="button" class="show" id="qp-${i}" data-prove="${i}">See why in the scene</button>` : "")
      + (shownAt === i ? `<p id="say" role="status">${T(s.message)}</p>` : "") + `</div>`).join("")
    + (s.finished ? `<p id="total">${s.got} of ${s.total} marks (${s.percent}%)</p><button type="button" class="main wide" id="copy">Copy my results</button><button type="button" class="wide" id="again">Do it again with new values</button><p id="copied" role="status"></p>` : "");
  for (const id in typed) if ($(id) && !$(id).disabled) $(id).value = typed[id];
  if (focus && $(focus)) $(focus).focus({ preventScroll: true });
  if (s.finished) {
    $("copy").onclick = async () => { try { await navigator.clipboard.writeText(s.report); $("copied").textContent = "Copied. Paste it into a message to your teacher."; } catch { $("copied").textContent = s.report; } };
    $("again").onclick = () => open(info.id);
  }
}
$("questions").addEventListener("submit", e => { e.preventDefault(); const i = e.target.dataset.q; act("answer", i, $("q-" + i).value); });
$("questions").addEventListener("click", e => { const b = e.target.closest("button"); if (!b) return; const d = b.dataset;
  if (d.many) { const i = +d.q, o = +d.o, now = picks[i] || JSON.parse(lab.State()).questions[i].chosen; picks[i] = now.includes(o) ? now.filter(x => x !== o) : [...now, o]; b.setAttribute("aria-pressed", picks[i].includes(o)); }
  else if (d.check) act("answer", d.check, (picks[d.check] || JSON.parse(lab.State()).questions[d.check].chosen).join());
  else if (d.o) act("answer", d.q, d.o);
  else if (d.show || d.prove) { shownAt = +(d.show || d.prove); shown = ""; act(d.show ? "show" : "prove", shownAt); $("say").scrollIntoView({ block: "nearest" }); } });

// ---- time
function frame(now) {
  requestAnimationFrame(frame);
  if (!info || busy) { last = now; return; }
  const dt = Math.min(0.1, last ? (now - last) / 1000 : 0.016); last = now;
  view.draw(JSON.parse(lab.Frame(dt)), dt);
  if ((slow += dt) > 0.15) { slow = 0; if (!document.activeElement || document.activeElement.type !== "text") panel(); else { const s = JSON.parse(lab.State()); $("message").textContent = s.message; } }
}
const route = () => { const id = location.hash.slice(1); if (all.some(e => e.id === id)) open(id); else home(); };

// ---- start
try {
  const { dotnet } = await import("./framework/dotnet.js");
  const { getAssemblyExports, getConfig } = await dotnet.create();
  lab = (await getAssemblyExports(getConfig().mainAssemblyName)).Host;
  all = JSON.parse(lab.List()); view = createLabView($("scene")); view.onTap = id => { if (tab !== "do") show("do"); act("tap", id, "0"); };
  await Promise.all(["500 16px Barlow", "700 16px Barlow", "700 16px \"Barlow Condensed\""].map(f => document.fonts.load(f))).catch(() => {});       // labels in the 3D view are painted once
  $("wait").hidden = true; addEventListener("hashchange", route); route(); requestAnimationFrame(frame);
  // For tests: open(id, seed) gives the same unknown values every time.
  window.labTest = { open, show, act, orbit: o => Object.assign(view.orbit, o), state: () => JSON.parse(lab.State()), run: seconds => { view.draw(JSON.parse(lab.Frame(seconds)), 1); panel(); }, busy: () => busy };
} catch (e) { console.error(e); $("wait").textContent = "The laboratory could not start in this browser. Try the latest Chrome, Edge, Firefox or Safari."; }
