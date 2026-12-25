// Puts the models of each topic into one file, so that the browser fetches two files instead of many, and a host that
// limits the number of files can take the lab. Used by build.sh: node pack.js <models folder> <kit folder> <output folder>
const fs = require("fs"), path = require("path");
const [models, kit, out, only = "all"] = process.argv.slice(2), index = {}, want = only === "all" ? null : new Set(only.split(/\s+/));
// The last argument may name the models to take, for a page with one subject only.
fs.mkdirSync(out, { recursive: true });
for (const file of fs.readdirSync(kit).filter(f => /^Kit_.*\.g\.cs$/.test(f))) {
  if (want && !(want.size && [...fs.readFileSync(path.join(kit, file), "utf8").matchAll(/new Model\("(\w+)"/g)].some(m => want.has(m[1])))) continue;
  const topic = file.slice(4, -5), code = fs.readFileSync(path.join(kit, file), "utf8"), pack = {};
  for (const [, name] of code.matchAll(/new Model\("(\w+)"/g)) {
    if (want && !want.has(name)) continue;
    pack[name] = fs.readFileSync(path.join(models, name + ".glb")).toString("base64"); index[name] = topic;
  }
  if (Object.keys(pack).length) fs.writeFileSync(path.join(out, topic + ".json"), JSON.stringify(pack));
}
fs.writeFileSync(path.join(out, "index.json"), JSON.stringify(index));
const spare = fs.readdirSync(models).filter(f => f.endsWith(".glb") && !index[f.slice(0, -4)]);
if (!want && (!Object.keys(index).length || spare.length)) { console.error("Models that no kit file lists:", spare.join(" ") || "all"); process.exit(1); }
