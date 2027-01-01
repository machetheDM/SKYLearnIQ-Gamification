using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UIElements;

namespace Quest
{
    /// <summary>
    /// The learner's progress in Mathematics, in a file on this device. Core/Lab/Maths/Mastery has the rules. When the device can't keep
    /// the file, everything still works for this visit, and Keeps is false so that the screens can say so.
    /// </summary>
    public class LabProgress
    {
        public Lab.Progress Now { get; private set; }
        public bool Keeps { get; private set; } = true;
        /// <summary>False when some older results could not be read. The file is copied before the first change.</summary>
        public bool Whole { get; private set; } = true;
        readonly string file, old;

        /// <summary>Each school grade has its own file. That of Grade 12 has no number, as it always had.</summary>
        public LabProgress(int grade)
        {
            Now = new Lab.Progress(grade); file = Path.Combine(Application.persistentDataPath, grade == 12 ? "maths-progress.txt" : $"maths-{grade}-progress.txt"); old = file + ".old";
            try { if (File.Exists(file)) Now = Lab.Progress.FromText(File.ReadAllText(file), grade); Whole = Now.ReadInFull; }
            catch (Exception x) { Failed(x); }
        }

        /// <summary>Keeps a Mathematics item that is finished. Other items are left out.</summary>
        public void Add(Lab.Experiment e)
        {
            if (Now.Add(e, DateTime.Today) != null) Keep();
        }

        /// <summary>Keeps all the problems of a mock paper that is handed in. A second call adds nothing.</summary>
        public void Add(Lab.MockPaper p) { if (p.Kept == 0 && p.AddTo(Now, DateTime.Today) > 0) Keep(); }

        void Keep()
        {
            try
            {
                if (!Whole && File.Exists(file)) File.Copy(file, old, true);
                // The new text is complete before it takes the place of the old one.
                string next = file + ".new"; File.WriteAllText(next, Now.ToText()); File.Copy(next, file, true); File.Delete(next);
                Whole = Keeps = true;
            }
            catch (Exception x) { Failed(x); }
        }

        public void Clear()
        {
            Now.Clear(); Whole = true;
            try { File.Delete(file); File.Delete(old); File.Delete(file + ".new"); } catch (Exception x) { Failed(x); }
        }

        void Failed(Exception x) { Keeps = false; Debug.LogWarning("The progress could not be kept: " + x.Message); }
    }

    /// <summary>The star of a topic: empty, half full with one good problem, or full. The words beside it say the same.</summary>
    public class StarMark : VisualElement
    {
        static readonly Vector2[] Points = Corners();
        readonly int good;
        readonly List<Vertex> corners = new List<Vertex>();
        readonly List<ushort> triangles = new List<ushort>();

        public StarMark(int good) { this.good = good; AddToClassList("star"); pickingMode = PickingMode.Ignore; generateVisualContent += Paint; }

        /// <summary>Ten corners from the top, to the left first, in a square of 1.</summary>
        static Vector2[] Corners()
        {
            var all = new Vector2[10];
            for (int i = 0; i < 10; i++) { float r = i % 2 == 0 ? 0.48f : 0.21f, a = i * Mathf.PI / 5; all[i] = new Vector2(0.5f - r * Mathf.Sin(a), 0.52f - r * Mathf.Cos(a)); }
            return all;
        }

        // One mesh, as in LabGraph. Triangles go clockwise.
        void Paint(MeshGenerationContext c)
        {
            var size = contentRect.size; if (!(size.x > 0)) return;
            corners.Clear(); triangles.Clear();
            Color full = new Color32(245, 158, 11, 255), edge = good > 0 ? new Color32(180, 83, 9, 255) : new Color32(71, 85, 105, 255);
            Vector2 middle = Vector2.Scale(new Vector2(0.5f, 0.52f), size); Vector2 At(int i) => Vector2.Scale(Points[i % 10], size);
            for (int i = 0; i < (good > 1 ? 10 : good > 0 ? 5 : 0); i++) Piece(full, middle, At(i + 1), At(i));      // the first five are the left half
            for (int i = 0; i < 10; i++)
            {
                Vector2 a = At(i), b = At(i + 1), d = (b - a).normalized * 0.75f, side = new Vector2(-d.y, d.x);
                Piece(edge, a - d - side, b + d - side, b + d + side); Piece(edge, a - d - side, b + d + side, a - d + side);
            }
            var mesh = c.Allocate(corners.Count, triangles.Count);
            mesh.SetAllVertices(corners.ToArray()); mesh.SetAllIndices(triangles.ToArray());
        }

        void Piece(Color tone, params Vector2[] three)
        {
            foreach (var p in three) { triangles.Add((ushort)corners.Count); corners.Add(new Vertex { position = new Vector3(p.x, p.y, Vertex.nearZ), tint = tone }); }
        }
    }
}
