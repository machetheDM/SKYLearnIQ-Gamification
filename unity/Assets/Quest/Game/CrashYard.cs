using System;
using UnityEngine;
using UnityEngine.Rendering;
using Random = UnityEngine.Random;

namespace Quest
{
    /// <summary>The 3D test yard. It shows what Playback works out and decides nothing itself.</summary>
    public class CrashYard : MonoBehaviour
    {
        static readonly Color Good = new Color32(0x4A, 0xDE, 0x80, 255), Bad = new Color32(0xFF, 0x8A, 0x80, 255);
        static readonly Color ZoneOk = new Color32(0xFF, 0xD2, 0x1F, 255), ZoneBad = new Color32(0xE0, 0x34, 0x2B, 255);
        static readonly Color Calm = new Color32(0xFF, 0xB0, 0x1F, 255);

        public event Action<Playback> Frame, Hit, Finished;
        public bool Busy => play != null && play.Running;

        Playback play;
        Vehicle taxi, hatch, bakkie, other;
        Model yard, drone;
        Transform foam, wall, foamBack, board, arrow, ring, city, sun;
        TextMesh boardLabel, boardValue, boardUnit;
        Material dummySkin;
        Camera cam;
        float camX = -2.6f, camSpan = 12.5f, shake;
        Rect view = new Rect(0, 0, 1, 1);

        class Bit { public Transform T; public Vector3 Speed; public float Spin; }
        Bit[] bits;

        void Awake()
        {
            Paints.Clear();
            QualitySettings.shadows = ShadowQuality.All;
            QualitySettings.shadowDistance = 60;
            QualitySettings.shadowCascades = 1;
            QualitySettings.antiAliasing = 2;

            RenderSettings.skybox = new Material(Resources.Load<Shader>("Quest/Shaders/Sky"));
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.62f, 0.7f, 0.8f);
            RenderSettings.ambientEquatorColor = new Color(0.55f, 0.55f, 0.56f);
            RenderSettings.ambientGroundColor = new Color(0.42f, 0.33f, 0.27f);
            RenderSettings.fog = false;

            var light = new GameObject("Sun").AddComponent<Light>();
            sun = light.transform;
            sun.SetParent(transform, false);
            sun.rotation = Quaternion.LookRotation(new Vector3(9, -17, 13));
            light.type = LightType.Directional;
            light.color = new Color(1, 0.95f, 0.86f);
            light.intensity = 1.15f;
            light.shadows = LightShadows.Soft;
            light.shadowStrength = 0.75f;

            cam = new GameObject("Camera").AddComponent<Camera>();
            cam.transform.SetParent(transform, false);
            cam.gameObject.AddComponent<AudioListener>();
            cam.fieldOfView = 38;
            cam.nearClipPlane = 0.3f;
            cam.farClipPlane = 300;
            cam.clearFlags = CameraClearFlags.Skybox;

            yard = new Model("Yard", transform);
            wall = yard["Wall"]; foam = yard["Foam"]; foamBack = yard["FoamBack"]; board = yard["Board"];
            arrow = yard["Arrow"]; ring = yard["Ring"]; city = yard["City"];
            foreach (var still in new[] { "City", "Ground", "Ring", "Arrow" })
                yard[still].GetComponentInChildren<Renderer>().shadowCastingMode = ShadowCastingMode.Off;

            taxi = new Vehicle("Taxi", 5.2f, transform);
            hatch = new Vehicle("Hatch", 3.8f, transform) { FacesLeft = true };
            bakkie = new Vehicle("Bakkie", 5, transform) { FacesLeft = true };
            other = hatch;
            drone = new Model("Drone", transform);
            drone["Beam"].GetComponentInChildren<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
            dummySkin = Paints.Get("Dummy_FFB01F");
            MakeBoard();
            MakeBits();
        }

