// Draws the lab's scene. It decides nothing: positions, colours and liquids all come from the C# code.
// The lab's z points away from the viewer and Three.js's points towards them, so z is flipped here.
function createLabView(host) {
  const T = THREE, D = Math.PI / 180, lin = c => new T.Color(typeof c === "number" ? c : "#" + c).convertSRGBToLinear();
  const renderer = new T.WebGLRenderer({ antialias: true, alpha: true });
  renderer.setPixelRatio(Math.min(devicePixelRatio || 1, 1.75));
  renderer.outputEncoding = T.sRGBEncoding; renderer.shadowMap.enabled = true; renderer.shadowMap.type = T.PCFSoftShadowMap;
  host.append(renderer.domElement);
  const scene = new T.Scene(), camera = new T.PerspectiveCamera(32, 1, 0.1, 400), stage = new T.Group();
  scene.add(stage, new T.HemisphereLight(0xeef5ff, 0xa89a88, 0.62));
  const sun = new T.DirectionalLight(0xfff4e2, 0.95);
  sun.position.set(-6, 13, 9); sun.castShadow = true; sun.shadow.mapSize.set(2048, 2048); sun.shadow.radius = 4; sun.shadow.bias = -0.0006; sun.shadow.normalBias = 0.02;
  Object.assign(sun.shadow.camera, { left: -16, right: 18, top: 16, bottom: -12, near: 1, far: 60 }); scene.add(sun, sun.target);

  // ---- materials, chosen by the names Blender gave them
  // Laboratory glass: clear face on, brighter at the edges, with one highlight.
  const glass = (colour, low, high) => new T.ShaderMaterial({
    transparent: true, depthWrite: false, side: T.DoubleSide, uniforms: { c: { value: lin(colour) }, low: { value: low }, high: { value: high } },
    vertexShader: "varying vec3 n,v;void main(){vec4 p=modelViewMatrix*vec4(position,1.);n=normalMatrix*normal;v=-p.xyz;gl_Position=projectionMatrix*p;}",
    fragmentShader: "uniform vec3 c;uniform float low,high;varying vec3 n,v;void main(){vec3 N=normalize(n),V=normalize(v);float e=pow(1.-abs(dot(N,V)),2.2),s=pow(max(0.,abs(dot(N,normalize(V+vec3(-.45,.75,.5))))),60.);gl_FragColor=vec4(mix(c*mix(.55,1.,1.-e),vec3(1.),s),clamp(mix(low,high,e)+s*.7,0.,1.));\n#include <encodings_fragment>\n}"
  });
  function material(name) {
    const [kind, colour] = name.split(".")[0].split("_");
    if (kind === "Clear") return glass(colour, 0.07, 0.62);
    if (kind === "Glass") return glass(colour, 0.35, 0.8);
    if (kind === "Beam") return new T.MeshBasicMaterial({ color: lin(colour), transparent: true, opacity: 0.4, depthWrite: false, side: T.DoubleSide });
    if (kind === "Flat") return new T.MeshBasicMaterial({ color: lin(colour) });
    const m = new T.MeshStandardMaterial({ color: lin(colour), roughness: kind === "Paint" ? 0.35 : kind === "Metal" ? 0.3 : 0.85, metalness: kind === "Metal" ? 0.35 : 0 });
    if (kind === "Glow") { m.emissive = lin(colour); m.emissiveIntensity = 0.3; }
    return m;
  }

  // ---- models
  const loader = new T.GLTFLoader(), loaded = {};
// web/pack.js puts the models of a topic in one file; index.json says which file has a model.
  const files = {}, file = name => files[name] = files[name] || fetch(`models/${name}.json`).then(r => { if (!r.ok) throw new Error(`${name}: ${r.status}`); return r.json(); }).catch(e => { delete files[name]; throw e; });
  const load = name => loaded[name] = loaded[name] || (async () => {
    const pack = await file((await file("index"))[name]), bytes = Uint8Array.from(atob(pack[name]), c => c.charCodeAt(0));
    return new Promise((ok, no) => loader.parse(bytes.buffer, "", g => ok(g.scene), no));
  })().catch(e => { delete loaded[name]; throw e; });
  const place = (o, at, turn) => { o.position.set(at[0], at[1], -at[2]); o.rotation.set(-turn[0] * D, -turn[1] * D, turn[2] * D, "YXZ"); };

  let props = {}, shapes = {}, signs = {}, dots = null, cam = null, room = null, count = 0;
  const speck = new T.SphereGeometry(1, 10, 8), MAX = 700, M = new T.Matrix4(), C = new T.Color();

  function build(p, model) {
    const g = new T.Group(), parts = {};
    model.updateMatrixWorld(true);
    const nodes = model.children.filter(n => n.name && n.name !== "AxisX");
    for (const n of nodes) {
      const pivot = new T.Group(), copy = n.clone(true); pivot.position.copy(n.position); copy.position.set(0, 0, 0); pivot.add(copy);
      const mats = [];
      copy.traverse(o => { if (o.isMesh) { o.material = material(o.material.name); const see = o.material.transparent; o.castShadow = !see && !o.material.isMeshBasicMaterial; o.receiveShadow = !see; o.renderOrder = see ? 5 : 0; o.userData.prop = p; mats.push([o.material, o.material.color ? o.material.color.clone() : null, o.material.emissiveIntensity]); } });
      parts[n.name] = { pivot, home: n.position.clone(), mats }; g.add(pivot);
    }
    stage.add(g);
    return { g, parts };
  }

  // Mathematics in a label: the C# code has laid it out, so only paint it.
  const written = {};
  function mathematics(s) {
    const m = written[s.text] = written[s.text] || api.written(s.text), px = 64, pad = s.k ? 20 : 8, c = document.createElement("canvas"), k = c.getContext("2d");
    const up = Math.max(m.up, .8), down = Math.max(m.down, .22), w = c.width = Math.ceil(m.w * px + pad * 2), h = c.height = Math.ceil((up + down) * px + pad * 1.2), y0 = up * px + pad * .6;
    if (s.k) card(k, w, h);
    k.lineJoin = k.lineCap = "round"; k.textBaseline = "alphabetic";
    for (const pass of s.k ? [1] : [0, 1]) {            // without a card, a light edge goes first
      for (const [t, x, y, size, italic, colour] of m.runs) { k.font = `${italic ? "italic " : ""}600 ${size * px}px "Barlow", Arial, sans-serif`; if (pass) { k.fillStyle = "#" + (colour || s.c); k.fillText(t, pad + x * px, y0 - y * px); } else { k.strokeStyle = "rgba(255,255,255,.9)"; k.lineWidth = 12; k.strokeText(t, pad + x * px, y0 - y * px); } }
      for (const [thick, colour, ...p] of m.lines) { k.lineWidth = thick * px * 1.25 + (pass ? 0 : 10); k.strokeStyle = pass ? "#" + (colour || s.c) : "rgba(255,255,255,.9)"; k.beginPath(); for (let i = 0; i < p.length; i += 2) k[i ? "lineTo" : "moveTo"](pad + p[i] * px, y0 - p[i + 1] * px); k.stroke(); }
    }
    const t = new T.CanvasTexture(c); t.encoding = T.sRGBEncoding; t.anisotropy = 4;
    return { t, w: w / px, h: h / px };
  }
  function card(k, w, h) { k.fillStyle = "rgba(255,255,255,.88)"; k.beginPath(); k.moveTo(18, 0); k.arcTo(w, 0, w, h, 18); k.arcTo(w, h, 0, h, 18); k.arcTo(0, h, 0, 0, 18); k.arcTo(0, 0, w, 0, 18); k.fill(); }

  function letters(s) {
    if (s.text.includes("`")) return mathematics(s);
    const c = document.createElement("canvas"), k = c.getContext("2d"), px = 64, font = `600 ${px}px "Barlow", Arial, sans-serif`, lines = s.text.split("\n");
    k.font = font; const w = Math.max(8, ...lines.map(l => k.measureText(l).width)) + (s.f ? 40 : 8), h = px * 1.2 * lines.length + (s.f ? 20 : 0);
    c.width = w; c.height = h; k.font = font; k.textAlign = "center"; k.textBaseline = "middle";
    if (s.f && s.k) card(k, w, h);
    else if (s.f) { k.strokeStyle = "rgba(255,255,255,.9)"; k.lineWidth = 12; k.lineJoin = "round"; lines.forEach((l, i) => k.strokeText(l, w / 2, 10 + px * 1.2 * (i + 0.53))); }
    k.fillStyle = "#" + s.c; lines.forEach((l, i) => k.fillText(l, w / 2, (s.f ? 10 : 0) + px * 1.2 * (i + 0.53)));
    const t = new T.CanvasTexture(c); t.encoding = T.sRGBEncoding; t.anisotropy = 4;
    return { t, w: w / px, h: h / px };
  }

  const api = {
    async open(info) {
      stage.clear(); props = {}; shapes = {}; signs = {}; cam = null; api.orbit = { yaw: 0, pitch: 0, zoom: 1 }; const me = ++count;
      const names = info.room ? [...info.models, info.room] : info.models;
      const all = Object.fromEntries(await Promise.all(names.map(async n => [n, await load(n)])));
      if (me !== count) return;
      api.models = all;
      if (info.room) { room = build(null, all[info.room]).g; room.traverse(o => { o.castShadow = false; }); }
      dots = new T.InstancedMesh(speck, new T.MeshLambertMaterial({ transparent: true, opacity: 0.85 }), MAX); dots.setColorAt(0, C.set(0xffffff)); dots.count = 0; dots.frustumCulled = false; dots.renderOrder = 4; stage.add(dots);
    },
    draw(f, dt) {
      for (const p of f.props) {
        const o = props[p.id] = props[p.id] || build(p.id, api.models[p.m]);
        o.tap = p.tap; o.g.visible = !!p.v; o.g.scale.setScalar(p.s); place(o.g, p.at, p.turn);
        for (const name in p.parts) {
          const [move, turn, s, on, colour, glow] = p.parts[name], q = o.parts[name]; if (!q) continue;
          place(q.pivot, move, turn); q.pivot.position.add(q.home); q.pivot.scale.set(s[0], s[1], s[2]); q.pivot.visible = !!on;
          const key = colour + "|" + glow; if (q.key === key) continue; q.key = key;
          for (const [m, own, shine] of q.mats) {
            const c = colour ? lin(colour) : own; if (!c) { if (colour && m.uniforms) m.uniforms.c.value = lin(colour); continue; }
            m.color.copy(c); if (m.emissive) { m.emissive.copy(c); m.emissiveIntensity = glow || shine * (shine === 0.3) ; }
          }
        }
      }
      for (const s of f.shapes) {
        let o = shapes[s.id];
        if (!o) { o = shapes[s.id] = new T.Mesh(new T.BufferGeometry(), null); o.userData.prop = s.in; (s.in ? props[s.in].g : stage).add(o); }
        if (!o.material || o.bright !== s.b) { o.bright = s.b; o.material = s.b ? new T.MeshBasicMaterial({ side: T.DoubleSide }) : new T.MeshStandardMaterial({ roughness: 0.4, side: T.DoubleSide }); o.look = ""; }
        const look = s.c + s.a; if (o.look !== look) { o.look = look; o.material.color.copy(lin(s.c)); const see = s.a < 0.995; o.material.transparent = see; o.material.opacity = s.a; o.material.depthWrite = !see; o.renderOrder = see ? 3 : 0; o.castShadow = !see && !s.b; o.material.needsUpdate = true; }
        if (s.p) {
          let g = o.geometry; const a = new Float32Array(s.p); for (let i = 2; i < a.length; i += 3) a[i] = -a[i];
          const t = s.t; for (let i = 0; i < t.length; i += 3) { const k = t[i + 1]; t[i + 1] = t[i + 2]; t[i + 2] = k; }
          // Reuse the graphics memory when the size is the same. Otherwise start again, or old normals would stay.
          if (g.index && g.attributes.position.array.length === a.length && g.index.array.length === t.length) { g.attributes.position.array.set(a); g.index.array.set(t); g.attributes.position.needsUpdate = g.index.needsUpdate = true; }
          else { g.dispose(); g = o.geometry = new T.BufferGeometry(); g.setAttribute("position", new T.BufferAttribute(a, 3)); g.setIndex(t); }
          g.computeVertexNormals(); g.computeBoundingSphere();
        }
        place(o, s.at, s.turn); o.scale.set(s.s[0], s.s[1], s.s[2]); o.visible = !!s.v;
      }
      for (const s of f.signs) {
        let o = signs[s.id];
        if (!o) { o = signs[s.id] = s.f ? new T.Sprite(new T.SpriteMaterial({ depthTest: false })) : new T.Mesh(new T.PlaneGeometry(1, 1), new T.MeshBasicMaterial({ transparent: true, depthWrite: false })); o.renderOrder = s.f ? 9 : 6; (s.in ? props[s.in].g : stage).add(o); }
        const key = s.text + s.c + s.size; if (o.key !== key && o.words === s.text + s.c && o.box) { o.key = key; o.scale.set(o.box.w * s.size, o.box.h * s.size, 1); }
        if (o.key !== key) { o.key = key; o.words = s.text + s.c; if (o.material.map) o.material.map.dispose(); const l = o.box = letters(s); o.material.map = l.t; o.material.transparent = true; o.material.needsUpdate = true; o.scale.set(l.w * s.size, l.h * s.size, 1); }
        place(o, s.at, [0, 0, 0]); o.visible = !!s.v && s.text !== "";
      }
      const d = f.dots, n = Math.min(MAX, d.length / 7);
      for (let i = 0; i < n; i++) { const k = i * 7, z = d[k + 3] * (0.4 + 0.6 * d[k + 4]); M.makeScale(z, z, z).setPosition(d[k], d[k + 1], -d[k + 2]); dots.setMatrixAt(i, M); dots.setColorAt(i, C.setHex(d[k + 5]).convertSRGBToLinear()); }
      dots.count = n; dots.instanceMatrix.needsUpdate = true; if (dots.instanceColor) dots.instanceColor.needsUpdate = true;
      // Ease towards the camera the experiment asks for, plus the learner's own orbit and zoom.
      const w = f.camera, k = cam ? 1 - Math.exp(-4 * dt) : 1; cam = cam || w.slice(); for (let i = 0; i < 6; i++) cam[i] += (w[i] - cam[i]) * k;
      const o = api.orbit, narrow = Math.max(1, 1.25 / camera.aspect), r = cam[3] * o.zoom * narrow, y = (cam[4] + o.yaw) * D, p = Math.min(f.high, Math.max(f.low, cam[5] + o.pitch)) * D;
      camera.position.set(cam[0] + r * Math.sin(y) * Math.cos(p), cam[1] + r * Math.sin(p), -cam[2] + r * Math.cos(y) * Math.cos(p)); camera.up.set(0, 1, 0); if (Math.abs(p) > 1.5) camera.up.set(-Math.sin(y), 0, -Math.cos(y)); camera.lookAt(cam[0], cam[1], -cam[2]);
      renderer.render(scene, camera);
    },
    orbit: { yaw: 0, pitch: 0, zoom: 1 }, onTap: null,
    // The lab's code says what a finger touches in a mathematical scene, moves its grips, and lays out its labels.
    pick: null, drag: null, written: null, sized: null
  };
  function look(e) {
    const b = el.getBoundingClientRect(); ray.setFromCamera({ x: (e.clientX - b.left) / b.width * 2 - 1, y: 1 - (e.clientY - b.top) / b.height * 2 }, camera);
    const o = ray.ray.origin, d = ray.ray.direction; return [o.x, o.y, -o.z, d.x, d.y, -d.z];
  }
  const touch = (e, points) => api.pick ? api.pick(...look(e), points * 2 * Math.tan(16 * D) / Math.max(1, el.clientHeight)) : "";
  let held = null;

  // ---- drag to look around, pinch or scroll to zoom, tap to use
  const fingers = new Map(); let moved = 0, gap = 0; const el = renderer.domElement, ray = new T.Raycaster(); el.style.touchAction = "none";
  const zoom = k => { api.orbit.zoom = Math.min(1.8, Math.max(0.35, api.orbit.zoom * k)); };
  function find(e) {
    const got = touch(e, 24); if (got.startsWith("tap ")) return got.slice(4);
    const b = el.getBoundingClientRect(); ray.setFromCamera({ x: (e.clientX - b.left) / b.width * 2 - 1, y: 1 - (e.clientY - b.top) / b.height * 2 }, camera);
    for (const h of ray.intersectObjects(stage.children, true)) { const p = props[h.object.userData.prop]; if (p && p.tap) return p.tap; if (h.object.material.transparent === false && h.object !== dots) return null; }
    return null;
  }
  el.addEventListener("pointerdown", e => { el.setPointerCapture(e.pointerId); fingers.set(e.pointerId, [e.clientX, e.clientY]); if (fingers.size === 1) { moved = 0; const got = touch(e, e.pointerType === "mouse" ? 20 : 30); held = got.startsWith("drag ") ? got.slice(5) : null; if (held) el.style.cursor = "grabbing"; } else held = null; gap = 0; });
  el.addEventListener("pointermove", e => {
    const f = fingers.get(e.pointerId); if (!f) { el.style.cursor = touch(e, 20).startsWith("drag ") ? "move" : find(e) ? "pointer" : "grab"; return; }
    const dx = e.clientX - f[0], dy = e.clientY - f[1]; f[0] = e.clientX; f[1] = e.clientY; moved += Math.abs(dx) + Math.abs(dy);
    if (held && fingers.size === 1) { if (moved > 3) api.drag(held, ...look(e)); return; }
    if (fingers.size === 2) { const [a, b] = [...fingers.values()], g = Math.hypot(a[0] - b[0], a[1] - b[1]); if (gap) zoom(gap / g); gap = g; return; }
    api.orbit.yaw = Math.min(75, Math.max(-75, api.orbit.yaw - dx * 0.35)); api.orbit.pitch = Math.min(60, Math.max(-20, api.orbit.pitch + dy * 0.3));
  });
  const lift = e => { const was = held; if (fingers.size < 2) held = null; if (fingers.delete(e.pointerId) && !was && e.type === "pointerup" && moved < 8) { const id = find(e); if (id && api.onTap) api.onTap(id); } gap = 0; };
  el.addEventListener("pointerup", lift); el.addEventListener("pointercancel", lift);
  el.addEventListener("wheel", e => { e.preventDefault(); zoom(Math.exp(e.deltaY * 0.001)); }, { passive: false });
  const fit = () => { const w = host.clientWidth, h = host.clientHeight; if (!w || !h) return; renderer.setSize(w, h, false); camera.aspect = w / h; camera.updateProjectionMatrix(); if (api.sized) api.sized(w, h); };
  api.fit = fit; new ResizeObserver(fit).observe(host); fit();
  return api;
}
