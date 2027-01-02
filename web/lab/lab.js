// The page around the 3D bench: the list of experiments, controls, table, graph and questions.
const $ = id => document.getElementById(id);
// Text from the lab may use <sub> and <sup> and nothing else.
const plain = s => String(s).replace(/&/g, "&amp;").replace(/</g, "&lt;").replace(/&lt;(\/?su[bp])>/g, "<$1>").replace(/"/g, "&quot;")
  .replace(/(\d) (?=(?:kg|g|m|cm|mm|km|N|s|min|h|J|kJ|W|kW|V|Ω|A|C|µC|nC|Hz|K|°C|kPa|mol|dm|cm³|dm³|eV|T)(?![\w]))/g, "$1\u00a0");      // a number stays with its unit
// Mathematics stands between two ` signs. The lab's own code lays it out, and we keep what it made.
const made = new Map(), maths = m => { if (!made.has(m)) { if (made.size > 3000) made.clear(); made.set(m, lab.Maths(m)); } return made.get(m); };
// What touches mathematics stays on the same line as it: "(" before it, and a full stop, ")" or the end of "x-axis" after it.
const keep = (html, before, after) => {
  const a = html.indexOf("<svg"), b = html.indexOf("</svg>", a) + 6, c = html.lastIndexOf("<svg"), d = html.lastIndexOf("</svg>") + 6, hold = t => `<span class="keep">${t}</span>`;
  if (a < 0) return before + html + after;
  if (a === c) return html.slice(0, a) + hold(before + html.slice(a, b) + after) + html.slice(b);
  return html.slice(0, a) + (before ? hold(before + html.slice(a, b)) : html.slice(a, b)) + html.slice(b, c) + (after ? hold(html.slice(c, d) + after) : html.slice(c, d)) + html.slice(d);
};
const T = s => {
  const all = String(s).split("`"); if (all.length < 2) return plain(s);
  const before = i => (/[(\[]$/.exec(all[i - 1]) || [""])[0], after = i => (/^(?:-[a-z]+)?[.,;:?!)\]]*/.exec(all[i + 1] || "") || [""])[0];
  return all.map((p, i) => i % 2 ? (before(i) || after(i) ? keep(maths(p), before(i), after(i)) : maths(p))
    : plain(p.slice(i ? after(i - 1).length : 0, i < all.length - 1 && before(i + 1) ? -1 : undefined))).join("");
};
const words = s => String(s).replace(/`/g, "");                               // for places that show only plain letters
const put = (e, s) => { if (e.shown !== s) { e.shown = s; e.innerHTML = T(s); } };
let lab, view, info = null, tab = "prepare", last = 0, shown = "", subject = "All", busy = false, slow = 0;

const list = items => items.map(i => `<li>${T(i)}</li>`).join("");

// ---- the list of experiments
// A page can be for one subject only: <html data-only="Mathematics">.
const ONLY = document.documentElement.dataset.only || "", SCIENCE = "Physical Sciences";
let all = [], exam = false, field = ONLY || SCIENCE;
// Mathematics has a shelf for each grade. Some items stand on both, under the topic of that grade's papers.
const MATHS = "Mathematics", MATHS10 = "Mathematics Grade 10", isM = f => f === MATHS || f === MATHS10;
const fieldsOf = e => e.subject === MATHS ? (e.grades || [12]).map(g => g === 10 ? MATHS10 : MATHS) : [SCIENCE];
const fieldOf = e => { const f = fieldsOf(all.find(a => a.id === e.id) || e); return f.includes(field) ? field : f.includes(ONLY) ? ONLY : f[f.length - 1]; };
const topicOf = e => field === MATHS10 && e.topic10 ? e.topic10 : e.topic, paperOf = e => field === MATHS10 && e.paper10 ? e.paper10 : e.paper;
const fieldName = (f, fields) => f === MATHS && fields.includes(MATHS10) ? "Mathematics Grade 12" : f;
const labName = () => field === MATHS10 ? "SKYLearnIQ Mathematics Grade 10 lab" : isM(field) ? "SKYLearnIQ Mathematics lab" : "SKYLearnIQ virtual lab";
let backTo = "";                      // where the button in the header goes
const turn = to => { for (const id of ["home", "progress", "paper", "lab"]) $(id).hidden = id !== to; $("back").hidden = to === "home"; backTo = ""; clockOn = false; if (to !== "lab") sit = null; $("sitting").hidden = !sit; document.body.classList.toggle("sat", !!sit); };      // the page that shows
function home() {
  info = null; turn("home"); const m = isM(field), g12 = field === MATHS, stars = g12 ? JSON.parse(lab.Stars()) : [];
  $("name").textContent = labName();
  const names = m ? { All: "All", P1: "Paper 1", P2: "Paper 2" } : exam ? { All: "All", Physics: "Paper 1: physics", Chemistry: "Paper 2: chemistry" } : { All: "All", Physics: "Physics", Chemistry: "Chemistry" };
  if (!names[subject]) subject = "All";
  const fields = ONLY ? [] : [...new Set(all.flatMap(fieldsOf))]; $("fields").className = fields.length > 1 ? "fields-on" : "";
  $("fields").innerHTML = fields.length < 2 ? "" : fields.map(f => `<button type="button" data-f="${f}" aria-pressed="${f === field}">${fieldName(f, fields)}</button>`).join("");
  $("sorts").innerHTML = [m ? "Activities" : "Experiments", "Exam problems"].map((n, i) => `<button type="button" id="sort-${i}" data-e="${i}" aria-pressed="${!!i === exam}">${n}</button>`).join("");
  $("papers").innerHTML = Object.entries(names).map(([s, n]) => `<button type="button" id="pick-${s}" data-s="${s}" aria-pressed="${s === subject}">${n}</button>`).join("");
  const here = all.filter(e => fieldsOf(e).includes(field) && (e.kind === "Exam") === exam && (subject === "All" || (m ? "P" + paperOf(e) : e.subject) === subject)).sort((a, b) => field === MATHS10 ? a.order10 - b.order10 : 0), topics = [...new Set(here.map(topicOf))];
  $("topics").innerHTML = topics.map(t => `<section class="topic">${g12 ? starred(t, stars) : `<h2>${T(t)}</h2>`}<div class="cards">${here.filter(e => topicOf(e) === t).map(e => `<button type="button" class="card" data-open="${T(e.id)}"><i>${e.name}</i><b>${T(e.title)}</b><span>${T(e.aim)}</span></button>`).join("")}</div></section>`).join("");
  // Other pages of Mathematics have their buttons here, such as mock papers.
  const g10 = field === MATHS10 && all.some(e => e.kind === "Exam" && (e.grades || []).includes(10)); $("extras").hidden = !g12 && !g10;
  $("extras").innerHTML = g12 ? `<button type="button" id="to-progress" data-go="${MINE}">My progress</button><button type="button" id="to-papers" data-go="${MOCK}">Mock papers</button><span>${stars.filter(s => s.earned).length} of ${stars.length} stars earned</span>`
    : g10 ? `<button type="button" id="to-papers" data-go="${MOCK10}">Mock papers</button>` : "";
}
$("extras").onclick = e => { const b = e.target.closest("[data-go]"); if (b) location.hash = b.dataset.go; };
$("subjects").onclick = e => { const d = e.target.dataset; if (d.f) { field = d.f; subject = "All"; } else if (d.s) subject = d.s; else if (d.e) exam = d.e === "1"; else return; home(); };
$("topics").onclick = e => { const c = e.target.closest("[data-open]"); if (c) location.hash = c.dataset.open; };
$("back").onclick = () => { location.hash = backTo; };

// ---- one experiment
async function open(id, seed = 1 + Math.floor(Math.random() * 1e6)) {
  sit = null; busy = true; info = JSON.parse(lab.Open(id, seed)); exam = info.kind === "Exam"; field = fieldOf(info); shownAt = -1; $("lab").classList.toggle("exam", exam); const m = isM(field); $("lab").classList.toggle("mathematics", m);
  $("back").textContent = exam ? "All exam problems" : m ? "All activities" : "All experiments"; $("name").textContent = labName(); $("scene").setAttribute("aria-label", m ? "Scene" : "Laboratory bench");
  counted = false; const came = !$("progress").hidden || !$("paper").hidden; turn("lab");
  $("title").innerHTML = T(info.title); $("topic").textContent = `${topicOf(info)}, ${info.name.toLowerCase()}`;
  $("prepare").innerHTML = (exam ? `<div class="problem">${info.problem.map(p => `<p>${T(p)}</p>`).join("")}</div>` : `<p>${T(info.aim)}</p>`) + `<h3>What to do</h3><ol>${list(info.method)}</ol>`
    + (info.variables.length ? `<h3>Variables</h3><dl class="facts">${info.variables.map(([k, v]) => `<dt>${T(k)}</dt><dd>${T(v)}</dd>`).join("")}</dl>` : "")
    + (info.safety.length ? `<h3>Safety in a real laboratory</h3><ul>${list(info.safety)}</ul>` : "")
    + (info.sheet.length ? `<h3>${m ? "Information sheet" : "Data sheet"}</h3><ul>${list(info.sheet)}</ul>` : "")
    + (exam ? `<h3>Practise on the real papers</h3><p>These past questions use the same idea. This problem has its own words and numbers.</p><ul>${list(info.past)}</ul>` : "")
    + `<h3>${m ? "About this scene" : "About this model"}</h3><p>${T(info.model)}</p><button type="button" class="main wide" id="begin" style="margin-top:16px">${exam ? "See the scene" : m ? "Start exploring" : "Go to the bench"}</button>`;
  $("begin").onclick = () => show("do");
  for (const o of [picks, orders, fills, gapAt]) for (const k in o) delete o[k];
  $("questions").innerHTML = $("controls").innerHTML = ""; shown = ""; show("prepare"); if (came) $("title").focus();
  try { await view.open(info); view.fit(); } catch (e) { console.error(e); $("message").textContent = "The 3D bench could not load. Check your connection and open the experiment again."; }
  busy = false; last = 0; panel();
}
function show(t) {
  tab = t;
  const names = sit ? { questions: "Questions", do: "Scene" } : { prepare: exam ? "Problem" : isM(field) ? "Start" : "Prepare", do: exam ? "Scene" : isM(field) ? "Explore" : info.kind === "Demonstration" ? "Watch" : "Experiment", questions: "Questions" };
  $("tabs").innerHTML = Object.entries(names).map(([k, n]) => `<button type="button" role="tab" id="tab-${k}" data-t="${k}" aria-selected="${k === t}">${n}</button>`).join("");
  for (const k of ["prepare", "do", "questions"]) $(k).hidden = k !== t;
  $("panel").scrollTop = 0;
}
$("tabs").onclick = e => { if (e.target.dataset.t) show(e.target.dataset.t); };
const act = (kind, id, value = "") => { lab.Act(kind, String(id), String(value)); panel(); if (writing()) soon(400); };

// What changes all the time: the readings, the formula and the message.
function top(s) {
  const r = JSON.stringify(s.readings); if ($("readings").shown !== r) { $("readings").shown = r; $("readings").innerHTML = s.readings.map(([n, v]) => `<div><dt>${T(n)}</dt><dd>${T(v)}</dd></div>`).join(""); }
  put($("message"), s.message); put($("formula"), s.formula); $("formula").hidden = !s.formula;
  const o = view.orbit; $("straight").hidden = !isM(field) || Math.abs(o.yaw) + Math.abs(o.pitch) < 2 && Math.abs(o.zoom - 1) < 0.05;
}
$("straight").onclick = () => { Object.assign(view.orbit, { yaw: 0, pitch: 0, zoom: 1 }); panel(); };

function panel() {
  if (!info) return;
  const s = JSON.parse(lab.State()); if (s.finished && !counted) { counted = true; if (field === MATHS) keepItem(); }
  top(s); if ($("say")) put($("say"), s.message);
  controls(s.controls);
  const key = JSON.stringify([s.rows, s.graph, writing() ? s.questions.map(q => ({ ...q, typed: "" })) : s.questions, s.open, s.full]); if (key === shown) { usesControls(s); return; } shown = key;
  $("results").innerHTML = (info.columns.length ? `<button type="button" class="wide main" id="record"${s.full ? " disabled" : ""}>Record these readings</button>` : "")
    + (s.rows.length ? `<h3>Results</h3><div class="scroll"><table><thead><tr>${info.columns.map(c => `<th>${T(c)}</th>`).join("")}<th></th></tr></thead><tbody>${s.rows.map((r, i) => `<tr>${r.map(c => `<td>${T(c)}</td>`).join("")}<td>${s.canDelete ? `<button type="button" data-del="${i}" aria-label="Delete row ${i + 1}">✕</button>` : ""}</td></tr>`).join("")}</tbody></table></div>` : "")
    + (s.graph ? graph(s.graph) : "");
  questions(s); usesControls(s);
}
$("results").onclick = e => { if (e.target.id === "record") act("record", ""); else if (e.target.dataset.del) act("delete", e.target.dataset.del); };

// The controls stand under the scene, and also under a question that needs them. Each place has its own ids.
function controls(cs, host = $("controls"), pre = "c-") {
  const shape = cs.map(c => c.id + c.type + (c.options || "")).join();
  if (host.dataset.shape !== shape || !host.innerHTML) {
    host.dataset.shape = shape;
    host.innerHTML = cs.map(c => c.type === "slider" ? `<div class="control"><label for="${pre}${c.id}"><span></span><output></output></label><div class="slide"><button type="button" data-nudge="-1" data-id="${c.id}" aria-label="Less">−</button><input type="range" id="${pre}${c.id}" data-id="${c.id}" min="${c.min}" max="${c.max}" step="${c.step}"><button type="button" data-nudge="1" data-id="${c.id}" aria-label="More">+</button></div></div>`
      : c.type === "choice" ? `<div class="control"><div class="name">${T(c.label)}</div><div class="options">${c.options.map((o, i) => `<button type="button" id="${pre}${c.id}-${i}" data-id="${c.id}" data-pick="${i}">${T(o)}</button>`).join("")}</div></div>`
        : `<div class="control"><button type="button" class="wide" id="${pre}${c.id}" data-id="${c.id}" data-press="1"></button></div>`).join("");
  }
  for (const c of cs) {
    if (c.type === "slider") { const i = $(pre + c.id), box = i.closest(".control"); if (document.activeElement !== i || +i.value !== c.value) i.value = c.value; box.querySelector("span").innerHTML = T(c.label); put(box.querySelector("output"), c.text); i.setAttribute("aria-valuetext", words(c.text)); box.querySelectorAll("button,input").forEach(b => { b.disabled = !c.on; }); }
    else if (c.type === "choice") c.options.forEach((_, i) => { const b = $(`${pre}${c.id}-${i}`); b.setAttribute("aria-pressed", i === c.index); b.disabled = !c.on; });
    else { const b = $(pre + c.id); if (b.innerHTML !== T(c.label)) b.innerHTML = T(c.label); b.disabled = !c.on; b.classList.toggle("main", !!c.main && !!c.on); }
  }
}
const usesControls = (s) => s.questions.forEach((q, i) => { const host = $("uses-" + i); if (host) controls(s.controls.filter(c => q.uses.includes(c.id)), host, `u${i}-`); });
const slid = e => { if (e.target.type === "range") act("set", e.target.dataset.id, e.target.value); };
const pressed = b => { const d = b.dataset; if (d.nudge) act("nudge", d.id, d.nudge); else if (d.pick) act("set", d.id, d.pick); else act("press", d.id); };
$("controls").addEventListener("input", slid);
$("controls").addEventListener("click", e => { const b = e.target.closest("button"); if (b) pressed(b); });

function graph(g) {
  const W = 380, H = 250, L = 52, B = 44, R = 12, P = 12, X = v => (L + v * (W - L - R)).toFixed(1), Y = v => (H - B - v * (H - B - P)).toFixed(1);
  const pairs = p => { const o = []; for (let i = 0; i < p.length; i += 2) o.push([p[i], p[i + 1]]); return o; };
  return `<h3>${T(g.title || "Graph")}</h3><svg viewBox="0 0 ${W} ${H}" role="img" aria-label="${plain(words(g.y))} against ${plain(words(g.x))}">`
    + g.xt.map(([a, t]) => `<path class="grid" d="M${X(a)} ${Y(0)}V${Y(1)}"/><text x="${X(a)}" y="${H - B + 16}" text-anchor="middle">${T(t)}</text>`).join("")
    + g.yt.map(([a, t]) => `<path class="grid" d="M${X(0)} ${Y(a)}H${X(1)}"/><text x="${L - 6}" y="${+Y(a) + 4}" text-anchor="end">${T(t)}</text>`).join("")
    + `<path class="axis" d="M${X(0)} ${Y(1)}V${Y(0)}H${X(1)}"/><text x="${(L + W) / 2}" y="${H - 6}" text-anchor="middle">${plain(words(g.x))}</text><text transform="translate(12 ${(H - B) / 2 + 6}) rotate(-90)" text-anchor="middle">${plain(words(g.y))}</text>`
    + g.lines.map(l => `<polyline fill="none" stroke="#${l.c}" stroke-width="2" points="${pairs(l.p).map(([a, b]) => X(a) + "," + Y(b)).join(" ")}"/>`).join("")
    + g.marks.map(l => pairs(l.p).map(([a, b]) => `<circle cx="${X(a)}" cy="${Y(b)}" r="4" fill="#${l.c}"/>`).join("")).join("") + `</svg>`
    + (g.keys.length > 1 ? `<div class="keys">${g.keys.map(([c, n]) => `<span><i style="background:#${c}"></i>${T(n)}</span>`).join("")}</div>` : "");
}

let shownAt = -1;                    // the question whose moment the scene shows
const picks = {};                    // options ticked but not yet checked, by question
const orders = {}, fills = {}, gapAt = {};      // lines placed, gaps filled, and the gap that is open, by question
// ---- the answers of mathematics: a typed line, lines in order, gaps, and a drawing in the scene
function typed(i, q) {
  const shown = v => v.trim() ? `<small>You wrote:</small> ${maths(v)}` : "";
  return `<div class="reply"><form class="type" data-q="${i}"><input id="q-${i}" type="text" autocomplete="off" autocapitalize="off" autocorrect="off" spellcheck="false" enterkeyhint="done" data-see="1" aria-label="Your answer" placeholder="${plain(q.hint)}" value="${plain(q.typed)}"${q.closed ? " disabled" : ""}><span>${T(q.unit)}</span>${q.closed || writing() ? "" : `<button class="main">Check</button>`}</form>`
    + `<p class="typed" id="see-${i}">${q.closed ? (q.got === q.marks ? "" : `<small>Right answer:</small> ${maths(q.model)}`) : shown(q.typed)}</p>`
    + (q.closed ? "" : `<div class="keys-row">${q.keys.map(k => `<button type="button" tabindex="-1" data-key="${plain(k)}" data-in="q-${i}" aria-label="Type ${plain(k)}">${plain(k)}</button>`).join("")}</div>`) + `</div>`;
}
function steps(i, q) {
  if (q.closed) return `<p class="steps-name">The solution</p><ol class="steps mine">${q.order.map(k => `<li><button type="button" disabled><span>${T(q.lines[k])}</span></button></li>`).join("")}</ol>`;
  const mine = orders[i] || q.placed, left = q.lines.map((_, k) => k).filter(k => !mine.includes(k));
  return `<p class="steps-name">Your solution${mine.length ? ". Tap a line to take it out." : ": tap the lines below in the right order."}</p><ol class="steps mine">${mine.map(k => `<li><button type="button" id="st-${i}-${k}" data-out="${k}" data-q="${i}"><span>${T(q.lines[k])}</span></button></li>`).join("")}</ol>`
    + (left.length ? `<p class="steps-name">Lines to use</p><ul class="steps">${left.map(k => `<li><button type="button" id="st-${i}-${k}" data-in="${k}" data-q="${i}"><span>${T(q.lines[k])}</span></button></li>`).join("")}</ul>` : "")
    + (writing() ? "" : `<button type="button" class="main wide" data-place="${i}">Check</button>`);
}
function gaps(i, q) {
  const g = q.gaps, mine = fills[i] || g.picks, open = k => !q.closed && g.marks[k] !== 1, at = gapAt[i] !== undefined && open(gapAt[i]) ? gapAt[i] : g.options.findIndex((_, k) => open(k) && mine[k] < 0);
  const chip = k => { const v = q.closed ? g.rights[k] : mine[k], mark = g.marks[k]; return `<button type="button" class="gap${k === at ? " on" : ""}${v >= 0 ? " full" : ""}${mark === 1 ? " yes" : mark === -1 && (q.closed || !fills[i] || fills[i][k] === g.picks[k]) ? " no" : ""}" id="gp-${i}-${k}" data-gap="${k}" data-q="${i}"${open(k) ? "" : " disabled"} aria-label="Gap ${k + 1}${v >= 0 ? ": " + plain(words(g.options[k][v])) : ", empty"}">${v >= 0 ? T(g.options[k][v]) : "?"}</button>`; };
  const cell = c => c.split(/(\[\d+\])/).map(p => /^\[\d+\]$/.test(p) ? chip(+p.slice(1, -1)) : T(p)).join("");
  return `<table class="gaps">${g.heads.some(h => h) ? `<thead><tr>${g.heads.map(h => `<th>${T(h)}</th>`).join("")}</tr></thead>` : ""}<tbody>${g.rows.map(r => `<tr>${r.map(c => `<td>${cell(c)}</td>`).join("")}</tr>`).join("")}</tbody></table>`
    + (at >= 0 ? `<p class="steps-name">Choose for the open gap</p><div class="options">${g.options[at].map((o, k) => `<button type="button" id="go-${i}-${at}-${k}" data-fill="${k}" data-for="${at}" data-q="${i}" aria-pressed="${mine[at] === k}">${T(o)}</button>`).join("")}</div>` : "")
    + (q.closed || writing() ? "" : `<button type="button" class="main wide" data-fills="${i}">Check</button>`);
}
const draw = (i, q) => q.closed ? "" : writing() ? `<p class="steps-name">Your drawing counts as it stands in the scene.</p>` : `<div class="options"><button type="button" class="main" data-drawn="${i}">Check my drawing</button></div>`;

function answers(q, i) {
  if (q.kind) return { reply: typed, steps, gaps, draw }[q.kind](i, q);
  if (q.number) return `<form class="type" data-q="${i}"><input id="q-${i}" inputmode="text" autocomplete="off" aria-label="Your answer" value="${T(q.typed)}"${q.closed ? " disabled" : ""}><span>${T(q.unit)}</span>${q.closed || writing() ? "" : `<button class="main">Check</button>`}</form>`;
  const on = k => q.many ? (q.closed ? q.chosen : picks[i] || q.chosen).includes(k) : k === q.picked, right = k => q.closed && (q.many ? q.rights.includes(k) : k === q.right);
  return `<div class="options${q.solution ? " solution" : ""}">${q.options.map((o, k) => `<button type="button" id="q-${i}-${k}" data-q="${i}" data-o="${k}"${q.many ? ` data-many="1"` : ""} aria-pressed="${on(k)}"${q.closed ? " disabled" : ""}>${T(o)}${right(k) ? " ✓" : ""}</button>`).join("")}</div>`
    + (q.many && !q.closed && !writing() ? `<button type="button" class="main wide" id="qc-${i}" data-check="${i}">Check</button>` : "");
}
function questions(s) {
  if (!s.open) { $("questions").innerHTML = `<p>Record ${s.needed} ${s.needed === 1 ? "row" : "rows"} of results first. You have ${s.rows.length}.</p>`; return; }
  const texts = {}; $("questions").querySelectorAll("input").forEach(i => { texts[i.id] = i.value; }); const focus = document.activeElement && document.activeElement.id, m = isM(field);
  const reread = $("reread") && $("reread").open;
  $("questions").innerHTML = (sit ? `<div class="problem">${info.problem.map(p => `<p>${T(p)}</p>`).join("")}</div>${info.sheet.length ? `<details id="reread"${reread ? " open" : ""}><summary>Information sheet</summary><ul>${list(info.sheet)}</ul></details>` : ""}` : exam ? `<details id="reread"${reread ? " open" : ""}><summary>Read the problem again</summary><div class="problem">${info.problem.map(p => `<p>${T(p)}</p>`).join("")}</div></details>` : "")
    + s.questions.map((q, i) => `<div class="question"><p${sit ? ` id="ask-${i}" tabindex="-1"` : ""}>${T(q.at) || i + 1 + "."} ${T(q.ask)} <span class="marks">(${q.marks})</span></p>`
    + (q.show ? `<button type="button" class="show" id="qs-${i}" data-show="${i}">Show me in the scene</button>` : "")
    + (q.uses.length && !q.closed ? `<div class="uses" id="uses-${i}"></div>` : "")
    + answers(q, i)
    + (writing() ? `<p class="kept" id="kept-${i}"><span></span><button type="button" data-clear="${i}" aria-label="Clear my answer to ${q.at}" hidden>Clear</button></p>` : sit ? given(q) : "")
    + (q.feedback ? `<div class="feedback ${q.closed ? (q.got ? "good" : "bad") : ""}" role="status">${T(q.feedback)}${q.closed ? `<br><b>${q.got} of ${q.marks} ${q.marks === 1 ? "mark" : "marks"}</b>` : ""}${q.working.length ? `<ul>${list(q.working)}</ul>` : ""}</div>` : "")
      + (q.prove ? `<button type="button" class="show" id="qp-${i}" data-prove="${i}">See why in the scene</button>` : "")
      + (shownAt === i ? `<p id="say" role="status">${T(s.message)}</p>` : "") + `</div>`).join("")
    + (sit ? `<div class="pair big">${sit.i ? `<button type="button" data-turn="-1">Previous question</button>` : ""}${sit.i < P.parts.length - 1 ? `<button type="button" class="main" data-turn="1">Next question</button>` : `<button type="button" class="main" data-end="1">${sit.done ? "Back to my marks" : "Hand in"}</button>`}</div>`
      : s.finished ? `<p id="total">${s.got} of ${s.total} marks (${s.percent}%)</p><button type="button" class="main wide" id="copy">Copy my results</button><button type="button" class="wide" id="again">Do it again with new values</button><p id="copied" role="status"></p>${field === MATHS ? starLine() : ""}` : "");
  for (const id in texts) if ($(id) && !$(id).disabled) { $(id).value = texts[id]; if ($(id).dataset.see) see($(id)); }
  if (focus && $(focus)) $(focus).focus({ preventScroll: true });
  if (writing()) keptLines();
  if (s.finished && !sit) {
    $("copy").onclick = async () => { try { await navigator.clipboard.writeText(s.report); $("copied").textContent = "Copied. Paste it into a message to your teacher."; } catch { $("copied").textContent = s.report; } };
    $("again").onclick = () => open(info.id);
  }
}
const see = box => { const p = $("see-" + box.id.slice(2)); if (p) p.innerHTML = box.value.trim() ? `<small>You wrote:</small> ${maths(box.value.replace(/`/g, ""))}` : ""; };
$("questions").addEventListener("input", e => { if (e.target.dataset.see) see(e.target); else slid(e); if (writing() && e.target.type === "text") writes(e.target); });
$("questions").addEventListener("change", e => { if (writing() && e.target.type === "text") mark(+e.target.id.slice(2)); });
$("questions").addEventListener("pointerdown", e => { if (e.target.closest("[data-key]")) e.preventDefault(); });      // the box keeps the cursor
function key(b) {
  const box = $(b.dataset.in), k = b.dataset.key, t = k === "or" ? " or " : k === "√" ? "√(" : k; if (document.activeElement !== box) box.focus();
  const a = box.selectionStart, z = box.selectionEnd; box.value = box.value.slice(0, a) + t + box.value.slice(z); box.setSelectionRange(a + t.length, a + t.length); see(box); if (writing()) writes(box);
}
$("questions").addEventListener("submit", e => { e.preventDefault(); const i = e.target.dataset.q; if (writing()) mark(+i); else act("answer", i, $("q-" + i).value); });
$("questions").addEventListener("click", e => { const b = e.target.closest("button"); if (!b) return; const d = b.dataset, again = () => { shown = ""; panel(); }, q = () => JSON.parse(lab.State()).questions[+d.q];
  if (b.closest(".uses")) pressed(b);
  else if (d.key) key(b);
  else if (d.turn) go(sit.i + +d.turn);
  else if (d.end) location.hash = sit.done ? backTo : M("end-" + P.n);
  else if (d.clear) cleared(+d.clear);
  else if (writing() && d.in !== undefined) keepAnswer(d.q, [...q().placed, +d.in].join());
  else if (writing() && d.out !== undefined) keepAnswer(d.q, q().placed.filter(k => k !== +d.out).join());
  else if (writing() && d.fill) { const mine = [...q().gaps.picks]; mine[+d.for] = +d.fill; const next = mine.indexOf(-1); gapAt[d.q] = next < 0 ? +d.for : next; keepAnswer(d.q, mine.join()); }
  else if (writing() && d.many) { const o = +d.o, now = q().chosen; keepAnswer(d.q, (now.includes(o) ? now.filter(x => x !== o) : [...now, o]).join()); }
  else if (writing() && d.o) keepAnswer(d.q, d.o);
  else if (d.place) act("answer", d.place, (orders[d.place] || q0(d.place).placed).join());
  else if (d.fills) act("answer", d.fills, (fills[d.fills] || q0(d.fills).gaps.picks).join());
  else if (d.drawn) act("answer", d.drawn);
  else if (d.in !== undefined) { orders[d.q] = [...(orders[d.q] || q().placed), +d.in]; again(); }
  else if (d.out !== undefined) { orders[d.q] = (orders[d.q] || q().placed).filter(k => k !== +d.out); again(); }
  else if (d.gap) { gapAt[d.q] = +d.gap; again(); }
  else if (d.fill) { const g = q().gaps, mine = [...(fills[d.q] || g.picks)]; mine[+d.for] = +d.fill; fills[d.q] = mine; const next = mine.findIndex((v, k) => v < 0 && g.marks[k] !== 1); gapAt[d.q] = next < 0 ? +d.for : next; again(); }
  else if (d.many) { const i = +d.q, o = +d.o, now = picks[i] || JSON.parse(lab.State()).questions[i].chosen; picks[i] = now.includes(o) ? now.filter(x => x !== o) : [...now, o]; b.setAttribute("aria-pressed", picks[i].includes(o)); }
  else if (d.check) act("answer", d.check, (picks[d.check] || JSON.parse(lab.State()).questions[d.check].chosen).join());
  else if (d.o) act("answer", d.q, d.o);
  else if (d.show || d.prove) { shownAt = +(d.show || d.prove); shown = ""; act(d.show ? "show" : "prove", shownAt); $("say").scrollIntoView({ block: "nearest" }); } });

// In the memo of a mock paper: the learner's own lines or gaps, where the page shows only the right ones.
function given(q) {
  if (q.kind === "steps" && q.placed.length && q.got < q.marks) return `<details class="given"><summary>Your answer</summary><ol>${q.placed.map(k => `<li>${T(q.lines[k])}</li>`).join("")}</ol></details>`;
  if (q.kind !== "gaps" || q.gaps.picks.every((p, k) => p === q.gaps.rights[k] || p < 0)) return "";
  return `<details class="given"><summary>Your answer</summary><ul>${q.gaps.picks.map((p, k) => p === q.gaps.rights[k] ? "" : `<li>Gap ${k + 1}: ${p < 0 ? "empty" : `you chose ${T(q.gaps.options[k][p])}`}. Right: ${T(q.gaps.options[k][q.gaps.rights[k]])}</li>`).join("")}</ul></details>`;
}
const q0 = i => JSON.parse(lab.State()).questions[+i];

// ---- the learner's progress in Mathematics: the lab's own code works it out, and this device keeps its text
const MINE = "my-progress", KEY = "skylearniq-maths-progress", OLD = KEY + "-old";
let counted = false, kept = "", whole = true, keeps = true, clearing = false;        // kept: the text that this device has. keeps: it can keep one
const NOT_KEPT = "This device can't keep your results. They stay only until you close or reload this page.";
const today = () => { const d = new Date(), two = n => String(n).padStart(2, "0"); return `${d.getFullYear()}-${two(d.getMonth() + 1)}-${two(d.getDate())}`; };
// Reads what the device keeps, also when another tab changed it.
function readKept() {
  try { const text = localStorage.getItem(KEY) || ""; if (text !== kept) { kept = text; whole = lab.LoadProgress(text); } }
  catch { keeps = false; }
}
function write(text) {
  try { if (!whole && kept) { localStorage.setItem(OLD, kept); whole = true; } localStorage.setItem(KEY, text); kept = text; keeps = true; }
  catch { keeps = false; }
}
function keepItem() {
  readKept(); const text = lab.AddProgress(today()); if (text) write(text);
  $("live").textContent = `${info.topic}: ${starOf(info.topic).say}` + (keeps ? "" : " " + NOT_KEPT);
}
const starOf = topic => JSON.parse(lab.Stars()).find(s => s.topic === topic);
// The star of a topic: empty, half with one good problem, or full. The words beside it say the same.
const star = s => { const d = "M12 2.6l2.9 6 6.6.9-4.8 4.6 1.2 6.5L12 17.4l-5.9 3.2 1.2-6.5L2.5 9.5l6.6-.9z", half = "M12 2.6v14.8l-5.9 3.2 1.2-6.5L2.5 9.5l6.6-.9z";
  return `<svg class="star" viewBox="0 0 24 24" aria-hidden="true">${s.good ? `<path class="full" d="${s.earned ? d : half}"/>` : ""}<path class="edge${s.good ? " lit" : ""}" d="${d}"/></svg>`; };
const starred = (t, stars) => { const s = stars.find(s => s.topic === t); return s ? `<div class="starred"><h2>${T(t)}</h2><p>${star(s)}<span>${s.say}</span></p></div>` : `<h2>${T(t)}</h2>`; };
const starLine = () => { const s = starOf(info.topic); return `<p id="star-line">${star(s)}<span>${T(s.topic)}: ${s.say} <a href="#${MINE}">My progress</a>${keeps ? "" : `<br>${NOT_KEPT}`}</span></p>`; };

function progress(say = "") {
  info = null; field = "Mathematics"; turn("progress"); $("name").textContent = "SKYLearnIQ Mathematics lab"; $("back").textContent = exam ? "All exam problems" : "All activities";
  const stars = JSON.parse(lab.Stars()), { done, weak } = JSON.parse(lab.Weak()), item = (id, kind, title) => `<button type="button" class="card" data-open="${T(id)}"><i>${kind}</i><b>${T(title)}</b></button>`;
  const row = s => `<li>${star(s)}<div><b>${T(s.topic)}</b><span>${s.say}${s.tried && !s.good ? ` Your best score so far is ${s.best}%.` : ""}</span></div></li>`;
  const next = w => { const did = w.open === w.problem, a = [w.activity, did ? "Activity, to do again" : "First: the activity", w.activityTitle], p = [w.problem, did ? "Now: an exam problem" : "Then: an exam problem", w.problemTitle];
    return `<li><h4>${T(w.concept)}</h4><p class="soft">${T(w.topic)}</p><p>In “${T(w.from)}”: ${T(w.mistake)}</p><div class="cards">${(did ? [p, a] : [a, p]).filter(x => x[0]).map(x => item(...x)).join("")}</div></li>`; };
  $("progress").innerHTML = `<h2 id="progress-name" tabindex="-1">My progress</h2>`
    + `<p>${keeps ? `Your results stay on this device.${done ? " You can copy a report for your teacher or parent." : ""}` : NOT_KEPT}</p>`
    + (whole ? "" : `<p class="note">Some of your older results could not be read. This page shows the rest.</p>`)
    + (say ? `<p class="note">${say}</p>` : "")
    + (done ? "" : `<div class="note"><p><b>Nothing is finished yet, and that is fine.</b> Choose any activity and try its questions. When you finish it, this page shows what to practise next.</p><button type="button" class="main" id="first">Choose an activity</button></div>`)
    + (done ? `<h3>Work on these next</h3>` + (weak.length ? `<ol class="next">${weak.map(next).join("")}</ol>` : `<p>Your newest work shows nothing to repair. Try an exam problem of a topic that has no star yet.</p>`) : "")
    + `<h3>Your stars</h3><p>Score 80% or more on two exam problems to earn a topic's star. The same problem with new numbers counts too. A star shows good practice. It is not a promise about your exam.</p>`
    + `<div class="stars">${[1, 2].map(p => `<div><h4 id="stars-${p}">Paper ${p}</h4><ul aria-labelledby="stars-${p}">${stars.filter(s => s.paper === p).map(row).join("")}</ul></div>`).join("")}</div>`
    + (done ? `<h3>For your teacher or parent</h3><p>The report has your stars and what you practise next. Your name is not in it.</p><button type="button" class="main" id="report">Copy the report</button><p id="reported"></p>` : "")
    + (done || !whole ? `<h3>Start again</h3>` + (clearing ? `<div class="note" role="group" aria-labelledby="sure"><p id="sure">Clear all your results and stars on this device? You can't get them back.</p><div class="pair"><button type="button" id="clear-no">No, keep them</button><button type="button" id="clear-yes">Yes, clear everything</button></div></div>` : `<button type="button" id="clear">Clear everything</button>`) : "");
}
const ask = on => { clearing = on; progress(); $(on ? "clear-no" : "clear").focus(); };
async function copyText(text, p, say, name) {
  try { await navigator.clipboard.writeText(text); p.textContent = say; }
  catch { say = `This device didn't let us copy. The text below is selected, so you can copy it yourself.`; p.innerHTML = `${say}<textarea id="report-text" readonly rows="12" aria-label="${name}"></textarea>`; $("report-text").value = text; $("report-text").focus(); $("report-text").select(); }
  $("live").textContent = say;
}
$("progress").onclick = async e => {
  const b = e.target.closest("button"); if (!b) return;
  if (b.dataset.open) location.hash = b.dataset.open;
  else if (b.id === "first") { exam = false; subject = "All"; location.hash = ""; }
  else if (b.id === "clear") ask(true);
  else if (b.id === "clear-no") ask(false);
  else if (b.id === "clear-yes") {
    lab.ClearProgress(); clearing = false; whole = true; kept = "";
    try { localStorage.removeItem(KEY); localStorage.removeItem(OLD); } catch { keeps = false; }
    const say = "Everything is cleared."; progress(say); $("progress").scrollTop = 0; $("progress-name").focus(); $("live").textContent = say;
  }
  else if (b.id === "report") {
    copyText(lab.ProgressReport(today()), $("reported"), "Copied. Paste it into a message.", "The report");
  }
};
$("progress").onkeydown = e => { if (e.key === "Escape" && clearing) ask(false); };
// Another tab finished an item, or cleared everything.
addEventListener("storage", e => { if (e.key !== KEY && e.key !== null) return; readKept(); if (!$("progress").hidden && !clearing) progress(); else if (!$("home").hidden) home(); });

// ---- mock papers in Mathematics. The lab's own code has the rules (MockPaper.cs); this part has the pages, the clock and what the device keeps.
const MOCK = "mock-papers", MOCK10 = "mock10-papers", SHEET = "skylearniq-maths-paper";
// Addresses: mock-papers, mock-paper-1-3 (Paper 1, its third problem), mock-end-1 (hand in?), mock-result-77 and mock-memo-77-3 (the paper with seed 77).
// The Grade 10 papers have the same pages, with mock10- in front, and the device keeps them apart.
const MOCKS = /^mock(10)?-(papers|paper-[12]-\d+|end-[12]|result-\d+|memo-\d+-\d+)$/;
let G = 12;                           // the grade of the papers that show: 12, or 10
const M = page => (G === 10 ? "mock10-" : "mock-") + page, home_ = () => G === 10 ? MOCK10 : MOCK, sheetOf = name => SHEET + (G === 10 ? "-10" : "") + name;
let P = null, sit = null, clockOn = false, working = false, target = -1, calmAt = 0, savedAt = 0, noClock = false, at = 0;      // at: the problem that the learner wrote last. P: the paper that is open. sit: which problem of it the lab shows
const writing = () => !!sit && !sit.done, painted = () => new Promise(ok => requestAnimationFrame(() => setTimeout(ok, 40)));
const NO_ROOM = "This device can't keep your paper. You can still write it now, but don't close or reload this page before you are finished.";

// What the device keeps: "-1" and "-2" for the open papers, "-done" for the last results. Without storage it stays in this page.
const slots = {}, loose = new Set();
const lay = (name, value) => { const at = sheetOf(name); slots[at] = value; try { if (value === null) localStorage.removeItem(at); else localStorage.setItem(at, value); loose.delete(at); return true; } catch { loose.add(at); return false; } };
const lift = name => { const at = sheetOf(name); let t = slots[at]; if (!loose.has(at)) try { t = localStorage.getItem(at); } catch { loose.add(at); } try { return JSON.parse(t || "null"); } catch { return null; } };
const openPaper = n => { const o = lift("-" + n); return o && o.text ? o : null; }, results = () => { const r = lift("-done"); return Array.isArray(r) ? r : []; };
const roomy = () => keeps && !loose.size;
function savePaper() {
  if (!P || P.done || working) return;
  const all = P.parts.flatMap(p => p.qs); savedAt = performance.now();
  lay("-" + P.n, JSON.stringify({ seed: P.seed, left: P.left, answered: all.filter(q => q.on).length, count: all.length, text: lab.PaperText() }));
}
const head = () => { P = JSON.parse(lab.Paper()); P.parts.forEach((p, i) => { p.qs = JSON.parse(lab.PaperQuestions(i)); }); };
const time = s => { const m = Math.floor(s / 60); return m < 1 ? "less than a minute" : m < 60 ? `${m} min` : `${Math.floor(m / 60)} h ${m % 60 ? m % 60 + " min" : ""}`.trim(); };

// ---- the pages of text
function sheet(html, back, to, name = "Mock papers") {
  info = null; field = G === 10 ? MATHS10 : MATHS; turn("paper"); $("name").textContent = name; $("back").textContent = back; backTo = to; $("back").hidden = !back;
  $("paper").innerHTML = html; $("paper").scrollTop = 0; $("paper-name").focus();
}
const wait = (title, say) => { sheet(`<h2 id="paper-name" tabindex="-1">${title}</h2><p>${say}</p>`, "", ""); $("live").textContent = `${title} ${say}`; return painted(); };

function papers(say = "") {
  const open = [1, 2].map(openPaper), done = results(), about = n => [...new Set(all.filter(e => e.subject === "Mathematics" && (G === 10 ? (e.grades || []).includes(10) && e.paper10 === n : e.paper === n)).sort((a, b) => G === 10 ? a.order10 - b.order10 : 0).map(e => G === 10 ? e.topic10 : e.topic))].join("; ");
  const card = n => { const o = open[n - 1]; return `<section class="note" aria-labelledby="mock-${n}"><h3 id="mock-${n}">Paper ${n}</h3><p>${T(about(n))}.</p>`
    + (o ? `<button type="button" class="main" data-on="${n}">Go on with Paper ${n} (${time(o.left)} left)</button><p class="soft">${o.answered} of ${o.count} questions have an answer.</p>` : `<button type="button" class="main" data-start="${n}">Start Paper ${n}</button>`) + `</section>`; };
  sheet(`<h2 id="paper-name" tabindex="-1">${G === 10 ? "Grade 10 mock papers" : "Mock papers"}</h2><p>A mock paper is practice for the exam. It has the marks and the time of a real ${G === 10 ? "Grade 10 " : ""}Mathematics paper.</p>`
    + `<ul><li>A paper has ${G === 10 ? "100 marks and takes 2 hours" : "150 marks and takes 3 hours"}. Keep a pen, paper and your calculator next to you.</li><li>You write each paper once. You can change your answers until you hand it in.</li><li>There are no hints. After you hand in, you see your marks and the memo with all the working.</li><li>You can stop and go on later. The clock runs only while you write.</li><li>${G === 10 ? "Every new paper has new numbers, and leaves out other questions." : "Every new paper has other problems and new numbers."}</li></ul>`
    + (say ? `<p class="note" id="paper-say">${say}</p>` : "") + (roomy() ? "" : `<p class="note">${NO_ROOM}</p>`)
    + `<div class="two">${card(1)}${card(2)}</div><p class="soft">${T(lab.PaperNotice())}</p>`
    + (done.length ? `<h3>Your last results</h3><ul class="done">${done.map(r => `<li><div><b>Paper ${+r.n}: ${+r.got} of ${+r.total} marks</b><span>${date(r.day)}</span></div><button type="button" data-result="${+r.seed}" aria-label="Marks and memo of Paper ${+r.n}, ${date(r.day)}">Marks and memo</button></li>`).join("")}</ul>` : ""),
    exam ? "All exam problems" : "All activities", "", labName());
}
const date = d => { const t = new Date(d + "T12:00:00"); return isNaN(t) ? "" : t.toLocaleDateString("en-ZA", { day: "numeric", month: "long", year: "numeric" }); };

async function start(n) {
  if (working) return; working = true;
  await wait(`Making Paper ${n}…`, "This can take a few seconds. The clock starts when your paper is on the screen.");
  try { lab.PaperMake(n, 1 + Math.floor(Math.random() * 1e9), G); head(); } catch (e) { console.error(e); P = null; working = false; papers("Your paper could not be made. Please try again."); return; }
  working = false; savePaper(); location.hash = M(`paper-${n}-1`);
}
// Makes sure that the open Paper n is the one here, also after a reload or when another tab went on with it.
async function bring(n) {
  const o = openPaper(n); if (!o) return false;
  if (P && !P.done && P.n === n && P.seed === o.seed && slots[sheetOf("-" + n)] === JSON.stringify(o)) return true;
  working = true; await wait(`Opening Paper ${n}…`, "Your answers are kept."); const good = lab.PaperRead(o.text); working = false;
  if (good) { head(); if (P.done) { finish(); return null; } slots[sheetOf("-" + n)] = JSON.stringify(o); return true; }
  lay("-lost", JSON.stringify(o)); lay("-" + n, null); P = null; return false;
}

// ---- writing: one problem with its scene, and a bar with the clock and the list of questions
async function part(i, done) {
  i = Math.min(Math.max(i, 0), P.parts.length - 1); const me = sit = { i, done }; at = i; const p = P.parts[i]; busy = true; info = JSON.parse(lab.PaperOpen(i)); exam = true; field = G === 10 ? MATHS10 : MATHS; counted = true; shownAt = -1;
  $("lab").className = "exam mathematics"; $("scene").setAttribute("aria-label", "Scene"); turn("lab");
  $("name").textContent = done ? `Memo of Paper ${P.n}` : `Practice paper ${P.n}`; $("back").textContent = done ? "My marks" : "Stop for now"; backTo = done ? M(`result-${P.seed}`) : home_();
  $("title").innerHTML = `Question ${p.n} <span class="marks">(${done ? `${p.got} of ${p.marks}` : p.marks} marks)</span>`; $("topic").innerHTML = T(p.title); $("prepare").innerHTML = "";
  for (const o of [picks, orders, fills, gapAt]) for (const k in o) delete o[k];
  $("questions").innerHTML = $("controls").innerHTML = ""; shown = ""; $("map").hidden = true; bar(); show("questions"); panel();
  if (target < 0) $("title").focus(); else land();
  try { await view.open(info); if (sit !== me) return; view.fit(); } catch (e) { console.error(e); $("live").textContent = "The scene could not load. You can still answer the questions."; }
  busy = false; last = 0; clockOn = !done; panel();
}
const land = () => { const q = $("ask-" + target); target = -1; if (q) { q.scrollIntoView({ block: "start" }); q.focus({ preventScroll: true }); } };
const address = i => sit && sit.done ? M(`memo-${P.seed}-${i + 1}`) : M(`paper-${P.n}-${i + 1}`);
function go(i, q = -1) {
  if (i < 0 || i >= P.parts.length) return;
  target = q; if (sit && sit.i === i) { map(false); if (tab !== "questions") show("questions"); if (q < 0) $("title").focus(); else land(); } else location.hash = address(i);
}
const state = q => q.ok ? q.on ? ["full", "answered"] : ["", "no answer yet"] : ["odd", "we can't read this answer"];
function bar() {
  const all = P.parts.flatMap(p => p.qs), done = sit.done, i = sit.i; $("bar-writing").hidden = done; $("clock").hidden = $("clock-left").hidden = noClock; $("clock-hide").textContent = noClock ? "Show clock" : "Hide";
  $("clock-hide").setAttribute("aria-label", noClock ? "Show the clock" : "Hide the clock"); put($("clock"), lab.PaperClock());
  $("count").innerHTML = `<b>${all.filter(q => q.on).length}</b> of ${all.length} answered`; $("index").innerHTML = `Question ${i + 1} of ${P.parts.length}`; $("prev").disabled = !i; $("next").disabled = i === P.parts.length - 1;
  if ($("map").hidden) return;
  const key = JSON.stringify([i, done, P.parts.map(p => p.qs)]); if ($("map").shown === key && $("map").innerHTML) return; $("map").shown = key; const focus = document.activeElement && document.activeElement.id;
  $("map").innerHTML = P.parts.map((p, k) => `<div role="group" aria-labelledby="map-${k}"><b id="map-${k}">Question ${p.n} <span>${done ? `${p.got} of ${p.marks}` : `${p.marks} marks`}</span></b><div>${p.qs.map((q, j) => `<button type="button" id="to-${k}-${j}" class="${done ? "" : state(q)[0]}" data-part="${k}" data-ask="${j}" aria-label="Question ${q.at}${done ? "" : ", " + state(q)[1]}">${q.at}${done ? "" : q.ok ? q.on ? " ✓" : "" : " !"}</button>`).join("")}</div></div>`).join("")
    + (done ? "" : `<p class="soft">✓ has an answer. ! has an answer that we can't read.</p>`);
  if (focus && $(focus)) $(focus).focus({ preventScroll: true });
}
function map(on) { $("map").hidden = !on; $("index").setAttribute("aria-expanded", on); if (on) { bar(); const b = $(`to-${sit.i}-0`); b.focus(); } }

// ---- keeping an answer
let soonAt = 0;
const soon = (ms, i = -1) => { clearTimeout(soonAt); soonAt = setTimeout(() => mark(i), ms); };
/// Looks at the answers of this problem again, shows which are kept, and saves the paper. Say is the question to speak about.
function mark(say = -1) {
  if (!writing()) return; const p = P.parts[sit.i], before = JSON.stringify(p.qs); p.qs = JSON.parse(lab.PaperQuestions(sit.i)); keptLines(); bar();
  if (before !== JSON.stringify(p.qs) || say >= 0) savePaper();
  const q = p.qs[say]; if (q) $("live").textContent = q.on ? q.ok ? `Answer ${q.at} is kept.` : `We can't read answer ${q.at} yet.` : `Question ${q.at} has no answer.`;
}
function keptLines() {
  P.parts[sit.i].qs.forEach((q, i) => { const line = $("kept-" + i); if (!line) return; line.className = "kept " + (q.on ? q.ok ? "yes" : "odd" : "");
    line.firstChild.textContent = q.on ? q.ok ? "✓ Kept" : "We can't read this yet. Look at the brackets and the signs." : "No answer yet"; line.lastChild.hidden = !q.on; });
}
const keepAnswer = (i, value) => { act("answer", i, value); mark(+i); };
function cleared(i) { act("clear", i); const box = $("q-" + i); if (box) { box.value = ""; if (box.dataset.see) see(box); } delete gapAt[i]; shown = ""; panel(); mark(i); const q = $("ask-" + i); if (q) q.focus({ preventScroll: true }); }
const writes = box => { const i = +box.id.slice(2); lab.Act("answer", String(i), box.value); soon(500); };

// ---- the clock
let beat = 0;
const calm = say => { calmAt = say ? performance.now() : 0; $("calm").textContent = say; $("calm").hidden = !say; };
function passed(seconds) {
  if (P.left - seconds <= 0) { finish(P.left + 1); return; }
  const before = P.left; P.left = lab.PaperTick(seconds); put($("clock"), lab.PaperClock());
  const cross = m => before > m * 60 && P.left <= m * 60;
  if (cross(5)) calm("5 minutes left. Finish the answer you are busy with. What you have written is kept."); else if (cross(30)) calm("30 minutes left. Go on calmly. Your paper is handed in by itself when the time is over.");
  if (calmAt && performance.now() - calmAt > 60000) calm("");
  if (performance.now() - savedAt > 20000) savePaper();
}
setInterval(() => { const now = performance.now(), s = Math.min(5, (now - beat) / 1000); beat = now; if (clockOn && !busy && !working && !document.hidden && P && !P.done) passed(s); }, 500);
document.addEventListener("visibilitychange", () => { beat = performance.now(); if (document.hidden && clockOn) savePaper(); });
addEventListener("pagehide", () => { if (clockOn) savePaper(); });
addEventListener("beforeunload", e => { if (clockOn && !roomy()) e.preventDefault(); });
// The same paper is open in another tab too: only one of them goes on.
addEventListener("storage", e => { if (P && !P.done && !working && e.key === sheetOf("-" + P.n)) { P = null; if (!clockOn) return; clockOn = false; moved = "You went on with this paper in another tab. Write it in one tab only."; if (location.hash === "#" + home_()) route(); else location.hash = home_(); } });
let moved = "";

// ---- handing in
function ending() {
  const all = P.parts.flatMap((p, k) => p.qs.map((q, j) => ({ ...q, k, j }))), empty = all.filter(q => !q.on), odd = all.filter(q => q.on && !q.ok), tap = qs => `<div class="chips">${qs.map(q => `<button type="button" data-part="${q.k}" data-ask="${q.j}" aria-label="Go to question ${q.at}">${q.at}</button>`).join("")}</div>`;
  sheet(`<h2 id="paper-name" tabindex="-1">Hand in Paper ${P.n}?</h2><p>You can't change your answers after that. You still have ${time(P.left)}.</p>`
    + (empty.length ? `<h3>${empty.length === 1 ? "One question has" : empty.length + " questions have"} no answer</h3><p>Tap a number to go to the question.</p>${tap(empty)}` : `<p>Every question has an answer.</p>`)
    + (odd.length ? `<h3>We can't read ${odd.length === 1 ? "one answer" : odd.length + " answers"}</h3><p>Look at the brackets and the signs. An answer that we can't read gets no marks.</p>${tap(odd)}` : "")
    + `<div class="pair big"><button type="button" id="end-no">No, go on writing</button><button type="button" class="main" id="end-yes">Yes, hand in</button></div>`, "Stop for now", home_(), `Practice paper ${P.n}`);
  clockOn = true;
}
// Marks the paper, puts it into the progress once, and shows the result. Seconds is the time that was still left, when the clock ends the paper.
async function finish(seconds = 0) {
  if (working) return; working = true; clearTimeout(soonAt); calm("");
  await wait(seconds ? "The time is over." : "Marking your paper…", seconds ? "Your paper is handed in. We are marking it now." : "This can take a few seconds.");
  if (seconds) lab.PaperTick(seconds); lab.PaperHandIn(); readKept(); write(lab.PaperAdd(today())); head();
  const mine = { seed: P.seed, n: P.n, day: today(), got: P.got, total: P.total, text: lab.PaperText() };
  lay("-done", JSON.stringify([mine, ...results().filter(r => r.seed !== P.seed)].slice(0, 6))); lay("-" + P.n, null); working = false; location.replace("#" + M(`result-${P.seed}`));
}
async function bringDone(seed) {
  if (P && P.done && P.seed === seed) return true;
  const r = results().find(r => r.seed === seed); if (!r) return false;
  working = true; await wait(`Opening Paper ${+r.n}…`, "This can take a few seconds."); const good = lab.PaperRead(r.text); working = false; if (good) head(); return good;
}
const LEVELS = ["facts, formulas and proofs that you learn", "steps that you have practised often", "longer problems with more than one idea", "new problems where you find the way yourself"];
function result() {
  const table = (name, rows, more = []) => `<table class="marks-of"><caption>${name}</caption><tbody>${rows.map(([n, got, of], i) => `<tr><th scope="row">${T(n)}${more[i] ? `<span>${more[i]}</span>` : ""}</th><td>${got} of ${of}</td></tr>`).join("")}</tbody></table>`, last = P.result.split("\n").slice(-2);
  sheet(`<h2 id="paper-name" tabindex="-1">Paper ${P.n}: your marks</h2>` + (P.up ? `<p class="note">The time was over, so your paper was handed in.</p>` : "")
    + `<p id="total">${P.got} of ${P.total} marks (${P.percent}%)</p>${last.map(l => `<p>${T(l)}</p>`).join("")}`
    + (roomy() ? "" : `<p class="note">This device can't keep your result. Copy it before you close or reload this page.</p>`)
    + `<div class="pair big"><button type="button" class="main" id="paper-copy">Copy my result</button>${G === 10 ? "" : `<button type="button" data-go="${MINE}">My progress</button>`}</div><p id="paper-copied"></p>`
    + `<h3>Each question, with the memo</h3><ul class="done">${P.parts.map((p, i) => `<li><div><b>Question ${p.n}: ${p.got} of ${p.marks} marks</b><span>${T(p.title)}</span></div><button type="button" data-memo="${i}" aria-label="Open the memo of question ${p.n}">Open the memo</button></li>`).join("")}</ul>`
    + `<div class="two">${table("Marks for each topic", P.topics)}${table("Marks for each level", P.levels, LEVELS)}</div><p class="soft">${T(lab.PaperNotice())}</p>`, "Mock papers", home_(), labName());
}
$("paper").onclick = async e => {
  const b = e.target.closest("button"); if (!b || working) return; const d = b.dataset;
  if (d.start) start(+d.start); else if (d.on) location.hash = M(`paper-${d.on}-1`); else if (d.result) location.hash = M("result-" + d.result); else if (d.go) location.hash = d.go;
  else if (d.memo) location.hash = M(`memo-${P.seed}-${+d.memo + 1}`); else if (d.part) { target = +d.ask; location.hash = M(`paper-${P.n}-${+d.part + 1}`); }
  else if (b.id === "end-no") location.hash = M(`paper-${P.n}-${at + 1}`); else if (b.id === "end-yes") finish();
  else if (b.id === "paper-copy") copyText(P.result, $("paper-copied"), "Copied. Paste it into a message.", "Your result");
};
$("sitting").onclick = e => {
  const b = e.target.closest("button"); if (!b) return; const d = b.dataset;
  if (b.id === "prev") go(sit.i - 1); else if (b.id === "next") go(sit.i + 1); else if (b.id === "index") map($("map").hidden); else if (d.part) go(+d.part, +d.ask); else if (b.id === "hand-in") location.hash = M("end-" + P.n);
  else if (b.id === "clock-hide") { noClock = !noClock; bar(); }
};
$("sitting").onkeydown = e => { if (e.key === "Escape" && !$("map").hidden) { map(false); $("index").focus(); } };

/// The address says which page shows. Mine is false when the learner went to another page while this one was made.
async function mock(id) {
  const [grade, kind, a, b] = id.split("-"), n = +a, same = () => location.hash.slice(1) === id; if (working) return;
  const g = grade === "mock10" ? 10 : 12; if (g !== G) { if (clockOn) savePaper(); P = null; sit = null; G = g; }
  if (kind === "papers") { const say = moved; moved = ""; papers(say); return; }
  const done = kind === "result" || kind === "memo", good = await (done ? bringDone(n) : bring(n)); if (good === null) return;
  if (!same()) { route(); return; }
  if (!good) { moved = done ? "This paper can't be opened any more. The lab has changed since you wrote it." : openedNo; location.replace("#" + home_()); return; }
  if (kind === "result") result(); else if (kind === "end") ending(); else part(+b - 1, done);
}
const openedNo = "That paper is not open any more. You can start a new one.";

// ---- time
function frame(now) {
  requestAnimationFrame(frame);
  if (!info || busy) { last = now; return; }
  const dt = Math.min(0.1, last ? (now - last) / 1000 : 0.016); last = now;
  view.draw(JSON.parse(lab.Frame(dt)), dt);
  if ((slow += dt) > 0.15) { slow = 0; if (!document.activeElement || document.activeElement.type !== "text") panel(); else top(JSON.parse(lab.State())); }
}
const route = () => {
  if (clockOn) savePaper();
  const id = location.hash.slice(1), came = !$("progress").hidden ? "to-progress" : !$("paper").hidden || sit ? "to-papers" : ""; $("live").textContent = "";
  if (all.some(e => e.id === id)) open(id);
  else if (MOCKS.test(id) && (id.startsWith("mock10-") ? (!ONLY || ONLY === MATHS10) && all.some(e => e.kind === "Exam" && fieldsOf(e).includes(MATHS10)) : (!ONLY || ONLY === MATHS) && all.some(e => fieldsOf(e).includes(MATHS)))) mock(id);
  else if (id === MINE && (!ONLY || ONLY === MATHS) && all.some(e => fieldsOf(e).includes(MATHS))) { clearing = false; readKept(); progress(); $("progress").scrollTop = 0; $("progress-name").focus(); }
  else { home(); if (came && $(came)) $(came).focus(); }
};

// ---- start
try {
  const { dotnet } = await import("./framework/dotnet.js");
  const { getAssemblyExports, getConfig } = await dotnet.create();
  lab = (await getAssemblyExports(getConfig().mainAssemblyName)).Host;
  all = JSON.parse(lab.List()).filter(e => !ONLY || fieldsOf(e).includes(ONLY)); view = createLabView($("scene")); readKept(); try { localStorage.setItem(KEY + "-try", "1"); localStorage.removeItem(KEY + "-try"); } catch { keeps = false; } view.onTap = id => { if (tab !== "do" && field !== "Mathematics") show("do"); act("tap", id, "0"); };
  view.pick = (...a) => info ? lab.Pick(...a) : ""; view.drag = (id, ...a) => { lab.Drag(id, ...a); panel(); if (writing()) soon(400); }; view.written = t => JSON.parse(lab.Written(t)); view.sized = (w, h) => { if (info) lab.View(w, h); };
  await Promise.all(["500 16px Barlow", "700 16px Barlow", "700 16px \"Barlow Condensed\""].map(f => document.fonts.load(f))).catch(() => {});       // labels in the 3D view are painted once
  $("wait").hidden = true; addEventListener("hashchange", route); route(); requestAnimationFrame(frame);
  // For tests of the mock papers, only in the test build: moves the clock on.
  const pass = lab.Solve ? seconds => passed(seconds) : undefined;
  // For tests: open(id, seed) gives the same unknown values every time.
  window.labTest = { open, show, act, list: () => all, solve: i => { lab.Solve && lab.Solve(i); panel(); }, unlock: () => { lab.Unlock && lab.Unlock(); panel(); }, orbit: o => Object.assign(view.orbit, o), state: () => JSON.parse(lab.State()), run: seconds => { view.draw(JSON.parse(lab.Frame(seconds)), 1); panel(); }, busy: () => busy || working, pass };
} catch (e) { console.error(e); $("wait").textContent = "The lab could not start in this browser. Try the latest Chrome, Edge, Firefox or Safari."; }
