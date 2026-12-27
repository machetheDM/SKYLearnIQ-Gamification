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
const fieldOf = e => e.subject === "Mathematics" ? "Mathematics" : SCIENCE;
const turn = to => { for (const id of ["home", "progress", "lab"]) $(id).hidden = id !== to; $("back").hidden = to === "home"; };      // the page that shows
function home() {
  info = null; turn("home"); const m = field === "Mathematics", stars = m ? JSON.parse(lab.Stars()) : [];
  $("name").textContent = m ? "SKYLearnIQ Mathematics lab" : "SKYLearnIQ virtual lab";
  const names = m ? { All: "All", P1: "Paper 1", P2: "Paper 2" } : exam ? { All: "All", Physics: "Paper 1: physics", Chemistry: "Paper 2: chemistry" } : { All: "All", Physics: "Physics", Chemistry: "Chemistry" };
  if (!names[subject]) subject = "All";
  const fields = ONLY ? [] : [...new Set(all.map(fieldOf))]; $("fields").className = fields.length > 1 ? "fields-on" : "";
  $("fields").innerHTML = fields.length < 2 ? "" : fields.map(f => `<button type="button" data-f="${f}" aria-pressed="${f === field}">${f}</button>`).join("");
  $("sorts").innerHTML = [m ? "Activities" : "Experiments", "Exam problems"].map((n, i) => `<button type="button" id="sort-${i}" data-e="${i}" aria-pressed="${!!i === exam}">${n}</button>`).join("");
  $("papers").innerHTML = Object.entries(names).map(([s, n]) => `<button type="button" id="pick-${s}" data-s="${s}" aria-pressed="${s === subject}">${n}</button>`).join("");
  const here = all.filter(e => fieldOf(e) === field && (e.kind === "Exam") === exam && (subject === "All" || (m ? "P" + e.paper : e.subject) === subject)), topics = [...new Set(here.map(e => e.topic))];
  $("topics").innerHTML = topics.map(t => `<section class="topic">${m ? starred(t, stars) : `<h2>${T(t)}</h2>`}<div class="cards">${here.filter(e => e.topic === t).map(e => `<button type="button" class="card" data-open="${T(e.id)}"><i>${e.name}</i><b>${T(e.title)}</b><span>${T(e.aim)}</span></button>`).join("")}</div></section>`).join("");
  // Other pages of Mathematics have their buttons here, such as mock papers.
  $("extras").hidden = !m; $("extras").innerHTML = m ? `<button type="button" id="to-progress" data-go="${MINE}">My progress</button><span>${stars.filter(s => s.earned).length} of ${stars.length} stars earned</span>` : "";
}
$("extras").onclick = e => { const b = e.target.closest("[data-go]"); if (b) location.hash = b.dataset.go; };
$("subjects").onclick = e => { const d = e.target.dataset; if (d.f) { field = d.f; subject = "All"; } else if (d.s) subject = d.s; else if (d.e) exam = d.e === "1"; else return; home(); };
$("topics").onclick = e => { const c = e.target.closest("[data-open]"); if (c) location.hash = c.dataset.open; };
$("back").onclick = () => { location.hash = ""; };

// ---- one experiment
async function open(id, seed = 1 + Math.floor(Math.random() * 1e6)) {
  busy = true; info = JSON.parse(lab.Open(id, seed)); exam = info.kind === "Exam"; field = fieldOf(info); shownAt = -1; $("lab").classList.toggle("exam", exam); const m = field === "Mathematics"; $("lab").classList.toggle("mathematics", m);
  $("back").textContent = exam ? "All exam problems" : m ? "All activities" : "All experiments"; $("name").textContent = m ? "SKYLearnIQ Mathematics lab" : "SKYLearnIQ virtual lab"; $("scene").setAttribute("aria-label", m ? "Scene" : "Laboratory bench");
  counted = false; const came = !$("progress").hidden; turn("lab");
  $("title").innerHTML = T(info.title); $("topic").textContent = `${info.topic}, ${info.name.toLowerCase()}`;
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
  const names = { prepare: exam ? "Problem" : field === "Mathematics" ? "Start" : "Prepare", do: exam ? "Scene" : field === "Mathematics" ? "Explore" : info.kind === "Demonstration" ? "Watch" : "Experiment", questions: "Questions" };
  $("tabs").innerHTML = Object.entries(names).map(([k, n]) => `<button type="button" role="tab" id="tab-${k}" data-t="${k}" aria-selected="${k === t}">${n}</button>`).join("");
  for (const k in names) $(k).hidden = k !== t;
  $("panel").scrollTop = 0;
}
$("tabs").onclick = e => { if (e.target.dataset.t) show(e.target.dataset.t); };
const act = (kind, id, value = "") => { lab.Act(kind, String(id), String(value)); panel(); };

