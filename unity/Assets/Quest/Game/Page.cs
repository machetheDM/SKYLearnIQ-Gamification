using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Quest
{
    /// <summary>What every screen shares: fonts, small building blocks, and fitting to any phone.</summary>
    public abstract class Page
    {
        protected readonly Font Medium, Bold, Display;
        protected readonly VisualElement Root;
        protected float Scale { get; private set; } = 1;
        protected Rect Safe { get; private set; }
        protected bool Wide { get; private set; }
        /// <summary>The part of the screen the panel leaves free for the 3D view, from 0 to 1.</summary>
        public event Action<Rect> ViewChanged;
        Vector2Int fitted;

        protected Page(VisualElement host)
        {
            Medium = Resources.Load<Font>("Quest/Fonts/Barlow-Medium");
            Bold = Resources.Load<Font>("Quest/Fonts/Barlow-Bold");
            Display = Resources.Load<Font>("Quest/Fonts/BarlowCondensed-Bold");
            host.style.flexGrow = 1;
            Root = Box(host, "quest");
            Root.styleSheets.Add(Resources.Load<StyleSheet>("Quest/Quest"));
            Root.style.unityFontDefinition = FontDefinition.FromFont(Medium);
        }

        protected static VisualElement Box(VisualElement parent, string style)
        {
            var e = new VisualElement();
            e.AddToClassList(style);
            parent.Add(e);
            return e;
        }

        protected Label Words(VisualElement parent, string style, Font font = null, string text = "")
        {
            var l = new Label { pickingMode = PickingMode.Ignore, enableRichText = true, text = text };
            l.AddToClassList(style);
            if (font) l.style.unityFontDefinition = FontDefinition.FromFont(font);
            parent.Add(l);
            return l;
        }

        protected Button Press(VisualElement parent, string style, Action act, string text = "")
        {
            var b = new Button(act) { text = text };
            b.AddToClassList("button"); b.AddToClassList(style);
            b.style.unityFontDefinition = FontDefinition.FromFont(Bold);
            parent.Add(b);
            return b;
        }

        protected static void Show(VisualElement e, bool on) => e.style.display = on ? DisplayStyle.Flex : DisplayStyle.None;
        protected static void Set(Label l, string text) { l.text = text; Show(l, !string.IsNullOrEmpty(text)); }

        /// <summary>Keeps text a readable size on any phone, and moves the panel when the phone turns.</summary>
        public void Fit(PanelSettings settings)
        {
            var size = new Vector2Int(Screen.width, Screen.height);
            if (size == fitted && Safe == Screen.safeArea) return;
            fitted = size; Safe = Screen.safeArea;
            float shortest = Mathf.Min(size.x, size.y);
            Scale = Mathf.Clamp(Screen.dpi / 160f, shortest / 720f, shortest / 360f);
            settings.scaleMode = PanelScaleMode.ConstantPixelSize;
            settings.scale = Scale;
            Wide = size.x > size.y;
            Root.EnableInClassList("wide", Wide);
            Root.EnableInClassList("tall", !Wide);
            Fitted(size, Safe.xMin / Scale, (size.x - Safe.xMax) / Scale, (size.y - Safe.yMax) / Scale, Safe.yMin / Scale);
        }

        /// <summary>The screen changed shape. The gaps are what the camera cut-out and rounded corners take.</summary>
        protected abstract void Fitted(Vector2Int size, float left, float right, float top, float bottom);

        protected void Watch(VisualElement stage) => stage.RegisterCallback<GeometryChangedEvent>(_ =>
        {
            var all = Root.worldBound; var s = stage.worldBound;
            if (all.width <= 0 || all.height <= 0 || s.width <= 0 || s.height <= 0) return;
            ViewChanged?.Invoke(new Rect((s.xMin - all.xMin) / all.width, (all.yMax - s.yMax) / all.height, s.width / all.width, s.height / all.height));
        });
    }
}
