// node exam-shots.js <repo> <out> <WxH> <regex> [part/parts] : for each exam problem, the problem, the start, each Show and each Prove; checks messages
const { chromium } = require("playwright"), { spawn } = require("child_process"), fs = require("fs");
(async () => {
  const [, , repo, out, size, filter, part = "0/1"] = process.argv, port = 8100 + Math.floor(Math.random() * 1800), [width, height] = size.split("x").map(Number), [p, n] = part.split("/").map(Number);
  fs.mkdirSync(out, { recursive: true });
  const server = spawn(process.execPath, [repo + "/web/serve.js", port], { stdio: "ignore" }), browser = await chromium.launch(), page = await browser.newPage({ viewport: { width, height } });
  let errors = []; page.on("pageerror", e => errors.push(e.message)); page.on("console", m => { if (m.type() === "error" && !/ERR_/.test(m.text())) errors.push(m.text()); });
  await new Promise(r => setTimeout(r, 700));
  await page.goto(`http://localhost:${port}/`, { waitUntil: "commit" }); await page.waitForFunction(() => window.labTest, null, { timeout: 30000 });
  await page.click("#sort-1");
  const ids = (await page.evaluate(() => [...document.querySelectorAll("[data-open]")].map(b => b.dataset.open))).filter(i => new RegExp(filter).test(i)).filter((_, i) => i % n === p);
  for (const id of ids) {
    const shot = async k => { await page.waitForTimeout(250); await page.screenshot({ path: `${out}/${id}-${k}.png` }); };
    await page.evaluate(async id => { await labTest.open(id[0], id[1]); }, [id, +(process.env.SEED || 3)]); await shot("0problem");
    await page.evaluate(() => { labTest.show("do"); }); await shot("1scene");
    await page.evaluate(() => { labTest.show("questions"); });
    const count = await page.evaluate(() => labTest.state().questions.length);
    for (let i = 0; i < count; i++) {
      if (await page.evaluate(i => { const b = document.querySelector(`[data-show="${i}"]`); if (b) b.click(); return !!b; }, i)) { await page.evaluate(() => { labTest.run(5); document.getElementById("say").scrollIntoView({ block: "end" }); }); await shot(`q${i}s`); }
      await page.evaluate(i => { for (let k = 0; k < 4 && !labTest.state().questions[i].closed; k++) labTest.act("answer", i, labTest.state().questions[i].number ? "0" : String(k % labTest.state().questions[i].options.length)); }, i);
      if (await page.evaluate(i => { const b = document.querySelector(`[data-prove="${i}"]`); if (b) b.click(); return !!b; }, i)) { await page.evaluate(() => { labTest.run(5); document.getElementById("say").scrollIntoView({ block: "end" }); }); await shot(`q${i}why`); }
    }
    console.log(id, count, errors.length ? "ERRORS " + errors.join("|") : "ok"); errors = [];
  }
  await browser.close(); server.kill();
})();