        // ---- set up and play ------------------------------------------------
        /// <summary>Parks everything for the next test.</summary>
        public void Setup(Crash crash, string label)
        {
            play = new Playback(crash);
            bool pair = play.Pair;
            wall.gameObject.SetActive(crash.Kind == CrashKind.Wall);
            foam.gameObject.SetActive(crash.Kind == CrashKind.Bounce);
            foamBack.gameObject.SetActive(crash.Kind == CrashKind.Bounce);
            board.gameObject.SetActive(!pair);
            hatch.Visible = pair && !crash.OtherIsBakkie;
            bakkie.Visible = pair && crash.OtherIsBakkie;
            other = crash.OtherIsBakkie ? bakkie : hatch;
            taxi.Park((float)play.Motion.X1);
            other.Park((float)play.Motion.X2);
            foam.localScale = Vector3.one;
            dummySkin.color = Calm;
            drone.Root.gameObject.SetActive(crash.Drone != null);
            ring.gameObject.SetActive(crash.Drone != null);
            PlaceDrone(0);
            foreach (var b in bits) b.T.gameObject.SetActive(false);
            board.localPosition = new Vector3(-4.4f, 0, 0);
            arrow.localPosition = new Vector3(pair ? -1.6f : -5.6f, 0, 0);
            Board(label, "–", crash.BoardUnit, Color.white);
        }

        public void Play(Crash crash)
        {
            play = new Playback(crash);
            play.Start();
            taxi.Park((float)play.Motion.X1);
            other.Park((float)play.Motion.X2);
        }

        /// <summary>Colours the part of the nose that will fold, or clears it with null.</summary>
        public void ShowZone(bool? fits) => taxi.Tint(fits == null ? (Color?)null : fits.Value ? ZoneOk : ZoneBad);

        public void ShowResult(string label, Crash crash, bool ok) => Board(label, crash.BoardValue, crash.BoardUnit, ok ? Good : Bad);

        /// <summary>The part of the screen the panel leaves free, from 0 to 1.</summary>
        public void SetView(Rect area) => view = area;

        // ---- every frame ----------------------------------------------------
        void Update()
        {
            float dt = Mathf.Min(Time.deltaTime, 0.05f);
            if (Busy)
            {
                play.Step(dt);
                Pose();
                if (play.JustHit)
                {
                    if (play.Crash.Kind != CrashKind.Bounce) Scatter(play.Pair ? 1 : -1);
                    shake = 0.25f;
                    Hit?.Invoke(play);
                }
                Frame?.Invoke(play);
            }
            MoveBits(play != null && play.Slow ? dt * 0.1f : dt);
            foreach (var blade in drone.StartingWith("Blade_")) blade.Rotate(0, 1900 * dt, 0, Space.World);
            Aim(dt);
            if (play != null && !play.Running && play.Clock > 0) { var done = play; play = null; Finished?.Invoke(done); }
        }

        void Pose()
        {
            var c = play.Crash;
            taxi.MoveTo((float)play.Motion.X1);
            taxi.Fold((float)play.Fold);
            taxi.Lean((float)play.Lean);
            if (c.Hurt && play.Clock > c.ContactTime * 0.4) dummySkin.color = ZoneBad;
            if (play.Pair)
            {
                other.MoveTo((float)play.Motion.X2);
                other.Fold((float)play.Fold);
                other.Lean((float)play.OtherLean);
            }
            foam.localScale = new Vector3(Mathf.Max(0.2f, (1.8f - (float)play.Foam) / 1.8f), 1, 1);
            PlaceDrone(c.Drone is double v && play.Clock > c.ContactTime ? (float)v : 0);
        }

        void PlaceDrone(float speed)
        {
            float x = (float)play.DroneX;
            drone.Root.localPosition = new Vector3(x, 5.1f + Mathf.Sin(Time.time * 3.3f) * 0.05f, 0);
            drone.Root.localRotation = Quaternion.Euler(0, 0, -speed * 1.15f);
            ring.localPosition = new Vector3(x, 0.03f, 0);
        }

