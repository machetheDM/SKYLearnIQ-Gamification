// Takes pictures of an experiment, for checking your work. Build first with web/build.sh.
//   node web/shoot.js <experiment id> <output folder> "<steps>" [WIDTHxHEIGHT]
// Steps are separated by ; and each picture is taken with shot. For example:
//   "shot; press indicator; set tap 5; run 8; shot; set tap 0; run 1; record; tab questions; shot"
// Also: show <question from 0>, prove <question from 0> (after its answer; both need tab questions), pick <control> <option number from 0>, orbit <yaw> <pitch> <zoom>, answer <question from 0> <value>, open
const { chromium } = require("playwright"), http = require("http"), { spawn } = require("child_process"), path = require("path"), fs = require("fs");
(async () => {
  const [, , id, out, steps, size = "1100x640"] = process.argv, port = 8100 + Math.floor(Math.random() * 1800);
  fs.mkdirSync(out, { recursive: true });
  const server = spawn(process.execPath, [path.join(__dirname, "serve.js"), port], { stdio: "ignore" });
  const [width, height] = size.split("x").map(Number), browser = await chromium.launch(), page = await browser.newPage({ viewport: { width, height } });
  const errors = []; page.on("pageerror", e => errors.push(e.message)); page.on("console", m => { if (m.type() === "error" && !/fonts\.g|ERR_/.test(m.text())) errors.push(m.text()); });
  try {
    for (let i = 0; ; i++) { try { await page.goto(`http://localhost:${port}/`, { waitUntil: "commit" }); break; } catch (e) { if (i > 20) throw e; await new Promise(r => setTimeout(r, 200)); } }
    await page.waitForFunction(() => window.labTest, null, { timeout: 30000 });
    if (id !== "home") { await page.evaluate(id => labTest.open(id, 1), id); await page.evaluate(() => labTest.show("do")); }
    let n = 0;
    for (const step of steps.split(";").map(s => s.trim()).filter(Boolean)) {
      const [what, a, ...rest] = step.split(" "), b = rest.join(" ");
      if (what === "shot") { await page.waitForTimeout(700); const f = path.join(out, `${id}-${++n}.png`); await page.screenshot({ path: f }); console.log(f); }
      else if (what === "run") await page.evaluate(s => labTest.run(s), +a);
      else if (what === "tab") await page.evaluate(t => labTest.show(t), a);
      else if (what === "orbit") await page.evaluate(([y, p, z]) => labTest.orbit({ yaw: +y, pitch: +p, zoom: +z }), [a, ...rest]);
      else if (what === "scroll") await page.evaluate(y => { document.getElementById("panel").scrollTop = +y; }, a);
      else if (what === "show" || what === "prove") await page.evaluate(([w, i]) => document.querySelector(`[data-${w}="${i}"]`).click(), [what, a]);
      else await page.evaluate(([w, a, b]) => labTest.act({ set: "set", pick: "set", press: "press", record: "record", answer: "answer" }[w], a || "", b), [what, a, b]);
    }
    const s = id === "home" ? null : await page.evaluate(() => { const s = labTest.state(); return { message: s.message, readings: s.readings, rows: s.rows, got: s.got }; });
    if (s) console.log(JSON.stringify(s));
    console.log(errors.length ? "ERRORS " + errors.join("\n") : "no page errors");
  } finally { await browser.close(); server.kill(); }
})();
