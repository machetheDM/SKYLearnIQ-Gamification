// node tools/maths-shots.js <out> <id pattern> [sizes] [questions as 0,2,3 | none] : pictures of Mathematics activities and problems.
// For each one: the first page, the scene, every question before it is answered (with Show), and after the right answer (with
// Prove). It also reports page errors, and text that is wider than its box. Needs web/build.sh first. SEED=5 gives other values.
// ANY=1 takes Physical Sciences items too, for those that use the plane or the newer kinds of answers.
// PRESS="press next; set a 2; run 3" does steps before the picture of the scene. TOUR=1 also takes every option of every choice.
const { chromium } = require("playwright"), { spawn } = require("child_process"), fs = require("fs"), path = require("path");
(async () => {
  const [, , out, filter, sizes = "1100x640,390x780", only = ""] = process.argv, port = 8100 + Math.floor(Math.random() * 1800), root = path.join(__dirname, "..");
  fs.mkdirSync(out, { recursive: true });
  const server = spawn(process.execPath, [root + "/web/serve.js", port], { stdio: "ignore" }), browser = await chromium.launch();
  let bad = 0;
  try {
    await new Promise(r => setTimeout(r, 500));
    await Promise.all(sizes.split(",").map(async size => {
      const [width, height] = size.split("x").map(Number), page = await browser.newPage({ viewport: { width, height } }), tag = width < 700 ? "phone" : "wide"; let errors = [];
      page.on("pageerror", e => errors.push(e.message)); page.on("console", m => { if (m.type() === "error" && !/ERR_|fonts\.g/.test(m.text())) errors.push(m.text()); });
      await page.goto(`http://localhost:${port}/`, { waitUntil: "commit" }); await page.waitForFunction(() => window.labTest, null, { timeout: 60000 });
      const ids = (await page.evaluate(any => labTest.list().filter(e => any || e.subject === "Mathematics").map(e => e.id), !!process.env.ANY)).filter(i => new RegExp(filter).test(i));
      if (!ids.length) console.log("no item matches", filter);
      for (const id of ids) {
        const shot = async k => { await page.waitForTimeout(250); await page.screenshot({ path: `${out}/${id}-${tag}-${k}.png` }); };
        const wide = async where => { const w = await page.evaluate(() => [...document.querySelectorAll("#panel *,#readings div,#formula")].filter(e => e.offsetParent && e.getBoundingClientRect().right > document.documentElement.clientWidth + 1).map(e => e.textContent.slice(0, 40)).slice(0, 3)); if (w.length) errors.push(`${where}: too wide: ${w.join(" / ")}`); };
        await page.evaluate(([id, seed]) => labTest.open(id, seed), [id, +(process.env.SEED || 3)]); await shot("0start"); await wide("start");
        await page.evaluate(() => labTest.show("do"));
        for (const step of (process.env.PRESS || "").split(";").map(s => s.trim()).filter(Boolean)) { const [w, a, ...b] = step.split(" "); await page.evaluate(([w, a, b]) => w === "run" ? labTest.run(+a) : labTest.act(w === "press" ? "press" : w === "record" ? "record" : "set", a || "", b), [w, a, b.join(" ")]); }
        await page.evaluate(() => labTest.run(1)); await shot("1scene"); await wide("scene");
        if (process.env.TOUR) for (const [c, i] of await page.evaluate(() => labTest.state().controls.filter(c => c.type === "choice").flatMap(c => c.options.map((_, i) => [c.id, i])))) { await page.evaluate(([c, i]) => { labTest.act("set", c, i); labTest.run(3); }, [c, i]); await shot(`1scene-${c}-${i}`); }
        const count = only === "none" ? 0 : await page.evaluate(() => { labTest.unlock(); labTest.show("questions"); return labTest.state().questions.length; });
        for (let i = 0; i < count; i++) {
          const want = !only || only.split(",").includes(String(i));
          await page.evaluate(i => { const b = document.querySelector(`[data-show="${i}"]`); if (b) { b.click(); labTest.run(4); } document.querySelectorAll(".question")[i].scrollIntoView({ block: "start" }); }, i); if (want) { await shot(`q${i}a`); await wide(`question ${i}`); }
          await page.evaluate(i => { labTest.solve(i); const b = document.querySelector(`[data-prove="${i}"]`); if (b) { b.click(); labTest.run(4); } document.querySelectorAll(".question")[i].scrollIntoView({ block: "start" }); }, i); if (want) { await shot(`q${i}b`); await wide(`answer ${i}`); }
          const s = await page.evaluate(i => { const q = labTest.state().questions[i]; return [q.got, q.marks, q.feedback]; }, i); if (s[0] !== s[1]) errors.push(`question ${i}: the right answer got ${s[0]} of ${s[1]}: ${s[2]}`);
        }
        console.log(id, tag, errors.length ? "PROBLEMS " + [...new Set(errors)].join(" | ") : "ok"); bad += errors.length; errors = [];
      }
      await page.close();
    }));
  } finally { await browser.close(); server.kill(); }
  process.exit(bad ? 1 : 0);
})();