// What changes all the time: the readings, the formula and the message.
function top(s) {
  const r = JSON.stringify(s.readings); if ($("readings").shown !== r) { $("readings").shown = r; $("readings").innerHTML = s.readings.map(([n, v]) => `<div><dt>${T(n)}</dt><dd>${T(v)}</dd></div>`).join(""); }
  put($("message"), s.message); put($("formula"), s.formula); $("formula").hidden = !s.formula;
  const o = view.orbit; $("straight").hidden = field !== "Mathematics" || Math.abs(o.yaw) + Math.abs(o.pitch) < 2 && Math.abs(o.zoom - 1) < 0.05;
}
$("straight").onclick = () => { Object.assign(view.orbit, { yaw: 0, pitch: 0, zoom: 1 }); panel(); };

function panel() {
  if (!info) return;
  const s = JSON.parse(lab.State()); if (s.finished && !counted) { counted = true; if (field === "Mathematics") keepItem(); }
  top(s); if ($("say")) put($("say"), s.message);
  controls(s.controls);
  const key = JSON.stringify([s.rows, s.graph, s.questions, s.open, s.full]); if (key === shown) { usesControls(s); return; } shown = key;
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
  return `<div class="reply"><form class="type" data-q="${i}"><input id="q-${i}" type="text" autocomplete="off" autocapitalize="off" autocorrect="off" spellcheck="false" enterkeyhint="done" data-see="1" aria-label="Your answer" placeholder="${plain(q.hint)}" value="${plain(q.typed)}"${q.closed ? " disabled" : ""}><span>${T(q.unit)}</span>${q.closed ? "" : `<button class="main">Check</button>`}</form>`
    + `<p class="typed" id="see-${i}">${q.closed ? (q.got === q.marks ? "" : `<small>Right answer:</small> ${maths(q.model)}`) : shown(q.typed)}</p>`
    + (q.closed ? "" : `<div class="keys-row">${q.keys.map(k => `<button type="button" tabindex="-1" data-key="${plain(k)}" data-in="q-${i}" aria-label="Type ${plain(k)}">${plain(k)}</button>`).join("")}</div>`) + `</div>`;
}
function steps(i, q) {
  if (q.closed) return `<p class="steps-name">The solution</p><ol class="steps mine">${q.order.map(k => `<li><button type="button" disabled><span>${T(q.lines[k])}</span></button></li>`).join("")}</ol>`;
  const mine = orders[i] || q.placed, left = q.lines.map((_, k) => k).filter(k => !mine.includes(k));
  return `<p class="steps-name">Your solution${mine.length ? ". Tap a line to take it out." : ": tap the lines below in the right order."}</p><ol class="steps mine">${mine.map(k => `<li><button type="button" id="st-${i}-${k}" data-out="${k}" data-q="${i}"><span>${T(q.lines[k])}</span></button></li>`).join("")}</ol>`
    + (left.length ? `<p class="steps-name">Lines to use</p><ul class="steps">${left.map(k => `<li><button type="button" id="st-${i}-${k}" data-in="${k}" data-q="${i}"><span>${T(q.lines[k])}</span></button></li>`).join("")}</ul>` : "")
    + `<button type="button" class="main wide" data-place="${i}">Check</button>`;
}
function gaps(i, q) {
  const g = q.gaps, mine = fills[i] || g.picks, open = k => !q.closed && g.marks[k] !== 1, at = gapAt[i] !== undefined && open(gapAt[i]) ? gapAt[i] : g.options.findIndex((_, k) => open(k) && mine[k] < 0);
  const chip = k => { const v = q.closed ? g.rights[k] : mine[k], mark = g.marks[k]; return `<button type="button" class="gap${k === at ? " on" : ""}${v >= 0 ? " full" : ""}${mark === 1 ? " yes" : mark === -1 && (q.closed || !fills[i] || fills[i][k] === g.picks[k]) ? " no" : ""}" id="gp-${i}-${k}" data-gap="${k}" data-q="${i}"${open(k) ? "" : " disabled"} aria-label="Gap ${k + 1}${v >= 0 ? ": " + plain(words(g.options[k][v])) : ", empty"}">${v >= 0 ? T(g.options[k][v]) : "?"}</button>`; };
  const cell = c => c.split(/(\[\d+\])/).map(p => /^\[\d+\]$/.test(p) ? chip(+p.slice(1, -1)) : T(p)).join("");
  return `<table class="gaps">${g.heads.some(h => h) ? `<thead><tr>${g.heads.map(h => `<th>${T(h)}</th>`).join("")}</tr></thead>` : ""}<tbody>${g.rows.map(r => `<tr>${r.map(c => `<td>${cell(c)}</td>`).join("")}</tr>`).join("")}</tbody></table>`
    + (at >= 0 ? `<p class="steps-name">Choose for the open gap</p><div class="options">${g.options[at].map((o, k) => `<button type="button" id="go-${i}-${at}-${k}" data-fill="${k}" data-for="${at}" data-q="${i}" aria-pressed="${mine[at] === k}">${T(o)}</button>`).join("")}</div>` : "")
    + (q.closed ? "" : `<button type="button" class="main wide" data-fills="${i}">Check</button>`);
}
const draw = (i, q) => q.closed ? "" : `<div class="options"><button type="button" class="main" data-drawn="${i}">Check my drawing</button></div>`;

