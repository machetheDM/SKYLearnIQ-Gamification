// node tools/tour.js <repo> <out> <WxH> <id pattern> [most pictures] : walks through every option of each experiment, presses the
// main button and takes a picture. Needs web/build.sh first.
const { chromium } = require("playwright"), { spawn } = require("child_process"), fs = require("fs");
(async () => {
  const [, , repo, out, size, filter, most = "9"] = process.argv, port = 8100 + Math.floor(Math.random() * 1800), [width, height] = size.split("x").map(Number);
  fs.mkdirSync(out, { recursive: true });
  const server = spawn(process.execPath, [repo + "/web/serve.js", port], { stdio: "ignore" }), browser = await chromium.launch(), page = await browser.newPage({ viewport: { width, height } });
  let errors = []; page.on("pageerror", e => errors.push(e.message)); page.on("console", m => { if (m.type() === "error" && !/ERR_/.test(m.text())) errors.push(m.text()); });
  await new Promise(r => setTimeout(r, 700));
  await page.goto(`http://localhost:${port}/`, { waitUntil: "commit" }); await page.waitForFunction(() => window.labTest, null, { timeout: 30000 });
  const ids = (await page.evaluate(() => [...document.querySelectorAll("[data-open]")].map(b => b.dataset.open))).filter(i => new RegExp(filter).test(i));
  for (const id of ids) {
    let n = 0; const shot = async () => { await page.waitForTimeout(350); await page.screenshot({ path: `${out}/${id}-${n++}.png` }); };
    await page.evaluate(async id => { await labTest.open(id, 1); labTest.show("do"); }, id); await shot();
    const main = seconds => page.evaluate(s => { const c = labTest.state().controls.find(c => c.type === "button" && c.on && c.main); if (c) labTest.act("press", c.id); labTest.run(s); }, seconds);
    await main(1.2); await shot(); await main(6); await shot();
    const seen = new Set();
    for (let guard = 0; guard < 40 && n < +most; guard++) {
      const step = await page.evaluate(seen => { for (const c of labTest.state().controls) if (c.type === "choice" && c.on) for (let i = 0; i < c.options.length; i++) if (!seen.includes(c.id + i) && c.index !== i) return [c.id, i]; return null; }, [...seen]);
      if (!step) break; seen.add(step[0] + step[1]);
      await page.evaluate(([c, i]) => labTest.act("pick", c, i), step); await main(5); await shot();
    }
    console.log(id, n, errors.length ? "ERRORS " + errors.join("|") : "ok"); errors = [];
  }
  await browser.close(); server.kill();
})();
