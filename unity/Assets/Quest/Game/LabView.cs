using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Quest
{
    /// <summary>Draws a lab scene. It decides nothing: positions, colours and liquids all come from Core/Lab.</summary>
    public class LabView : MonoBehaviour
    {
        class Thing { public Model Model; public Dictionary<string, Joint> Joints = new Dictionary<string, Joint>(); }
        class Joint { public Transform T; public Vector3 Home; public Renderer[] Skins; public string Colour; public double Glow = -1; }
        class Surface { public GameObject Object; public Mesh Mesh; public Material Paint; public int Version = -1; public string Look; public bool Bright; }
        class Words { public TextMesh Mesh; public Material Ink; public Transform Card, Maths; public string Key; public List<UnityEngine.Object> Own = new List<UnityEngine.Object>(); }

        Camera cam;
        Transform stage;
        Font font;
        Mesh dots;
        Material card;
        Lab.Scene scene;
        readonly Dictionary<Lab.Prop, Thing> things = new Dictionary<Lab.Prop, Thing>();
        readonly Dictionary<Lab.Shape, Surface> surfaces = new Dictionary<Lab.Shape, Surface>();
        readonly Dictionary<Lab.Sign, Words> words = new Dictionary<Lab.Sign, Words>();
        readonly List<Vector3> corners = new List<Vector3>(), uvs = new List<Vector3>();
        readonly List<Color> tones = new List<Color>();
        readonly List<int> triangles = new List<int>();
        double[] look;
        float yaw, pitch, zoom = 1;

        void Awake()
        {
            Paints.Clear();
            QualitySettings.shadows = ShadowQuality.All;
            QualitySettings.shadowDistance = 45;
            QualitySettings.shadowCascades = 1;
            QualitySettings.antiAliasing = 2;
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.72f, 0.75f, 0.79f);
            RenderSettings.ambientEquatorColor = new Color(0.62f, 0.62f, 0.63f);
            RenderSettings.ambientGroundColor = new Color(0.5f, 0.47f, 0.43f);
            RenderSettings.fog = false;

            var sun = new GameObject("Sun").AddComponent<Light>();
            sun.transform.SetParent(transform, false);
            sun.transform.rotation = Quaternion.LookRotation(new Vector3(6, -13, 9));
            sun.type = LightType.Directional;
            sun.color = new Color(1, 0.96f, 0.89f);
            sun.intensity = 0.95f;
            sun.shadows = LightShadows.Soft;
            sun.shadowStrength = 0.6f;

            cam = new GameObject("Camera").AddComponent<Camera>();
            cam.transform.SetParent(transform, false);
            cam.gameObject.AddComponent<AudioListener>();
            cam.fieldOfView = 32;
            cam.nearClipPlane = 0.1f;
            cam.farClipPlane = 400;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color32(0xDC, 0xEA, 0xF4, 255);

            font = Resources.Load<Font>("Quest/Fonts/Barlow-Bold");
            card = Paints.Sheet(new Color(1, 1, 1, 0.88f), true);
            card.SetFloat("_ZTest", (float)CompareFunction.Always);
            card.renderQueue = 3500;
            Font.textureRebuilt += NewLetters;

            dots = new Mesh { name = "Dots" };
            dots.MarkDynamic();
            var specks = new GameObject("Dots");
            specks.transform.SetParent(transform, false);
            specks.AddComponent<MeshFilter>().sharedMesh = dots;
            var r = specks.AddComponent<MeshRenderer>();
            r.sharedMaterial = new Material(Resources.Load<Shader>("Quest/Shaders/Dot"));
            r.shadowCastingMode = ShadowCastingMode.Off;
        }

        void OnDestroy() => Font.textureRebuilt -= NewLetters;

        public void SetView(Rect area) => cam.rect = area;

        /// <summary>Clears the bench and gets ready to draw another scene, or none.</summary>
        public void Open(Lab.Scene next)
        {
            if (stage) Destroy(stage.gameObject);
            foreach (var s in surfaces.Values) { Destroy(s.Mesh); Destroy(s.Paint); }
            foreach (var w in words.Values) { Destroy(w.Ink); foreach (var o in w.Own) Destroy(o); }
            things.Clear(); surfaces.Clear(); words.Clear(); dots.Clear();
            scene = next; look = null; yaw = pitch = 0; zoom = 1;
            stage = new GameObject("Stage").transform;
            stage.SetParent(transform, false);
            if (scene != null && scene.Room != "") NoShadow(new Model(scene.Room, stage, true));
        }

        static void NoShadow(Model room)
        {
            foreach (var part in room.All) foreach (var r in part.GetComponentsInChildren<Renderer>()) r.shadowCastingMode = ShadowCastingMode.Off;
        }

        // ---- the learner's own view
        public void Turn(float dx, float dy)
        {
            yaw = Mathf.Clamp(yaw + dx * 0.35f, -75, 75);
            pitch = Mathf.Clamp(pitch + dy * 0.3f, -20, 60);
        }
        public void Zoom(float by) => zoom = Mathf.Clamp(zoom * by, 0.35f, 1.8f);

        // ---- grips and tapping in a mathematical scene. The lab's own code decides what a finger touches.
        (Lab.V3 eye, Lab.V3 way) Ray(Vector2 at) { var r = cam.ViewportPointToRay(at); return (new Lab.V3(r.origin.x, r.origin.y, r.origin.z), new Lab.V3(r.direction.x, r.direction.y, r.direction.z)); }
        /// <summary>"drag grip", "tap control" or "". Points is how far beside it a finger may be.</summary>
        public string Pick(Vector2 at, float points)
        {
            if (scene == null) return "";
            var (eye, way) = Ray(at); return scene.Pick(eye, way, points * 2 * Math.Tan(16 * Math.PI / 180) / Math.Max(1, scene.ScreenHigh));
        }
        public void Drag(string id, Vector2 at) { if (scene == null) return; var (eye, way) = Ray(at); scene.Drag(id, eye, way); }
        public bool Turned => Mathf.Abs(yaw) + Mathf.Abs(pitch) > 2 || Mathf.Abs(zoom - 1) > 0.05f;
        public void Straighten() { yaw = pitch = 0; zoom = 1; }

        /// <summary>The control worked by the apparatus at a point of the view (0 to 1 from the bottom left), or null.</summary>
        public string Find(Vector2 at)
        {
            if (scene == null) return null;
            string touched = Pick(at, 24); if (touched.StartsWith("tap ")) return touched.Substring(4);
            var ray = cam.ViewportPointToRay(at);
            string found = null; float nearest = float.MaxValue;
            foreach (var t in things)
            {
                if (t.Key.Tap == "" || !t.Key.Visible) continue;
                foreach (var part in t.Value.Model.All)
                    foreach (var r in part.GetComponentsInChildren<Renderer>())
                    {
                        var box = r.bounds; box.Expand(0.12f);      // a little larger, for fingers
                        if (box.IntersectRay(ray, out float far) && far < nearest) { nearest = far; found = t.Key.Tap; }
                    }
            }
            return found;
        }

        // ---- every frame
        static Vector3 V(Lab.V3 v) => new Vector3((float)v.X, (float)v.Y, (float)v.Z);
        static Color Tone(string hex, double alpha = 1)
        {
            ColorUtility.TryParseHtmlString("#" + hex, out var c);
            c.a = (float)alpha;
            return c;
        }

        public void Draw(float dt)
        {
            if (scene == null) return;
            foreach (var p in scene.Props) Place(p);
            foreach (var s in scene.Shapes) Place(s);
            Aim(dt);
            foreach (var s in scene.Signs) Place(s);
            DrawDots();
        }

        Transform Holder(Lab.Prop p) => p == null ? stage : things[p].Model.Root;

        void Place(Lab.Prop p)
        {
            if (!things.TryGetValue(p, out var t)) things[p] = t = new Thing { Model = new Model(p.Model.Name, stage, true) };
            var root = t.Model.Root;
            if (root.gameObject.activeSelf != p.Visible) root.gameObject.SetActive(p.Visible);
            if (!p.Visible) return;
            root.localPosition = V(p.At);
            root.localRotation = Quaternion.Euler(V(p.Turn));
            root.localScale = Vector3.one * (float)p.Scale;
            foreach (var x in p.Parts)
            {
                if (!t.Joints.TryGetValue(x.Key, out var j))
                {
                    var part = t.Model[x.Key];
                    t.Joints[x.Key] = j = new Joint { T = part, Home = part.localPosition, Skins = part.GetComponentsInChildren<Renderer>() };
                }
                var q = x.Value;
                j.T.localPosition = j.Home + V(q.Move);
                j.T.localRotation = Quaternion.Euler(V(q.Turn));
                j.T.localScale = V(q.Scale);
                if (j.T.gameObject.activeSelf != q.Visible) j.T.gameObject.SetActive(q.Visible);
                if (j.Colour == q.Colour && Math.Abs(j.Glow - q.Glow) < 0.004) continue;
                j.Colour = q.Colour; j.Glow = q.Glow;
                foreach (var r in j.Skins) Paints.Tint(r, q.Colour == null ? (Color?)null : Tone(q.Colour), (float)q.Glow);
            }
        }

        void Place(Lab.Shape s)
        {
            bool on = s.Visible && (s.Parent == null || s.Parent.Visible);
            if (!surfaces.TryGetValue(s, out var f))
            {
                if (!on) return;
                f = new Surface { Object = new GameObject(s.Id), Mesh = new Mesh { name = s.Id }, Bright = s.Bright, Paint = Paints.Sheet(Color.white, s.Bright) };
                f.Mesh.MarkDynamic();
                f.Object.transform.SetParent(Holder(s.Parent), false);
                f.Object.AddComponent<MeshFilter>().sharedMesh = f.Mesh;
                f.Object.AddComponent<MeshRenderer>().sharedMaterial = f.Paint;
                surfaces[s] = f;
            }
            if (f.Object.activeSelf != on) f.Object.SetActive(on);
            if (!on) return;
            if (f.Bright != s.Bright)
            {
                f.Bright = s.Bright; f.Look = null;
                Destroy(f.Paint);
                f.Object.GetComponent<MeshRenderer>().sharedMaterial = f.Paint = Paints.Sheet(Color.white, s.Bright);
            }
            string look = s.Colour + s.Alpha.ToString("0.00");
            if (f.Look != look)
            {
                f.Look = look;
                Paints.Repaint(f.Paint, Tone(s.Colour, s.Alpha));
                f.Object.GetComponent<MeshRenderer>().shadowCastingMode = s.Alpha < 0.995 || s.Bright ? ShadowCastingMode.Off : ShadowCastingMode.On;
            }
            if (f.Version != s.Version)
            {
                f.Version = s.Version;
                var points = new Vector3[s.Points.Length / 3];
                for (int i = 0; i < points.Length; i++) points[i] = new Vector3((float)s.Points[i * 3], (float)s.Points[i * 3 + 1], (float)s.Points[i * 3 + 2]);
                f.Mesh.Clear();
                f.Mesh.vertices = points;
                f.Mesh.triangles = s.Triangles;
                f.Mesh.RecalculateNormals();
                f.Mesh.RecalculateBounds();
            }
            var t = f.Object.transform;
            t.localPosition = V(s.At); t.localRotation = Quaternion.Euler(V(s.Turn)); t.localScale = V(s.Scale);
        }

        void Aim(float dt)
        {
            var want = new[] { scene.Target.X, scene.Target.Y, scene.Target.Z, scene.Distance, scene.Yaw, scene.Pitch };
            if (look == null) look = want;
            double k = 1 - Math.Exp(-4 * dt);
            for (int i = 0; i < 6; i++) look[i] += (want[i] - look[i]) * k;
            // An upright phone sees less to the sides, so step back.
            float far = (float)look[3] * zoom * Mathf.Max(1, 1.25f / Mathf.Max(0.1f, cam.aspect));
            var turn = Quaternion.Euler(Mathf.Clamp((float)look[5] + pitch, (float)scene.LowPitch, (float)scene.HighPitch), -(float)look[4] + yaw, 0);
            cam.transform.localRotation = turn;
            cam.transform.localPosition = new Vector3((float)look[0], (float)look[1], (float)look[2]) - turn * Vector3.forward * far;
        }

        void Place(Lab.Sign s)
        {
            bool on = s.Visible && s.Text != "" && (s.Parent == null || s.Parent.Visible);
            if (!words.TryGetValue(s, out var w))
            {
                if (!on) return;
                w = new Words { Mesh = new GameObject(s.Id).AddComponent<TextMesh>(), Ink = new Material(Resources.Load<Shader>("Quest/Shaders/BoardText")) };
                var m = w.Mesh;
                m.transform.SetParent(Holder(s.Parent), false);
                m.font = font; m.fontSize = 64; m.anchor = TextAnchor.MiddleCenter; m.alignment = TextAlignment.Center;
                m.GetComponent<MeshRenderer>().sharedMaterial = w.Ink;
                w.Ink.mainTexture = font.material.mainTexture;
                if (s.Floats)
                {
                    w.Ink.SetFloat("_ZTest", (float)CompareFunction.Always);
                    w.Ink.renderQueue = 3501;
                    var quad = new GameObject("Card");
                    quad.AddComponent<MeshFilter>().sharedMesh = Square();
                    quad.AddComponent<MeshRenderer>().sharedMaterial = card;
                    quad.transform.SetParent(m.transform, false);
                    w.Card = quad.transform;
                }
                words[s] = w;
            }
            var t = w.Mesh.transform;
            if (t.gameObject.activeSelf != on) t.gameObject.SetActive(on);
            if (!on) return;
            t.localPosition = V(s.At);
            string key = s.Text + s.Colour + s.Size;
            if (w.Key != key)
            {
                w.Key = key;
                if (Lab.Notation.Has(s.Text)) { Mathematics(s, w); w.Mesh.text = ""; if (s.Floats) t.rotation = cam.transform.rotation; return; }
                if (w.Maths) { Destroy(w.Maths.gameObject); w.Maths = null; }
                w.Mesh.text = s.Text;
                w.Mesh.characterSize = (float)s.Size * 10 / 64;
                w.Ink.SetColor("_Color", Tone(s.Colour));
                if (w.Card) w.Card.gameObject.SetActive(s.Card);
                if (w.Card && s.Card)
                {
                    t.rotation = Quaternion.identity;
                    var size = w.Mesh.GetComponent<MeshRenderer>().bounds.size;
                    w.Card.localScale = new Vector3(size.x + (float)s.Size * 0.6f, size.y + (float)s.Size * 0.25f, 1);
                }
            }
            if (s.Floats) t.rotation = cam.transform.rotation;
        }

        /// <summary>A label with mathematics: the core says where every letter and line goes, in letter heights.</summary>
        void Mathematics(Lab.Sign s, Words w)
        {
            if (w.Maths) Destroy(w.Maths.gameObject);
            foreach (var o in w.Own) Destroy(o); w.Own.Clear();
            var b = Lab.Notation.Line(s.Text, true); float k = (float)s.Size, up = Mathf.Max((float)b.Up, 0.8f), down = Mathf.Max((float)b.Down, 0.22f), left = -(float)b.Width / 2, line = -(up - down) / 2;
            w.Maths = new GameObject("Mathematics").transform; w.Maths.SetParent(w.Mesh.transform, false); w.Maths.localScale = Vector3.one * k;
            float ascent = font.fontSize > 0 ? (float)font.ascent / font.fontSize : 1;
            Material Ink(string colour, int queue)
            { var m = new Material(w.Ink); m.SetColor("_Color", Tone(colour ?? s.Colour)); m.mainTexture = font.material.mainTexture; m.renderQueue = queue; w.Own.Add(m); return m; }
            foreach (var r in b.Runs)
            {
                var t = new GameObject(r.Text).AddComponent<TextMesh>(); t.transform.SetParent(w.Maths, false);
                t.font = font; t.fontSize = 64; t.characterSize = (float)r.Size * 10 / 64; t.anchor = TextAnchor.UpperLeft; t.text = r.Text; if (r.Italic) t.fontStyle = FontStyle.Italic;
                t.transform.localPosition = new Vector3(left + (float)r.X, line + (float)r.Y + ascent * (float)r.Size, 0); t.GetComponent<MeshRenderer>().sharedMaterial = Ink(r.Colour, 3501);
            }
            foreach (var l in b.Strokes)
            {
                var points = new List<Vector3>(); var tri = new List<int>();
                for (int i = 1; i < l.Points.Length; i++)
                {
                    Vector3 p = new Vector3(left + (float)l.Points[i - 1].x, line + (float)l.Points[i - 1].y), q = new Vector3(left + (float)l.Points[i].x, line + (float)l.Points[i].y), d = (q - p).normalized * (float)l.Thick * 0.62f, side = new Vector3(-d.y, d.x); int n = points.Count;
                    points.AddRange(new[] { p - d - side, p - d + side, q + d + side, q + d - side }); tri.AddRange(new[] { n, n + 1, n + 2, n, n + 2, n + 3 });
                }
                var mesh = new Mesh { name = "Lines" }; mesh.SetVertices(points); mesh.SetTriangles(tri, 0); mesh.RecalculateBounds(); w.Own.Add(mesh);
                var paint = Paints.Sheet(Tone(l.Colour ?? s.Colour), true); paint.SetFloat("_ZTest", (float)CompareFunction.Always); paint.renderQueue = 3502; w.Own.Add(paint);
                var o = new GameObject("Lines"); o.transform.SetParent(w.Maths, false); o.AddComponent<MeshFilter>().sharedMesh = mesh; o.AddComponent<MeshRenderer>().sharedMaterial = paint;
            }
            if (w.Card) { w.Card.gameObject.SetActive(s.Card); w.Card.localScale = new Vector3(((float)b.Width + 0.6f) * k, (up + down + 0.25f) * k, 1); }
        }

        static Mesh square;
        static Mesh Square()
        {
            if (square) return square;
            square = new Mesh { vertices = new[] { new Vector3(-0.5f, -0.5f), new Vector3(-0.5f, 0.5f), new Vector3(0.5f, 0.5f), new Vector3(0.5f, -0.5f) }, triangles = new[] { 0, 1, 2, 0, 2, 3 } };
            square.RecalculateBounds();
            return square;
        }

        void NewLetters(Font f)
        {
            if (f == font) foreach (var w in words.Values) { w.Ink.mainTexture = font.material.mainTexture; foreach (var o in w.Own) if (o is Material m && m.HasProperty("_MainTex") && m.shader == w.Ink.shader) m.mainTexture = font.material.mainTexture; }
        }

        void DrawDots()
        {
            corners.Clear(); uvs.Clear(); tones.Clear(); triangles.Clear();
            Vector3 right = cam.transform.right, up = cam.transform.up;
            foreach (var d in scene.AllDots)
            {
                int n = corners.Count;
                var at = V(d.At); float size = (float)(d.Size * (0.4 + 0.6 * d.Alpha));
                var tone = Tone(d.Colour).linear; tone.a = 0.9f;
                for (int i = 0; i < 4; i++)
                {
                    float x = i < 2 ? -1 : 1, y = i == 0 || i == 3 ? -1 : 1;
                    corners.Add(at + right * (x * size) + up * (y * size));
                    uvs.Add(new Vector3(x, y, d.Bright ? 1 : 0));
                    tones.Add(tone);
                }
                triangles.Add(n); triangles.Add(n + 1); triangles.Add(n + 2); triangles.Add(n); triangles.Add(n + 2); triangles.Add(n + 3);
            }
            dots.Clear();
            if (corners.Count == 0) return;
            dots.SetVertices(corners); dots.SetUVs(0, uvs); dots.SetColors(tones); dots.SetTriangles(triangles, 0);
            dots.RecalculateBounds();
        }
    }
}
