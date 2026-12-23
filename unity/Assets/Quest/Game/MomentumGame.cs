using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace Quest
{
    /// <summary>The Momentum and Impulse game. Put this on one empty object in a scene and press Play.</summary>
    public class MomentumGame : MonoBehaviour
    {
        Attempt attempt;
        CrashYard yard;
        GameScreen screen;
        Sounds sounds;
        PanelSettings panel;

        void Start()
        {
            Application.targetFrameRate = 60;
            panel = Resources.Load<PanelSettings>("Quest/Panel");
            if (!panel) { Debug.LogError("Set the project up first: SKYLearnIQ Quest > Set up project."); enabled = false; return; }

            yard = new GameObject("Crash yard").AddComponent<CrashYard>();
            sounds = new Sounds(gameObject);
            var document = gameObject.AddComponent<UIDocument>();
            document.panelSettings = panel;
            screen = new GameScreen(document.rootVisualElement);
            screen.ViewChanged += yard.SetView;
            screen.CanLeave = Application.CanStreamedLevelBeLoaded("Lab");
            screen.Leave += () => SceneManager.LoadScene("Lab");
            screen.ValueChanged += v => { if (!yard.Busy) { attempt.SetValue(v); ShowSetting(); } };
            screen.Picked += p => { if (!yard.Busy) { attempt.Choose(p); ShowSetting(); } };
            screen.Test += Test;
            screen.Next += Next;
            screen.Again += () => Begin((attempt.Set + Random.Range(1, MomentumMissions.Sets)) % MomentumMissions.Sets);
            screen.Copy += () => GUIUtility.systemCopyBuffer = attempt.Report();
            screen.Mute += on => sounds.Muted = on;
            yard.Hit += p => sounds.Bang(p.Crash.Kind == CrashKind.Bounce);
            yard.Frame += p => screen.ShowCrash(attempt, p);
            yard.Finished += _ => Mark();
            Begin(0);
        }

        void Update() => screen.Fit(panel);

        void Begin(int set)
        {
            attempt = new Attempt(MomentumMissions.Topic, set, MomentumMissions.ForSet(set));
            ShowMission();
        }

        void ShowMission()
        {
            if (attempt.Finished) { screen.ShowReport(attempt); return; }
            yard.Setup(attempt.Mission.Run(attempt.Value), attempt.Mission.BoardLabel);
            screen.ShowMission(attempt);
            ShowSetting();
        }

        void ShowSetting()
        {
            screen.ShowSetting(attempt, false);
            double? zone = attempt.Mission.Zone(attempt.Value);
            yard.ShowZone(zone == null ? (bool?)null : zone <= Crash.Nose + 1e-9);
        }

        void Test()
        {
            if (yard.Busy || !attempt.CanTest) return;
            screen.ShowSetting(attempt, true);
            yard.Play(attempt.Mission.Run(attempt.Value));
        }

        void Mark()
        {
            var crash = attempt.Mission.Run(attempt.Value);
            var verdict = attempt.Test();
            // On the bounce, the board would give the answer away while there are tests left.
            if (attempt.Mission.Id != "impulse" || attempt.Closed) yard.ShowResult(attempt.Mission.BoardLabel, crash, verdict.Ok);
            sounds.Chime(verdict.Ok);
            screen.ShowVerdict(attempt);
        }

        void Next() { attempt.Next(); ShowMission(); }
    }
}