function answers(q, i) {
  if (q.kind) return { reply: typed, steps, gaps, draw }[q.kind](i, q);
  if (q.number) return `<form class="type" data-q="${i}"><input id="q-${i}" inputmode="text" autocomplete="off" aria-label="Your answer" value="${T(q.typed)}"${q.closed ? " disabled" : ""}><span>${T(q.unit)}</span>${q.closed ? "" : `<button class="main">Check</button>`}</form>`;
  const on = k => q.many ? (q.closed ? q.chosen : picks[i] || q.chosen).includes(k) : k === q.picked, right = k => q.closed && (q.many ? q.rights.includes(k) : k === q.right);
  return `<div class="options${q.solution ? " solution" : ""}">${q.options.map((o, k) => `<button type="button" id="q-${i}-${k}" data-q="${i}" data-o="${k}"${q.many ? ` data-many="1"` : ""} aria-pressed="${on(k)}"${q.closed ? " disabled" : ""}>${T(o)}${right(k) ? " ✓" : ""}</button>`).join("")}</div>`
    + (q.many && !q.closed ? `<button type="button" class="main wide" id="qc-${i}" data-check="${i}">Check</button>` : "");
}
function questions(s) {
  if (!s.open) { $("questions").innerHTML = `<p>Record ${s.needed} ${s.needed === 1 ? "row" : "rows"} of results first. You have ${s.rows.length}.</p>`; return; }
  const texts = {}; $("questions").querySelectorAll("input").forEach(i => { texts[i.id] = i.value; }); const focus = document.activeElement && document.activeElement.id, m = field === "Mathematics";
  const reread = $("reread") && $("reread").open;
  $("questions").innerHTML = (exam ? `<details id="reread"${reread ? " open" : ""}><summary>Read the problem again</summary><div class="problem">${info.problem.map(p => `<p>${T(p)}</p>`).join("")}</div></details>` : "")
    + s.questions.map((q, i) => `<div class="question"><p>${T(q.at) || i + 1 + "."} ${T(q.ask)} <span class="marks">(${q.marks})</span></p>`
    + (q.show ? `<button type="button" class="show" id="qs-${i}" data-show="${i}">Show me in the scene</button>` : "")
    + (q.uses.length && !q.closed ? `<div class="uses" id="uses-${i}"></div>` : "")
    + answers(q, i)
    + (q.feedback ? `<div class="feedback ${q.closed ? (q.got ? "good" : "bad") : ""}" role="status">${T(q.feedback)}${q.closed ? `<br><b>${q.got} of ${q.marks} ${q.marks === 1 ? "mark" : "marks"}</b>` : ""}${q.working.length ? `<ul>${list(q.working)}</ul>` : ""}</div>` : "")
      + (q.prove ? `<button type="button" class="show" id="qp-${i}" data-prove="${i}">See why in the scene</button>` : "")
      + (shownAt === i ? `<p id="say" role="status">${T(s.message)}</p>` : "") + `</div>`).join("")
    + (s.finished ? `<p id="total">${s.got} of ${s.total} marks (${s.percent}%)</p><button type="button" class="main wide" id="copy">Copy my results</button><button type="button" class="wide" id="again">Do it again with new values</button><p id="copied" role="status"></p>${m ? starLine() : ""}` : "");
  for (const id in texts) if ($(id) && !$(id).disabled) { $(id).value = texts[id]; if ($(id).dataset.see) see($(id)); }
  if (focus && $(focus)) $(focus).focus({ preventScroll: true });
  if (s.finished) {
    $("copy").onclick = async () => { try { await navigator.clipboard.writeText(s.report); $("copied").textContent = "Copied. Paste it into a message to your teacher."; } catch { $("copied").textContent = s.report; } };
    $("again").onclick = () => open(info.id);
  }
}
const see = box => { const p = $("see-" + box.id.slice(2)); if (p) p.innerHTML = box.value.trim() ? `<small>You wrote:</small> ${maths(box.value.replace(/`/g, ""))}` : ""; };
$("questions").addEventListener("input", e => { if (e.target.dataset.see) see(e.target); else slid(e); });
$("questions").addEventListener("pointerdown", e => { if (e.target.closest("[data-key]")) e.preventDefault(); });      // the box keeps the cursor
function key(b) {
  const box = $(b.dataset.in), k = b.dataset.key, t = k === "or" ? " or " : k === "√" ? "√(" : k; if (document.activeElement !== box) box.focus();
  const a = box.selectionStart, z = box.selectionEnd; box.value = box.value.slice(0, a) + t + box.value.slice(z); box.setSelectionRange(a + t.length, a + t.length); see(box);
}
$("questions").addEventListener("submit", e => { e.preventDefault(); const i = e.target.dataset.q; act("answer", i, $("q-" + i).value); });
$("questions").addEventListener("click", e => { const b = e.target.closest("button"); if (!b) return; const d = b.dataset, again = () => { shown = ""; panel(); }, q = () => JSON.parse(lab.State()).questions[+d.q];
  if (b.closest(".uses")) pressed(b);
  else if (d.key) key(b);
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
    const text = lab.ProgressReport(today()), p = $("reported"); let say = "Copied. Paste it into a message.";
    try { await navigator.clipboard.writeText(text); p.textContent = say; }
    catch { say = "This device didn't let us copy. The report below is selected, so you can copy it yourself."; p.innerHTML = `${say}<textarea id="report-text" readonly rows="12" aria-label="The report"></textarea>`; $("report-text").value = text; $("report-text").focus(); $("report-text").select(); }
    $("live").textContent = say;
  }
};
$("progress").onkeydown = e => { if (e.key === "Escape" && clearing) ask(false); };
// Another tab finished an item, or cleared everything.
addEventListener("storage", e => { if (e.key !== KEY && e.key !== null) return; readKept(); if (!$("progress").hidden && !clearing) progress(); else if (!$("home").hidden) home(); });

// ---- time
function frame(now) {
  requestAnimationFrame(frame);
  if (!info || busy) { last = now; return; }
  const dt = Math.min(0.1, last ? (now - last) / 1000 : 0.016); last = now;
  view.draw(JSON.parse(lab.Frame(dt)), dt);
  if ((slow += dt) > 0.15) { slow = 0; if (!document.activeElement || document.activeElement.type !== "text") panel(); else top(JSON.parse(lab.State())); }
}
const route = () => {
  const id = location.hash.slice(1), came = !$("progress").hidden; $("live").textContent = "";
  if (all.some(e => e.id === id)) open(id);
  else if (id === MINE && all.some(e => e.subject === "Mathematics")) { clearing = false; readKept(); progress(); $("progress").scrollTop = 0; $("progress-name").focus(); }
  else { home(); if (came && $("to-progress")) $("to-progress").focus(); }
};

// ---- start
try {
  const { dotnet } = await import("./framework/dotnet.js");
  const { getAssemblyExports, getConfig } = await dotnet.create();
  lab = (await getAssemblyExports(getConfig().mainAssemblyName)).Host;
  all = JSON.parse(lab.List()).filter(e => !ONLY || fieldOf(e) === ONLY); view = createLabView($("scene")); readKept(); try { localStorage.setItem(KEY + "-try", "1"); localStorage.removeItem(KEY + "-try"); } catch { keeps = false; } view.onTap = id => { if (tab !== "do" && field !== "Mathematics") show("do"); act("tap", id, "0"); };
  view.pick = (...a) => info ? lab.Pick(...a) : ""; view.drag = (id, ...a) => { lab.Drag(id, ...a); panel(); }; view.written = t => JSON.parse(lab.Written(t)); view.sized = (w, h) => { if (info) lab.View(w, h); };
  await Promise.all(["500 16px Barlow", "700 16px Barlow", "700 16px \"Barlow Condensed\""].map(f => document.fonts.load(f))).catch(() => {});       // labels in the 3D view are painted once
  $("wait").hidden = true; addEventListener("hashchange", route); route(); requestAnimationFrame(frame);
  // For tests: open(id, seed) gives the same unknown values every time.
  window.labTest = { open, show, act, list: () => all, solve: i => { lab.Solve && lab.Solve(i); panel(); }, unlock: () => { lab.Unlock && lab.Unlock(); panel(); }, orbit: o => Object.assign(view.orbit, o), state: () => JSON.parse(lab.State()), run: seconds => { view.draw(JSON.parse(lab.Frame(seconds)), 1); panel(); }, busy: () => busy };
} catch (e) { console.error(e); $("wait").textContent = "The lab could not start in this browser. Try the latest Chrome, Edge, Firefox or Safari."; }
