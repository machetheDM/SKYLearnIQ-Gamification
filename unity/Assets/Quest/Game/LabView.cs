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
        class Words { public TextMesh Mesh; public Material Ink; public Transform Card; public string Key; }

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
            foreach (var w in words.Values) Destroy(w.Ink);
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

        /// <summary>The control worked by the apparatus at a point of the view (0 to 1 from the bottom left), or null.</summary>
        public string Find(Vector2 at)
        {
            if (scene == null) return null;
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
            var turn = Quaternion.Euler(Mathf.Clamp((float)look[5] + pitch, 2, 80), -(float)look[4] + yaw, 0);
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
                w.Mesh.text = s.Text;
                w.Mesh.characterSize = (float)s.Size * 10 / 64;
                w.Ink.SetColor("_Color", Tone(s.Colour));
                if (w.Card)
                {
                    t.rotation = Quaternion.identity;
                    var size = w.Mesh.GetComponent<MeshRenderer>().bounds.size;
                    w.Card.localScale = new Vector3(size.x + (float)s.Size * 0.6f, size.y + (float)s.Size * 0.25f, 1);
                }
            }
            if (s.Floats) t.rotation = cam.transform.rotation;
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
            if (f == font) foreach (var w in words.Values) w.Ink.mainTexture = font.material.mainTexture;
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
