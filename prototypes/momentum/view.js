// The 3D crash yard. It only draws what missions.js calculates.
(function (root) {
  "use strict";
  const { motion, NOSE } = root.Missions;

  function createView(host) {
    const T = root.THREE;
    const calm = matchMedia("(prefers-reduced-motion: reduce)").matches;
    const renderer = new T.WebGLRenderer({ antialias: true, alpha: true });
    renderer.setPixelRatio(Math.min(devicePixelRatio || 1, 1.75));
    renderer.outputEncoding = T.sRGBEncoding;
    renderer.shadowMap.enabled = true;
    renderer.shadowMap.type = T.PCFSoftShadowMap;
    host.append(renderer.domElement);

    const scene = new T.Scene();
    scene.fog = new T.Fog(new T.Color(0xbfe0f5).convertSRGBToLinear(), 45, 170);
    const camera = new T.PerspectiveCamera(38, 1, 0.1, 300);
    scene.add(new T.HemisphereLight(0xe8f4ff, 0xc99a78, 0.95));
    const sun = new T.DirectionalLight(0xfff0d8, 1.35);
    sun.castShadow = true;
    sun.shadow.mapSize.set(1024, 1024);
    Object.assign(sun.shadow.camera, { left: -16, right: 16, top: 12, bottom: -8, near: 1, far: 60 });
    scene.add(sun, sun.target);

    // ---- helpers
    // Screen colours have to be converted to linear light or they look washed out.
    const lin = color => new T.Color(color).convertSRGBToLinear();
    const mat = (color, more) => new T.MeshStandardMaterial({ color: lin(color), roughness: 0.6, metalness: 0.05, ...more });
    const mesh = (geo, m, x = 0, y = 0, z = 0) => {
      const o = new T.Mesh(geo, m); o.position.set(x, y, z); o.castShadow = o.receiveShadow = true; return o;
    };
    const box = (w, h, d, m, x, y, z) => mesh(new T.BoxGeometry(w, h, d), m, x, y, z);
    const cyl = (r, h, m, x, y, z, seg = 20, r2 = r) => mesh(new T.CylinderGeometry(r, r2, h, seg), m, x, y, z);
    // A side profile [x, y] pulled out to the vehicle's width.
    const hull = (pts, width, m, holes = []) => {
      const path = q => q.map(p => new T.Vector2(p[0], p[1]));
      const s = new T.Shape(path(pts)); s.holes = holes.map(h => new T.Path(path(h)));
      const g = new T.ExtrudeGeometry(s, { depth: width - 0.12, bevelEnabled: true, bevelSize: 0.06, bevelThickness: 0.06, bevelSegments: 2 });
      g.translate(0, 0, -(width - 0.12) / 2);
      return mesh(g, m);
    };
    const paint = (w, h, draw) => {
      const c = document.createElement("canvas"); c.width = w; c.height = h;
      const t = new T.CanvasTexture(c); t.encoding = T.sRGBEncoding;
      t.redraw = (...a) => { draw(c.getContext("2d"), w, h, ...a); t.needsUpdate = true; };
      t.redraw(); return t;
    };
    const FONT = '"Barlow Condensed", "Arial Narrow", Arial, sans-serif';

    // ---- ground and Joburg skyline
    const flat = (w, d, color, x, y, z) => {
      const o = new T.Mesh(new T.PlaneGeometry(w, d), mat(color, { roughness: 1 }));
      o.rotation.x = -Math.PI / 2; o.position.set(x, y, z); o.receiveShadow = true; scene.add(o); return o;
    };
    flat(400, 300, 0xb8764a, 0, -0.03, 0);
    flat(400, 40, 0xc99a5b, 0, -0.02, -42);
    flat(240, 9, 0x4b5057, 0, 0, 0);
    [-4.2, 4.2].forEach(z => flat(240, 0.14, 0xf4f4ee, 0, 0.01, z));
    for (let x = -100; x <= 100; x += 5) flat(0.12, 1.1, 0xf4f4ee, x, 0.012, 3.5);
    const far = color => new T.MeshBasicMaterial({ color: lin(color) });
    const skyline = new T.Group(); scene.add(skyline);
    const block = (x, w, h, z = -78, c = 0x8fb3cc) => { const b = new T.Mesh(new T.BoxGeometry(w, h, 4), far(c)); b.position.set(x, h / 2, z); skyline.add(b); };
    let seed = 7; const rnd = () => (seed = seed * 16807 % 2147483647) / 2147483647;
    for (let x = -120; x < 120; x += 6) block(x + rnd() * 3, 3 + rnd() * 4, 4 + rnd() * 10, -80, rnd() > 0.5 ? 0x9cc0d8 : 0x8fb3cc);
    const ponte = new T.Mesh(new T.CylinderGeometry(3, 3, 20, 20), far(0x7da4bf)); ponte.position.set(20, 10, -76); skyline.add(ponte);
    const sign = new T.Mesh(new T.CylinderGeometry(3.15, 3.15, 2.4, 20), far(0xd9564f)); sign.position.set(20, 19.6, -76); skyline.add(sign);
    [[0.9, 24, 12], [2.6, 3.4, 23], [1.8, 2, 26], [0.25, 7, 30]].forEach(([r, h, y]) => { const t = new T.Mesh(new T.CylinderGeometry(r, r * (h === 3.4 ? 0.7 : 1), h, 16), far(0x7da4bf)); t.position.set(-9, y, -76); skyline.add(t); });
    // Tyre stacks and fence posts along the back of the yard
    const rubber = mat(0x23262b, { roughness: 0.95 }), post = mat(0xe9ecef);
    for (let x = -60; x <= 60; x += 4) {
      scene.add(cyl(0.05, 1.5, post, x, 0.75, -7));
      if (x % 12 === 0) for (let i = 0; i < 3; i++) for (const dx of [0, 1.05]) { const t = mesh(new T.TorusGeometry(0.36, 0.17, 8, 18), rubber, x + dx, 0.17 + i * 0.32, -5.7); t.rotation.x = Math.PI / 2; scene.add(t); }
    }
    [0.7, 1.35].forEach(y => scene.add(box(240, 0.05, 0.04, post, 0, y, -7)));

    // ---- barriers
    const hazard = paint(512, 256, (c, w, h) => {
      c.fillStyle = "#ffd21f"; c.fillRect(0, 0, w, h); c.fillStyle = "#1c1f24";
      for (let x = -h; x < w + h; x += 96) { c.beginPath(); c.moveTo(x, h); c.lineTo(x + 48, h); c.lineTo(x + 48 + h, 0); c.lineTo(x + h, 0); c.fill(); }
    });
    const concrete = mat(0xc9ccce, { roughness: 0.95 });
    const wall = new T.Group(); scene.add(wall);
    wall.add(box(2.6, 2.7, 5, concrete, 1.36, 1.35, 0));
    const face = box(0.06, 2.1, 4.6, new T.MeshStandardMaterial({ map: hazard, roughness: 0.8 }), 0.03, 1.25, 0); wall.add(face);
    const side = new T.Mesh(new T.PlaneGeometry(2.6, 0.6), new T.MeshStandardMaterial({ map: hazard, roughness: 0.8 })); side.position.set(1.36, 2.3, 2.51); wall.add(side);
    const foam = new T.Group(); scene.add(foam);
    foam.add(box(1.8, 2.3, 4.6, mat(0xc7362f, { roughness: 0.9 }), 0.9, 1.15, 0));
    for (let i = 0; i < 3; i++) foam.add(box(0.12, 2.36, 4.66, mat(0x96231f), 0.45 + i * 0.45, 1.15, 0));
    const foamWall = box(1.6, 2.7, 5, concrete, 2.65, 1.35, 0); scene.add(foamWall);

    // Scoreboard
    const boardTex = paint(640, 256, (c, w, h, label = "", big = "", unit = "", tone = "#fff") => {
      c.fillStyle = "#14213a"; c.fillRect(0, 0, w, h);
      c.textAlign = "center"; c.fillStyle = "#b9cdf5"; c.font = `600 44px ${FONT}`; c.fillText(label, w / 2, 58);
      c.fillStyle = tone; c.font = `700 118px ${FONT}`; c.fillText(big, w / 2, 168, w - 40);
      c.fillStyle = "#b9cdf5"; c.font = `600 40px ${FONT}`; c.fillText(unit, w / 2, 226);
    });
    const board = new T.Group(); scene.add(board);
    board.add(box(4.6, 1.95, 0.2, mat(0x14213a), 0, 4.35, 0), cyl(0.09, 3.6, post, -1.7, 1.8, 0), cyl(0.09, 3.6, post, 1.7, 1.8, 0));
    const screen = new T.Mesh(new T.PlaneGeometry(4.4, 1.76), new T.MeshBasicMaterial({ map: boardTex }));
    screen.position.set(0, 4.35, 0.11); board.add(screen);

    // Positive-direction arrow on the road
    const arrow = new T.Group(); scene.add(arrow);
    const ink = new T.MeshBasicMaterial({ color: 0xffffff });
    const shaft = new T.Mesh(new T.PlaneGeometry(2, 0.16), ink), tip = new T.Mesh(new T.CircleGeometry(0.34, 3), ink);
    tip.position.x = 1.2; arrow.add(shaft, tip); arrow.rotation.x = -Math.PI / 2; arrow.position.set(-6, 0.02, 2.9);

    // ---- vehicles. Contact face at x = 0, body along -x. Nose folds, cabin does not.
    const glass = mat(0x23394f, { roughness: 0.15, metalness: 0.4, transparent: true, opacity: 0.3, depthWrite: false });
    const dummySkin = mat(0xffb01f), dummyBody = mat(0x2d3238);
    function vehicle(o) {
      const g = new T.Group(), cabin = new T.Group(), nose = new T.Group(), body = mat(o.color, { roughness: 0.35 }), trim = mat(0x2a2e34);
      nose.position.x = -NOSE;
      cabin.add(hull(o.cabin, o.width, body, o.windows)); // windows are cut right through, so the dummies show
      const noseHull = hull(o.nose, o.width - 0.04, mat(o.color, { roughness: 0.35 })); nose.add(noseHull);
      o.windows.forEach(w => { const p = hull(w, o.width - 0.06, glass); p.castShadow = false; cabin.add(p); });
      (o.trim || []).forEach(([w, h, x, y, color]) => cabin.add(box(w, h, o.width + 0.07, mat(color), x, y, 0)));
      const wheels = [];
      const wheel = (x, parent) => [-1, 1].forEach(s => {
        const w = new T.Group(); w.position.set(x, 0.36, s * (o.width / 2 - 0.08));
        const tyre = cyl(0.36, 0.26, rubber, 0, 0, 0, 24); tyre.rotation.x = Math.PI / 2;
        const hub = cyl(0.19, 0.28, post, 0, 0, 0, 8); hub.rotation.x = Math.PI / 2;
        w.add(tyre, hub); parent.add(w); wheels.push(w);
      });
      o.wheels.forEach(x => wheel(x, cabin));
      const lamp = mat(o.lamp, { emissive: lin(o.lamp), emissiveIntensity: 0.35 });
      [-1, 1].forEach(s => nose.add(box(0.1, 0.2, 0.34, lamp, NOSE - 0.02, 0.78, s * (o.width / 2 - 0.3))));
      nose.add(box(0.14, 0.2, o.width, trim, NOSE - 0.03, 0.42, 0));
      const heads = [];
      (o.seats || []).forEach(([x, y]) => [-0.45, 0.45].forEach(z => {
        const d = new T.Group(); d.position.set(x, y, z);
        const head = mesh(new T.SphereGeometry(0.15, 14, 10), dummySkin.clone(), 0, 0.42, 0); d.add(head, cyl(0.17, 0.5, dummyBody, 0, 0, 0, 10)); cabin.add(d); heads.push({ d, head });
      }));
      g.add(cabin, nose); scene.add(g);
      return {
        g, len: o.len,
        fold(c) {
          const inNose = Math.min(c, NOSE - 0.12), rest = Math.max(0, c - inNose);
          nose.scale.set((NOSE - inNose) / NOSE, 1 + inNose * 0.1, 1 + inNose * 0.05);
          nose.rotation.z = -inNose * 0.06;
          cabin.scale.x = 1 - rest / (o.len - NOSE); cabin.position.x = -o.len * (1 - cabin.scale.x);
          nose.position.x = -NOSE - rest;
        },
        show(on) { noseHull.material.color.copy(lin(on || o.color)); },
        lean(a) { heads.forEach(h => { h.d.rotation.z = -a; }); },
        hurt(on) { heads.forEach(h => { h.head.material.color.copy(lin(on ? 0xe0342b : 0xffb01f)); }); },
        roll(dx) { wheels.forEach(w => { w.rotation.z -= dx / 0.36; }); }
      };
    }
    const livery = paint(1024, 160, (c, w, h) => {
      c.fillStyle = "#2563eb"; c.fillRect(0, 0, w, h); c.fillStyle = "#ffd21f"; c.fillRect(0, h - 22, w, 22);
      c.fillStyle = "#fff"; c.font = `700 104px ${FONT}`; c.textAlign = "center"; c.fillText("SKYLearnIQ crash test", w / 2, 104, w - 60);
    });
    const taxi = vehicle({
      len: 5.2, width: 1.9, color: 0xf7f7f2, lamp: 0xfff2c4,
      cabin: [[-5.14, 0.36], [-1.2, 0.36], [-1.2, 1.2], [-1.95, 2.2], [-2.3, 2.3], [-4.9, 2.3], [-5.14, 2]],
      nose: [[0, 0.36], [1.12, 0.4], [1.12, 0.92], [0.85, 1.08], [0, 1.26]],
      windows: [[[-2.35, 1.32], [-1.5, 1.32], [-2.02, 1.98], [-2.35, 1.98]], [[-3.6, 1.32], [-2.55, 1.32], [-2.55, 1.98], [-3.6, 1.98]], [[-4.85, 1.32], [-3.8, 1.32], [-3.8, 1.98], [-4.85, 1.98]]],
      wheels: [-1.62, -4.3], seats: [[-2.1, 1.12], [-3.05, 1.12], [-4.3, 1.12]]
    });
    [-1, 1].forEach(s => {
      const p = new T.Mesh(new T.PlaneGeometry(3.4, 0.5), new T.MeshStandardMaterial({ map: livery, roughness: 0.5 }));
      p.position.set(-3.2, 0.98, s * 0.957); if (s < 0) p.rotation.y = Math.PI; taxi.g.children[0].add(p);
    });
    const car = vehicle({
      len: 3.8, width: 1.7, color: 0xd9392f, lamp: 0xb3170f,
      cabin: [[-3.74, 0.34], [-1.2, 0.34], [-1.2, 1.42], [-2.1, 1.45], [-2.8, 0.98], [-3.7, 0.86]],
      nose: [[0, 0.34], [1.12, 0.38], [1.12, 0.9], [0.62, 1.38], [0, 1.42]],
      windows: [[[-1.9, 0.95], [-1.25, 0.95], [-1.25, 1.3], [-1.9, 1.3]], [[-2.6, 0.95], [-2.05, 0.95], [-2.05, 1.3]]],
      wheels: [-1.0, -3.0]
    });
    const bakkie = vehicle({
      len: 5, width: 1.8, color: 0x1f8a70, lamp: 0xfff2c4,
      cabin: [[-4.94, 0.42], [-1.2, 0.42], [-1.2, 1.12], [-1.8, 1.72], [-2.85, 1.72], [-2.95, 1.1], [-4.94, 1.1]],
      nose: [[0, 0.42], [1.12, 0.45], [1.12, 0.95], [0.9, 1.05], [0, 1.14]],
      windows: [[[-2.7, 1.12], [-1.5, 1.12], [-1.86, 1.52], [-2.7, 1.52]]],
      trim: [[1.8, 0.05, -3.95, 1.13, 0x22262b]], wheels: [-1.55, -4.1], seats: [[-2.2, 0.85]]
    });
    [car, bakkie].forEach(v => { v.g.rotation.y = Math.PI; });

    // ---- drone with a marker ring on the road
    const drone = new T.Group(); scene.add(drone);
    drone.add(box(0.6, 0.18, 0.4, mat(0x20242a), 0, 0, 0), mesh(new T.SphereGeometry(0.14, 12, 10), mat(0x2563eb), 0, -0.14, 0));
    const blades = [];
    [[-0.5, -0.45], [-0.5, 0.45], [0.5, -0.45], [0.5, 0.45]].forEach(([x, z]) => { const b = box(0.62, 0.02, 0.07, post, x, 0.16, z); blades.push(b); drone.add(b, cyl(0.03, 0.2, rubber, x, 0.06, z, 6)); });
    const beam = new T.Mesh(new T.ConeGeometry(1.5, 4.2, 28, 1, true), new T.MeshBasicMaterial({ color: 0xffe56b, transparent: true, opacity: 0.2, side: T.DoubleSide, depthWrite: false }));
    beam.position.y = -2.2; drone.add(beam);
    const ring = new T.Mesh(new T.RingGeometry(1.45, 1.65, 40), new T.MeshBasicMaterial({ color: 0xffe14d, side: T.DoubleSide })); ring.rotation.x = -Math.PI / 2; scene.add(ring);

    // ---- debris
    const bits = Array.from({ length: calm ? 0 : 36 }, (_, i) => {
      const b = box(0.06 + rnd() * 0.14, 0.05, 0.05 + rnd() * 0.12, i % 3 ? post : glass); b.visible = false; scene.add(b);
      return { b, v: [0, 0, 0], a: rnd() * 6 };
    });
    function scatter(away) { bits.forEach(p => { p.b.visible = true; p.b.position.set(0, 0.5 + rnd(), (rnd() - 0.5) * 1.8); p.v = [away * rnd() * 5 + (rnd() - 0.5) * 3, 1 + rnd() * 4, (rnd() - 0.5) * 7]; }); }
    function moveBits(dt) {
      bits.forEach(p => {
        if (!p.b.visible || p.b.position.y <= 0.031) return;
        p.v[1] -= 9.8 * dt; p.b.position.x += p.v[0] * dt; p.b.position.z += p.v[2] * dt;
        p.b.position.y = Math.max(0.03, p.b.position.y + p.v[1] * dt); p.b.rotation.x += p.a * dt; p.b.rotation.z += p.a * dt;
      });
    }

    // ---- playing a run
    let spec = null, clock = null, done = null, tick = null, struck = false, foamNow = 0, lastX = [0, 0], shake = 0;
    const cam = { x: -3.5, span: 15 }, want = { x: -3.5, span: 15 };
    let other = null;

    function pose(s, t) {
      const m = motion(s, t);
      taxi.g.position.x = m.x1; taxi.roll(m.x1 - lastX[0]);
      const soft = s.kind === "bounce", pair = s.kind === "pair";
      const c = soft ? 0 : (s.springy ? m.squash : m.peak) * (pair ? 0.5 : 1);
      taxi.fold(c);
      const mid = t > 0 && t < s.dt ? Math.sin(Math.PI * t / s.dt) : 0;
      taxi.lean(mid * 0.55 * Math.sign(s.v1 - s.u1)); taxi.hurt(!!s.hurt && t > s.dt * 0.4);
      if (soft) { foamNow = t > 0 && t < s.dt ? Math.max(0, m.x1) : Math.min(foamNow, Math.max(foamNow * 0.94, m.x1)); foam.scale.x = Math.max(0.2, (1.8 - foamNow) / 1.8); foam.position.x = 1.8 - 1.8 * foam.scale.x; }
      if (pair) { other.g.position.x = m.x2; other.roll(lastX[1] - m.x2); other.fold(c); other.lean(mid * 0.5); }
      lastX = [m.x1, m.x2];
      const has = s.drone != null; drone.visible = ring.visible = has;
      if (has) {
        const from = s.watch === 2 ? motion(s, 0).x2 + 2.4 : -1; // hover over the body it must follow
        const start = motion(s, s.dt), x0 = s.watch === 2 ? start.x2 + 2.4 : start.x1 - 1;
        const x = t <= 0 ? from : t < s.dt ? from + (x0 - from) * t / s.dt : x0 + s.drone * (t - s.dt);
        drone.position.set(x, 5.1 + Math.sin(performance.now() / 300) * 0.05, 0); ring.position.set(x, 0.03, 0);
        drone.rotation.z = t > s.dt ? -s.drone * 0.02 : 0;
      }
      return m;
    }

    const API = {
      // Park everything for a mission before the test.
      setup(s) {
        spec = s; clock = null; struck = false; foamNow = 0; lastX = [0, 0]; bits.forEach(p => { p.b.visible = false; });
        const pair = s.kind === "pair";
        wall.visible = s.kind === "wall"; foam.visible = foamWall.visible = s.kind === "bounce"; foam.scale.x = 1; foam.position.x = 0;
        car.g.visible = pair && s.other === "car"; bakkie.g.visible = pair && s.other === "bakkie"; other = s.other === "bakkie" ? bakkie : car;
        board.visible = !pair; board.position.set(-4.4, 0, -4.6); boardTex.redraw(s.boardLabel || "", "–", s.boardUnit || "");
        taxi.fold(0); taxi.lean(0); taxi.hurt(false); taxi.show(null); other.fold(0); other.lean(0);
        taxi.g.position.x = pair ? -4.2 : -3.6; other.g.position.x = s.other === "bakkie" ? 4.2 : 0.6;
        drone.visible = ring.visible = s.drone != null; const dx = other.g.position.x + 1.9; drone.position.set(dx, 5.1, 0); ring.position.set(dx, 0.03, 0); drone.rotation.z = 0;
        arrow.position.x = pair ? -1.6 : -5.6;
        want.x = pair ? (s.other === "bakkie" ? 0 : -2) : -2.6; want.span = pair ? (s.other === "bakkie" ? 19.5 : 15.5) : 12.5;
      },
      // Tint the part of the nose that will fold.
      zone(on) { taxi.show(on); },
      play(s, onTick, onDone) { spec = s; struck = false; foamNow = 0; clock = -Math.min(1.5, 22 / Math.max(s.v1, 4)); lastX = [motion(s, clock).x1, motion(s, clock).x2]; tick = onTick; done = onDone; taxi.show(null); },
      board(label, big, unit, tone) { boardTex.redraw(label, big, unit, tone); },
      busy: () => clock != null
    };

    function advance(ms) {
      const s = spec, real = Math.min(ms, 50) / 1000;
      // The contact lasts about 0,1 s, so stretch it to about 1,5 s on screen.
      const slow = clock > -0.01 && clock < s.dt * 1.1;
      const dt = slow ? real * Math.min(1, s.dt / 1.5) : real * (clock > 0 ? 0.8 : 1);
      clock += dt;
      if (!struck && clock >= 0) { struck = true; if (s.kind !== "bounce") scatter(s.kind === "pair" ? 1 : -1); shake = calm ? 0 : 0.25; if (API.onHit) API.onHit(s); }
      moveBits(dt);
      const m = pose(s, clock), end = s.dt + (s.kind === "wall" ? 1.1 : s.kind === "bounce" ? 1.7 : s.watch === 2 ? 1 : 1.9);
      const after = Math.max(0, clock - s.dt);
      if (s.kind === "pair") { want.x = clock < 0 ? Math.max(m.x1 * 0.5, -6) : s.watch === 2 ? (m.x1 + m.x2) / 2 : m.x1 + (s.drone - s.u1) * after / 2; want.span = 15 + Math.min(16, Math.abs(s.drone - s.u2) * after) + (s.watch === 2 ? (m.x2 - m.x1) * 0.8 : 0); }
      else { want.x = clock < 0 ? Math.max(m.x1 * 0.4 - 1.6, -7) : -2.2 + Math.min(0, m.x1) * 0.6; want.span = clock < 0 ? 14 : 11; }
      if (tick) tick(clock, m, slow);
      if (clock >= end) { clock = null; const f = done; done = null; if (f) f(); }
    }

    let last = 0;
    function frame(now) {
      requestAnimationFrame(frame);
      const ms = now - last; last = now;
      if (clock != null) advance(ms);
      if (!host.clientWidth || !host.clientHeight) return;
      const k = 1 - Math.pow(0.002, Math.min(ms, 60) / 1000);
      cam.x += (want.x - cam.x) * k; cam.span += (want.span - cam.span) * k; shake *= 0.9;
      blades.forEach(b => { b.rotation.y += 0.7; });
      const half = Math.tan(camera.fov * Math.PI / 360), dist = Math.max(cam.span / (2 * half * camera.aspect), 11);
      camera.position.set(cam.x + dist * 0.16 + (Math.random() - 0.5) * shake, 2.3 + dist * 0.17 + (Math.random() - 0.5) * shake, dist);
      camera.lookAt(cam.x, 1.3 + dist * 0.07, 0);
      skyline.position.x = cam.x * 0.8;
      sun.position.set(cam.x - 9, 17, 13); sun.target.position.set(cam.x, 0, 0);
      renderer.render(scene, camera);
    }
    const fit = () => { const w = host.clientWidth, h = host.clientHeight; if (!w || !h) return; renderer.setSize(w, h, false); camera.aspect = w / h; camera.updateProjectionMatrix(); };
    const watcher = new ResizeObserver(fit); watcher.observe(host); fit();
    requestAnimationFrame(frame);
    return API;
  }
  root.createView = createView;
})(this);
