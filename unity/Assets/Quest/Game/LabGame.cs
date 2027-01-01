using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace Quest
{
    /// <summary>The virtual lab. Put this on one empty object in a scene and press Play.</summary>
    public class LabGame : MonoBehaviour
    {
        static string last = "";        // reopened after a visit to the crash lab

        Lab.Experiment experiment;
        Lab.Experiment[] all;
        LabView view;
        LabScreen screen;
        PanelSettings panel;
        float wait;

        void Start()
        {
            Application.targetFrameRate = 60;
            panel = Resources.Load<PanelSettings>("Quest/Panel");
            if (!panel) { Debug.LogError("Set the project up first: SKYLearnIQ Quest > Set up project."); enabled = false; return; }

            view = new GameObject("Bench").AddComponent<LabView>();
            var document = gameObject.AddComponent<UIDocument>();
            document.panelSettings = panel;
            screen = new LabScreen(document.rootVisualElement, Application.CanStreamedLevelBeLoaded("Momentum")) { Progress = new LabProgress(), Papers = new LabPapers() };
            screen.ViewChanged += view.SetView;
            screen.Turned += view.Turn;
            screen.Zoomed += view.Zoom;
            screen.Tapped += Tap;
            screen.Held = at => { string got = view.Pick(at, 30); return got.StartsWith("drag ") ? got.Substring(5) : null; };
            screen.Dragged += (id, at) => { view.Drag(id, at); screen.Refresh(); };
            screen.Straightened += view.Straighten;
            screen.Opened += Open;
            screen.Again += () => Open(experiment.Id);
            screen.Left += Home;
            screen.Showed += Show;
            screen.ToProgress += () => { Home(); screen.ShowProgress(); };
            screen.CrashLab += () => SceneManager.LoadScene("Momentum");
            screen.Copied += text => GUIUtility.systemCopyBuffer = text;
            all = Lab.Catalogue.All.Select(make => make()).Where(e => e.SchoolGrade == 12).ToArray();      // the labs of the other grades are on the web only, so far
            if (last != "") Open(last); else Home();
        }

        void Home() { last = ""; experiment = null; view.Open(null); screen.ShowHome(all); }

        void Open(string id)
        {
            last = id;
            experiment = Lab.Catalogue.Open(id, Random.Range(1, 1000000));
            view.Open(experiment.Scene);
            screen.ShowExperiment(experiment);
        }

        /// <summary>A problem of a mock paper, or null for a page without a scene.</summary>
        void Show(Lab.Experiment e) { last = ""; experiment = e; view.Open(e?.Scene); }

        // The learner may close the app at any time.
        void OnApplicationPause(bool away) { if (away) screen?.SavePaper(); }
        void OnApplicationFocus(bool here) { if (!here) screen?.SavePaper(); }
        void OnApplicationQuit() => screen?.SavePaper();

        /// <summary>A tap on the apparatus works its control, just like the panel.</summary>
        void Tap(Vector2 at)
        {
            string id = view.Find(at);
            var c = id == null ? null : experiment.Controls.FirstOrDefault(x => x.Id == id);
            if (c == null || !c.Visible() || !c.Enabled()) return;
            if (c is Lab.LabSlider s) s.Set(s.Value + s.Step);
            else if (c is Lab.LabChoice h) h.Set((h.Index + 1) % h.Options.Length);
            else if (c is Lab.LabButton b) b.Press();
            if (experiment.Subject != "Mathematics") screen.Tab("do");      // a drawing is checked on the questions tab
            screen.Refresh();
        }

        void Update()
        {
            screen.Fit(panel);
            screen.Pass(Mathf.Min(Time.unscaledDeltaTime, 5f));
            if (experiment == null) return;
            var stage = screen.StageSize; experiment.Scene.View(stage.x, stage.y); screen.ShowStraighten(experiment.Subject == "Mathematics" && view.Turned);
            float dt = Mathf.Min(Time.deltaTime, 0.1f);
            for (float left = dt; left > 1e-5f; left -= 0.05f) experiment.Step(Mathf.Min(left, 0.05f));
            view.Draw(dt);
            if ((wait += dt) > 0.15f) { wait = 0; screen.Refresh(true); }
        }
    }
}
