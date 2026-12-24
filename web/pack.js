// Puts the models of each topic into one file, so that the browser fetches two files instead of many, and a host that
// limits the number of files can take the lab. Used by build.sh: node pack.js <models folder> <kit folder> <output folder>
const fs = require("fs"), path = require("path");
const [models, kit, out] = process.argv.slice(2), index = {};
fs.mkdirSync(out, { recursive: true });
for (const file of fs.readdirSync(kit).filter(f => /^Kit_.*\.g\.cs$/.test(f))) {
  const topic = file.slice(4, -5), code = fs.readFileSync(path.join(kit, file), "utf8"), pack = {};
  for (const [, name] of code.matchAll(/new Model\("(\w+)"/g)) {
    pack[name] = fs.readFileSync(path.join(models, name + ".glb")).toString("base64"); index[name] = topic;
  }
  if (Object.keys(pack).length) fs.writeFileSync(path.join(out, topic + ".json"), JSON.stringify(pack));
}
fs.writeFileSync(path.join(out, "index.json"), JSON.stringify(index));
const spare = fs.readdirSync(models).filter(f => f.endsWith(".glb") && !index[f.slice(0, -4)]);
if (!Object.keys(index).length || spare.length) { console.error("Models that no kit file lists:", spare.join(" ") || "all"); process.exit(1); }
