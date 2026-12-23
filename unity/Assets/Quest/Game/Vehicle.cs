using System.Collections.Generic;
using UnityEngine;

namespace Quest
{
    /// <summary>A vehicle whose nose folds in a crash. Its contact face is at its own x = 0.</summary>
    public class Vehicle
    {
        const float Nose = (float)Crash.Nose, SolidEngine = 0.12f;

        public readonly Transform Root;
        readonly Transform cabin, nose, noseTrim;
        readonly SkinnedMeshRenderer noseSkin;
        readonly Renderer noseRenderer;
        readonly List<Transform> wheels = new List<Transform>(), dummies = new List<Transform>();
        readonly float length;
        float lastX, turned;

        public Vehicle(string model, float length, Transform parent)
        {
            this.length = length;
            var m = new Model(model, parent);
            Root = m.Root;
            nose = m["Nose"]; noseTrim = m["NoseTrim"];
            noseRenderer = nose.GetComponentInChildren<Renderer>();
            noseSkin = noseRenderer as SkinnedMeshRenderer;
            wheels.AddRange(m.StartingWith("Wheel_"));
            dummies.AddRange(m.StartingWith("Dummy_"));
            cabin = new GameObject("Cabin").transform;
            cabin.SetParent(Root, false);
            foreach (var part in m.All) if (part != nose && part != noseTrim) part.SetParent(cabin, true);
        }

        public bool Visible { set => Root.gameObject.SetActive(value); }
        public bool FacesLeft { set => Root.localRotation = Quaternion.Euler(0, value ? 180 : 0, 0); }

        /// <summary>Puts the vehicle somewhere without rolling its wheels.</summary>
        public void Park(float x)
        {
            Root.localPosition = new Vector3(x, 0, 0);
            lastX = x;
            Fold(0); Lean(0); Tint(null);
        }

        public void MoveTo(float x)
        {
            float forward = (x - lastX) * (Root.localRotation.y > 0.5f ? -1 : 1);
            lastX = x;
            Root.localPosition = new Vector3(x, 0, 0);
            turned = Mathf.Repeat(turned - forward / 0.36f * Mathf.Rad2Deg, 360);
            foreach (var w in wheels) w.localRotation = Quaternion.Euler(0, 0, turned);
        }

        /// <summary>Folds the nose by this many metres. Anything it can't absorb crushes the cabin.</summary>
        public void Fold(float metres)
        {
            float inNose = Mathf.Min(metres, Nose - SolidEngine), rest = Mathf.Max(0, metres - inNose);
            float squeeze = 1 - rest / (length - Nose);
            cabin.localScale = new Vector3(squeeze, 1, 1);
            cabin.localPosition = new Vector3(-length * (1 - squeeze), 0, 0);
            nose.localPosition = new Vector3(-Nose - rest, nose.localPosition.y, 0);
            nose.localScale = new Vector3((Nose - inNose) / Nose, 1 + inNose * 0.06f, 1);
            noseTrim.localPosition = new Vector3(NoseTrimX - metres, noseTrim.localPosition.y, noseTrim.localPosition.z);
            if (noseSkin && noseSkin.sharedMesh.blendShapeCount > 0) noseSkin.SetBlendShapeWeight(0, Mathf.Clamp01(inNose / 0.6f) * 100);
        }
        float? trimX;
        float NoseTrimX => (trimX ?? (trimX = noseTrim.localPosition.x)).Value;

        /// <summary>Tips the dummies forward, in radians.</summary>
        public void Lean(float angle)
        {
            foreach (var d in dummies) d.localRotation = Quaternion.Euler(0, 0, -angle * Mathf.Rad2Deg);
        }

        public void Tint(Color? colour) => Paints.Tint(noseRenderer, colour);
    }
}
