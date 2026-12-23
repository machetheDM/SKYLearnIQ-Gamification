using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Quest
{
    /// <summary>
    /// Everything drawn over the 3D yard. Upright phones get the panel below the yard, wide screens get it
    /// on the right. The styles are in Resources/Quest/Quest.uss.
    /// </summary>
    public class GameScreen
    {
        public event Action<double> ValueChanged;
        public event Action<string> Picked;
        public event Action<Rect> ViewChanged;
        public event Action<bool> Mute;
        public event Action Test, Next, Again, Copy;

        readonly VisualElement root, header, steps, stage, panel, dock, setting, choices, result, inText, report, mission, given, working, bars;
        readonly Label score, speed, title, concept, brief, note, dialLabel, value, extra, left, head, why, earned, choiceLabel, percent, sum, advice, copied;
        readonly Button go, next, again, copy, sound;
        readonly ScrollView scroll;
        readonly Dial dial = new Dial();
        readonly ForceGraph graph = new ForceGraph();
        readonly Font medium, bold, display;
        Vector2Int fitted;
        Rect safe;
        bool muted;

        public GameScreen(VisualElement host)
        {
            medium = Resources.Load<Font>("Quest/Fonts/Barlow-Medium");
            bold = Resources.Load<Font>("Quest/Fonts/Barlow-Bold");
            display = Resources.Load<Font>("Quest/Fonts/BarlowCondensed-Bold");
            host.style.flexGrow = 1;
            root = Box(host, "quest");
            root.styleSheets.Add(Resources.Load<StyleSheet>("Quest/Quest"));
            root.style.unityFontDefinition = FontDefinition.FromFont(medium);

            header = Box(root, "header");
            Words(header, "name", display).text = "Momentum crash lab";
            sound = Press(header, "sound", () => { muted = !muted; sound.text = muted ? "Sound off" : "Sound on"; Mute?.Invoke(muted); });
            sound.text = "Sound on";
            steps = Box(header, "steps");
            score = Words(header, "score", bold);

            var body = Box(root, "body");
            stage = Box(body, "stage");
            speed = Words(stage, "speed", bold);
            stage.Add(graph);
            stage.RegisterCallback<GeometryChangedEvent>(_ => TellView());

            panel = Box(body, "panel");
            scroll = new ScrollView(ScrollViewMode.Vertical) { horizontalScrollerVisibility = ScrollerVisibility.Hidden };
            scroll.AddToClassList("scroll");
            panel.Add(scroll);

            mission = Box(scroll, "mission");
            title = Words(mission, "title", display);
            concept = Words(mission, "concept");
            brief = Words(mission, "brief");
            given = Box(mission, "given");
            note = Words(mission, "note");
            inText = Box(mission, "in-text");
            result = Box(mission, "result");
            head = Words(result, "head", display);
            why = Words(result, "why");
            earned = Words(result, "earned", bold);
            working = Box(result, "working");
            Words(mission, "sheet-title", bold).text = "Data sheet";
            foreach (var line in new[] { "p = mv", "Δp = mv<sub>f</sub> − mv<sub>i</sub>", "F<sub>net</sub>Δt = Δp", "E<sub>k</sub> = ½mv²", "Σp<sub>before</sub> = Σp<sub>after</sub> in an isolated system" })
                Words(mission, "sheet").text = line;

            report = Box(scroll, "report");
            Words(report, "title", display).text = "Your crash report";
            percent = Words(report, "percent", display);
            sum = Words(report, "sum", bold);
            bars = Box(report, "bars");
            advice = Words(report, "advice");
            again = Press(report, "main", () => Again?.Invoke());
            again.text = "Play again with new numbers";
            copy = Press(report, "plain", () => { Copy?.Invoke(); copied.text = "Copied. Paste it into a message to your teacher."; });
            copy.text = "Copy my results";
            copied = Words(report, "note");

            // The controls stay in reach while the mission text scrolls. See Fit for phones held sideways.
            dock = Box(panel, "dock");
            setting = Box(dock, "setting");
            var line1 = Box(setting, "line");
            dialLabel = Words(line1, "dial-label");
            value = Words(line1, "value", display);
            dial.Changed += v => ValueChanged?.Invoke(v);
            setting.Add(dial);
            extra = Words(setting, "extra");
            choiceLabel = Words(setting, "dial-label");
            choices = Box(setting, "choices");
            left = Words(setting, "left");
            go = Press(dock, "main", () => Test?.Invoke());
            next = Press(dock, "main", () => Next?.Invoke());
        }

        // ---- building blocks
        static VisualElement Box(VisualElement parent, string style)
        {
            var e = new VisualElement();
            e.AddToClassList(style);
            parent.Add(e);
            return e;
        }

        Label Words(VisualElement parent, string style, Font font = null)
        {
            var l = new Label { pickingMode = PickingMode.Ignore, enableRichText = true };
            l.AddToClassList(style);
            if (font) l.style.unityFontDefinition = FontDefinition.FromFont(font);
            parent.Add(l);
            return l;
        }

        Button Press(VisualElement parent, string style, Action act)
        {
            var b = new Button(act);
            b.AddToClassList("button"); b.AddToClassList(style);
            b.style.unityFontDefinition = FontDefinition.FromFont(bold);
            parent.Add(b);
            return b;
        }

        static void Show(VisualElement e, bool on) => e.style.display = on ? DisplayStyle.Flex : DisplayStyle.None;
        static void Set(Label l, string text) { l.text = text; Show(l, !string.IsNullOrEmpty(text)); }

        // ---- size and shape
        /// <summary>Keeps text a readable size on any phone, and moves the panel when the phone turns.</summary>
        public void Fit(PanelSettings settings)
        {
            var size = new Vector2Int(Screen.width, Screen.height);
            if (size == fitted && safe == Screen.safeArea) return;
            fitted = size; safe = Screen.safeArea;
            float shortest = Mathf.Min(size.x, size.y), scale = Mathf.Clamp(Screen.dpi / 160f, shortest / 720f, shortest / 360f);
            settings.scaleMode = PanelScaleMode.ConstantPixelSize;
            settings.scale = scale;
            bool wide = size.x > size.y;
            root.EnableInClassList("wide", wide);
            root.EnableInClassList("tall", !wide);
            // A phone held sideways is too short for the controls and the question, so they scroll together.
            if (wide && size.y / scale < 600) inText.Add(setting); else dock.Insert(0, setting);
            float leftGap = safe.xMin / scale, rightGap = (size.x - safe.xMax) / scale, bottomGap = safe.yMin / scale;
            header.style.paddingTop = 8 + (size.y - safe.yMax) / scale;
            header.style.paddingLeft = 16 + leftGap;
            header.style.paddingRight = 16 + rightGap;
            panel.style.paddingRight = rightGap;
            dock.style.paddingBottom = 12 + bottomGap;
            speed.style.left = 12 + leftGap;
        }

        void TellView()
        {
            var all = root.worldBound; var s = stage.worldBound;
            if (all.width <= 0 || all.height <= 0 || s.width <= 0 || s.height <= 0) return;
            ViewChanged?.Invoke(new Rect((s.xMin - all.xMin) / all.width, (all.yMax - s.yMax) / all.height, s.width / all.width, s.height / all.height));
        }

        // ---- what to show
        void ShowProgress(Attempt a)
        {
            steps.Clear();
            for (int i = 0; i < a.Missions.Length; i++)
                Box(steps, "pip").AddToClassList(i < a.Results.Count ? (a.Results[i].Got > 0 ? "won" : "lost") : i == a.Index && !a.Finished ? "here" : "todo");
            score.text = $"{a.Got} / {a.Total} marks";
        }

        public void ShowMission(Attempt a)
        {
            var m = a.Mission;
            Show(mission, true); Show(report, false); Show(dock, true); Show(result, false);
            Show(setting, true); Show(go, true); Show(next, false);
            ShowProgress(a);
            title.text = m.Title;
            concept.text = $"{m.Concept}, {m.Marks} marks";
            brief.text = Text.Tie(m.Brief);
            given.Clear();
            foreach (var row in m.Given)
            {
                var pair = Box(given, "fact");
                Words(pair, "fact-name").text = row[0];
                Words(pair, "fact-value", bold).text = row[1];
            }
            Set(note, m.Note);
            speed.text = "";
            var crash = m.Run(a.Value);
            Show(graph, crash.SafeLimit > 0 || (a.Previous != null && m.Id != "momentum"));
            graph.Draw(crash, a.Previous, -1);
            scroll.scrollOffset = Vector2.zero;
        }

        public void ShowSetting(Attempt a, bool testing)
        {
            var m = a.Mission; var c = m.Control;
            dialLabel.text = c.Label;
            value.text = c.Show(a.Value);
            dial.Show(c, a.Value);
            dial.SetEnabled(!testing);
            double? zone = m.Zone(a.Value);
            Set(extra, zone == null ? "" : $"Crumple zone: {Text.Num(zone.Value)} m of the {Text.Num(Crash.Nose)} m in front of the driver");
            Set(choiceLabel, m.ChoiceLabel);
            Show(choices, m.Choices.Length > 0);
            choices.Clear();
            foreach (var option in m.Choices)
            {
                var b = Press(choices, "choice", () => Picked?.Invoke(option));
                b.text = option;
                b.EnableInClassList("chosen", option == a.Pick);
                b.SetEnabled(!testing);
            }
            go.SetEnabled(a.CanTest && !testing);
            go.text = testing ? "Testing…" : a.CanTest ? "Run crash test" : "Choose the collision type";
            left.text = $"{Plural(a.TestsLeft)} left. This one is worth {a.Worth} of {m.Marks} marks.";
        }

        static string Plural(int tests) => tests == 1 ? "1 test" : tests + " tests";

        public void ShowCrash(Attempt a, Playback p)
        {
            var c = p.Crash;
            string taxi = $"Taxi {(c.Kind == CrashKind.Wall ? Text.Num(p.Motion.W1, 1) : Text.Signed(p.Motion.W1, 1))} {Text.V}";
            string slow = p.Slow ? "Slow motion" : "";
            // After a two-vehicle crash the speeds are the answer, so they stay hidden.
            speed.text = p.Pair && p.Clock > 0 ? slow : taxi + (p.Slow ? "\n" + slow : "");
            if (a.Mission.Id == "momentum" || p.Clock < 0) return;
            Show(graph, true);
            graph.Draw(c, a.Previous, p.Clock, a.Mission.Id != "impulse");
        }

        public void ShowVerdict(Attempt a)
        {
            var v = a.Verdict; var m = a.Mission;
            ShowProgress(a);
            speed.text = "";
            Show(setting, false); Show(go, false); Show(result, true); Show(next, true);
            if (m.Id == "impulse" && a.Closed) graph.Draw(m.Run(a.Value), null, 9);
            result.EnableInClassList("good", v.Ok);
            result.EnableInClassList("bad", !v.Ok);
            head.text = v.Head;
            why.text = Text.Tie(v.Why);
            earned.text = v.Ok ? $"{a.Results[a.Index].Got} of {m.Marks} marks"
                : a.Closed ? $"0 of {m.Marks} marks. Here is how to work it out." : $"{Plural(a.TestsLeft)} left";
            working.Clear();
            if (a.Closed) foreach (var line in m.Working) Words(working, "work").text = line;
            next.text = !a.Closed ? "Adjust and test again" : a.Index == a.Missions.Length - 1 ? "See my results" : "Next mission";
            // Wait for the new layout, then bring the feedback into view.
            scroll.schedule.Execute(() => scroll.ScrollTo(why)).ExecuteLater(50);
        }

        public void ShowReport(Attempt a)
        {
            Show(mission, false); Show(report, true); Show(dock, false); Show(graph, false);
            ShowProgress(a);
            percent.text = a.Percent + "%";
            sum.text = $"{a.Got} of {a.Total} marks, NSC level {Attempt.Level(a.Percent)}";
            bars.Clear();
            foreach (var r in a.Results)
            {
                var line = Box(bars, "line");
                Words(line, "bar-name").text = r.Concept;
                Words(line, "bar-mark", bold).text = $"{r.Got} / {r.Marks}";
                Box(Box(bars, "bar"), "bar-fill").style.width = new Length(100f * r.Got / r.Marks, LengthUnit.Percent);
            }
            advice.text = a.Advice();
            copied.text = "";
            scroll.scrollOffset = Vector2.zero;
        }
    }
}