        void Aim(float dt)
        {
            if (play != null)
            {
                float k = 1 - Mathf.Pow(0.002f, dt);
                camX = Mathf.Lerp(camX, (float)play.CameraX, k);
                camSpan = Mathf.Lerp(camSpan, (float)play.CameraSpan, k);
            }
            shake *= Mathf.Pow(0.9f, dt * 60);
            cam.rect = view;
            float half = Mathf.Tan(cam.fieldOfView * Mathf.Deg2Rad / 2), far = Mathf.Max(camSpan / (2 * half * cam.aspect), 11);
            cam.transform.localPosition = new Vector3(camX + far * 0.16f + (Random.value - 0.5f) * shake, 2.3f + far * 0.17f + (Random.value - 0.5f) * shake, -far);
            cam.transform.LookAt(transform.TransformPoint(new Vector3(camX, 1.3f + far * 0.07f, 0)));
            city.localPosition = new Vector3(camX * 0.8f, 0, 0);
        }

        // ---- scoreboard -----------------------------------------------------
        void MakeBoard()
        {
            var font = Resources.Load<Font>("Quest/Fonts/BarlowCondensed-Bold");
            var ink = new Material(Resources.Load<Shader>("Quest/Shaders/BoardText"));
            TextMesh Line(float y, float height)
            {
                var t = new GameObject("Text").AddComponent<TextMesh>();
                t.transform.SetParent(board, false);
                t.transform.position = board.position + new Vector3(0, y, 4.48f);
                t.font = font;
                t.fontSize = 96;
                t.characterSize = height * 10 / 96;
                t.anchor = TextAnchor.MiddleCenter;
                t.alignment = TextAlignment.Center;
                t.GetComponent<MeshRenderer>().sharedMaterial = ink;
                return t;
            }
            boardLabel = Line(4.98f, 0.34f); boardValue = Line(4.36f, 0.86f); boardUnit = Line(3.74f, 0.32f);
            boardLabel.color = boardUnit.color = new Color32(0xB9, 0xCD, 0xF5, 255);
            // Unity makes the letters' texture as they are needed, and may replace it.
            void Refresh(Font f) { if (f == font && ink) ink.mainTexture = font.material.mainTexture; }
            Font.textureRebuilt += Refresh;
            stopText = () => Font.textureRebuilt -= Refresh;
            Refresh(font);
        }
        Action stopText;
        void OnDestroy() => stopText?.Invoke();

        void Board(string label, string value, string unit, Color tone)
        {
            boardLabel.text = label; boardValue.text = value; boardUnit.text = unit;
            boardValue.color = tone;
        }

        // ---- broken bits ----------------------------------------------------
        void MakeBits()
        {
            var sample = yard["Bit"];
            bits = new Bit[28];
            for (int i = 0; i < bits.Length; i++)
            {
                var t = Instantiate(sample.gameObject, transform).transform;
                t.localScale = new Vector3(Random.Range(0.06f, 0.2f), 0.05f, Random.Range(0.05f, 0.17f));
                t.GetComponentInChildren<Renderer>().sharedMaterial = Paints.Get(i % 3 == 0 ? "Glass_23394F" : "Metal_C9CED6");
                bits[i] = new Bit { T = t };
            }
            sample.gameObject.SetActive(false);
        }

        void Scatter(int away)
        {
            foreach (var b in bits)
            {
                b.T.gameObject.SetActive(true);
                b.T.localPosition = new Vector3(0, Random.Range(0.5f, 1.5f), Random.Range(-0.9f, 0.9f));
                b.Speed = new Vector3(away * Random.value * 5 + Random.Range(-1.5f, 1.5f), Random.Range(1f, 5f), Random.Range(-3.5f, 3.5f));
                b.Spin = Random.value * 340;
            }
        }

        void MoveBits(float dt)
        {
            foreach (var b in bits)
            {
                var p = b.T.localPosition;
                if (!b.T.gameObject.activeSelf || p.y <= 0.031f) continue;
                b.Speed.y -= 9.8f * dt;
                p += b.Speed * dt;
                p.y = Mathf.Max(0.03f, p.y);
                b.T.localPosition = p;
                b.T.Rotate(b.Spin * dt, 0, b.Spin * dt);
            }
        }
    }
}
