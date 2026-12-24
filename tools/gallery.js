// node gallery.js <repo> <out> <WxH> <subject filter regex> : start and mid pictures of many experiments in one browser
const { chromium } = require("playwright"), { spawn } = require("child_process"), fs = require("fs");
(async () => {
  const [, , repo, out, size, filter] = process.argv, port = 8100 + Math.floor(Math.random() * 1800), [width, height] = size.split("x").map(Number);
  fs.mkdirSync(out, { recursive: true });
  const server = spawn(process.execPath, [repo + "/web/serve.js", port], { stdio: "ignore" }), browser = await chromium.launch(), page = await browser.newPage({ viewport: { width, height } });
  let errors = []; page.on("pageerror", e => errors.push(e.message)); page.on("console", m => { if (m.type() === "error" && !/ERR_/.test(m.text())) errors.push(m.text()); });
  await new Promise(r => setTimeout(r, 700));
  await page.goto(`http://localhost:${port}/`, { waitUntil: "commit" }); await page.waitForFunction(() => window.labTest, null, { timeout: 30000 });
  const ids = (await page.evaluate(() => [...document.querySelectorAll("[data-open]")].map(b => b.dataset.open))).filter(i => new RegExp(filter).test(i));
  for (const id of ids) {
    await page.evaluate(async id => { await labTest.open(id, 1); labTest.show("do"); }, id); await page.waitForTimeout(500); await page.screenshot({ path: `${out}/${id}-a.png` });
    // press every main button twice, let it run, record
    for (let k = 0; k < 3; k++) { await page.evaluate(() => { const c = labTest.state().controls.filter(c => c.type === "button" && c.on && c.main); if (c[0]) labTest.act("press", c[0].id); labTest.run(2); }); }
    await page.waitForTimeout(500); await page.screenshot({ path: `${out}/${id}-b.png` });
    console.log(id, errors.length ? "ERRORS " + errors.join("|") : "ok"); errors = [];
  }
  await browser.close(); server.kill();
})();
