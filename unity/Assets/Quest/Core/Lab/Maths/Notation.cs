using System;
using System.Collections.Generic;
using System.Linq;

namespace Quest.Lab
{
    /// <summary>
    /// Turns a line of mathematics into boxes that a screen can paint. In the lab's texts, mathematics stands between two
    /// ` signs: "Solve `x^2 - 5x + 6 = 0`." docs/maths-authoring.md has the whole language.
    /// </summary>
    public static class Notation
    {
        const double Axis = 0.309, Thick = 0.052;       // the height of a minus sign, and of the lines that we draw
        enum Gap { Plain, Binary, Relation, Punctuation, Function, Word }

        // ---- the tree
        abstract class Node { public bool Glued; public Gap Gap; public abstract MathBox Lay(Pen p); public virtual bool Tall => false; }
        class Pen { public double Size = 1; public int Depth; public bool Heavy; public Pen By(double k, int deeper = 0) => new Pen { Size = Math.Max(0.56, Size * k), Depth = Depth + deeper, Heavy = Heavy }; }
        class Sym : Node { public string Text; public bool Italic; public override MathBox Lay(Pen p) => MathBox.Letters(Text, p.Size, Italic, p.Heavy); }
        /// <summary>The small stroke in f′(x).</summary>
        class Dash : Node { public override MathBox Lay(Pen p) { double k = p.Size; var b = new MathBox { Width = 0.17 * k }; return b.Line(0.062 * k, (0.12 * k, 0.76 * k), (0.06 * k, 0.52 * k)); } }
        class Row : Node
        {
            public readonly List<Node> Items = new List<Node>();
            public override bool Tall => Items.Any(i => i.Tall);
            public override MathBox Lay(Pen p) { var b = new MathBox { Up = 0.5 * p.Size }; Node last = null; foreach (var n in Items) { b.Put(n.Lay(p), b.Width + Space(last, n, p), 0); last = n; } return b; }
        }
        class Over : Node
        {
            public Node Top, Below; public override bool Tall => true;
            public override MathBox Lay(Pen p)
            {
                var q = p.By(p.Depth == 0 ? 0.88 : 0.8, 1); MathBox t = Top.Lay(q), u = Below.Lay(q), b = new MathBox();
                double pad = 0.09 * p.Size, axis = Axis * p.Size, gap = 0.13 * p.Size, w = Math.Max(t.Width, u.Width) + 2 * pad, side = 0.05 * p.Size;
                b.Put(t, side + (w - t.Width) / 2, axis + gap + t.Down).Put(u, side + (w - u.Width) / 2, axis - gap - u.Up);
                b.Line(Thick * p.Size, (side, axis), (side + w, axis)); b.Width = w + 2 * side;
                return b;
            }
        }
        class Root : Node
        {
            public Node Index, Body; public override bool Tall => true;
            public override MathBox Lay(Pen p)
            {
                MathBox body = Body.Lay(p), b = new MathBox(); double k = p.Size, start = 0, low = -Math.Max(body.Down, 0.04 * k) - 0.03 * k, high = Math.Max(body.Up, 0.6 * k) + 0.13 * k, mid = low + Math.Min((high - low) * 0.45, 0.42 * k);
                if (Index != null) { var i = Index.Lay(p.By(0.62, 1)); b.Put(i, 0.02 * k, mid + 0.12 * k + i.Down); start = Math.Max(0, i.Width - 0.12 * k); }
                double hook = start + 0.05 * k, foot = hook + 0.17 * k, wall = foot + 0.2 * k;
                b.Put(body, wall + 0.06 * k, 0); b.Width = wall + body.Width + 0.14 * k;
                b.Line(Thick * k, (hook, mid - 0.05 * k), (hook + 0.08 * k, mid), (foot, low), (wall, high), (b.Width - 0.02 * k, high)); b.Up += 0.04 * k;
                return b;
            }
        }
        class Script : Node
        {
            public Node Base, Low, High; public override bool Tall => Base.Tall;
            public override MathBox Lay(Pen p)
            {
                MathBox b = new MathBox().Put(Base.Lay(p), 0, 0); var q = p.By(0.7, 1); double x = b.Width + 0.02 * p.Size, k = p.Size;
                if (High != null) { var h = High.Lay(q); b.Put(h, x + (Base is Sym s && s.Italic ? 0.03 * k : 0), Math.Max(0.36 * k, b.Up - 0.4 * k) + h.Down - 0.02 * q.Size); }
                if (Low != null) { var l = Low.Lay(q); b.Put(l, x, -Math.Max(0.17 * k, b.Down - 0.1 * k) - (High != null ? 0.05 * k : 0)); }
                return b;
            }
        }
        /// <summary>Σ and lim, with words below and above them.</summary>
        class Limits : Node
        {
            public string Op; public Node Low, High; public override bool Tall => true;
            public override MathBox Lay(Pen p)
            {
                double k = p.Size; var b = new MathBox(); var q = p.By(0.64, 1); MathBox op = MathBox.Letters(Op == "sum" ? "∑" : "lim", Op == "sum" ? k * 1.35 : k, false, p.Heavy), low = Low?.Lay(q), high = High?.Lay(q);
                double drop = Op == "sum" ? 0.06 * k : 0; if (Op == "sum") { op.Up = 1.0 * k; op.Down = 0.27 * k; }
                double w = Math.Max(op.Width, Math.Max(low?.Width ?? 0, high?.Width ?? 0));
                b.Put(op, (w - op.Width) / 2, -drop);
                if (high != null) b.Put(high, (w - high.Width) / 2, op.Up - drop + 0.07 * k + high.Down);
                if (low != null) b.Put(low, (w - low.Width) / 2, -op.Down - drop - 0.07 * k - low.Up);
                b.Width = w; return b;
            }
        }
        class Fence : Node
        {
            public string Open, Close; public Node Body; public override bool Tall => Body.Tall;
            public bool Round => Open == "(" && Close == ")";
            public override MathBox Lay(Pen p)
            {
                var body = Body.Lay(p); var b = new MathBox(); double k = p.Size;
                if (body.Up <= 1.06 * k && body.Down <= 0.34 * k)
                { b.Put(MathBox.Letters(Open, k, false, p.Heavy), 0, 0); b.Put(body, b.Width, 0); if (Close != "") b.Put(MathBox.Letters(Close, k, false, p.Heavy), b.Width, 0); return b; }
                double up = body.Up + 0.05 * k, low = -body.Down - 0.05 * k, w = Math.Min(0.3, 0.16 + 0.05 * (up - low) / k) * k;
                void Side(string s, double x, bool left)
                {
                    double near = left ? x + w * 0.8 : x + w * 0.2, far = left ? x + w * 0.2 : x + w * 0.8;
                    if (s == "[" || s == "]") b.Line(Thick * k, (near, up), (far, up), (far, low), (near, low));
                    else if (s == "{" || s == "}") b.Line(Thick * k, (near, up), ((near + far) / 2, up - 0.06 * k), ((near + far) / 2, (up + low) / 2 + 0.08 * k), (far, (up + low) / 2), ((near + far) / 2, (up + low) / 2 - 0.08 * k), ((near + far) / 2, low + 0.06 * k), (near, low));
                    else b.Line(Thick * k * 1.15, Enumerable.Range(0, 13).Select(i => { double t = i / 6.0 - 1; return (near + (far - near) * Math.Pow(1 - t * t, 0.62), (up + low) / 2 - t * (up - low) / 2); }).ToArray());
                }
                Side(Open, 0, true); b.Put(body, w, 0); b.Width = w + body.Width;
                if (Close != "") { Side(Close, w + body.Width, false); b.Width = 2 * w + body.Width; }
                return b;
            }
        }
        class Cap : Node
        {
            public bool Hat; public Node Body;
            public override MathBox Lay(Pen p)
            {
                var b = new MathBox().Put(Body.Lay(p), 0, 0); double k = p.Size, y = (b.Up < 0.75 * k && Body is Sym s && s.Text.All(c => c >= 'a' && c <= 'z' && "bdfhklt".IndexOf(c) < 0) ? 0.52 * k : b.Up) + 0.07 * k, m = b.Width / 2 + (Hat ? 0 : 0.02 * k);
                if (Hat) b.Line(Thick * k * 1.1, (m - 0.17 * k, y), (m, y + 0.14 * k), (m + 0.17 * k, y)); else b.Line(Thick * k, (0.03 * k, y + 0.03 * k), (b.Width - 0.01 * k, y + 0.03 * k));
                return b;
            }
        }
        class Tint : Node
        {
            public string Colour; public Row Body; public override bool Tall => Body.Tall;
            public override MathBox Lay(Pen p)
            {
                var b = Body.Lay(p);
                for (int i = 0; i < b.Runs.Count; i++) { var r = b.Runs[i]; r.Colour = r.Colour ?? Colour; b.Runs[i] = r; }
                for (int i = 0; i < b.Strokes.Count; i++) { var s = b.Strokes[i]; s.Colour = s.Colour ?? Colour; b.Strokes[i] = s; }
                return b;
            }
        }

        static double Space(Node left, Node right, Pen p)
        {
            if (left == null) return 0;
            double Side(Gap g) => g == Gap.Relation ? 0.26 : g == Gap.Binary ? 0.19 : g == Gap.Word ? 0.3 : 0;
            double wide = Math.Max(Side(left.Gap), Side(right.Gap));
            if (left.Gap == Gap.Punctuation) wide = Math.Max(wide, 0.2);
            if (right.Gap == Gap.Punctuation && right is Sym s && s.Text == ";") wide = Math.Max(wide, 0.16);
            if (left.Gap == Gap.Function && wide == 0) wide = right is Fence ? 0.03 : 0.16;
            else if (right.Gap == Gap.Function && wide == 0) wide = 0.14;
            if (wide == 0 && left is Fence && right is Fence) wide = 0.07;
            if (wide == 0 && (left is Sym a && a.Text == "·" && right.Tall || right is Sym b && b.Text == "·" && left.Tall)) wide = 0.1;
            return wide * p.Size * (p.Depth > 0 && wide < 0.3 ? 0.62 : 1);
        }

        // ---- reading
        class Reader
        {
            readonly List<Token> t; int i;
            public Reader(List<Token> tokens) { t = tokens; }
            Token? Next => i < t.Count ? t[i] : (Token?)null;
            bool At(string s) => i < t.Count && t[i].Is(s);

            public Row All()
            {
                var row = Items(); 
                while (i < t.Count) { row.Items.Add(new Sym { Text = t[i].Text }); i++; row.Items.AddRange(Items().Items); }       // a bracket too many
                return row;
            }

            Row Items(string until = null)
            {
                var row = new Row();
                while (Next is Token k && k.Kind != TokenKind.Close && !(until != null && k.Is(until)))
                {
                    if (k.Is("/")) { i++; row.Items.Add(Divide(row.Items, k.Glued)); continue; }
                    var n = Item(row.Items.LastOrDefault()); if (n == null) break;
                    row.Items.Add(n);
                }
                return row;
            }

            /// <summary>Everything that is written against the stroke, back to a space or a sign, goes on top.</summary>
            Node Divide(List<Node> before, bool glued)
            {
                int from = before.Count;
                if (from > 0) from--;
                while (from > 0 && before[from].Glued && !(before[from].Gap == Gap.Binary || before[from].Gap == Gap.Relation) && before[from - 1].Gap is Gap g && g != Gap.Binary && g != Gap.Relation && g != Gap.Punctuation && g != Gap.Word && !(before[from - 1] is Sym s && (s.Text == "−" || s.Text == "+" || s.Text == "±"))) from--;
                // sin x/cos x is (sin x)/(cos x), but sin x/2 is the sine of half of x. Expr reads them in the same way.
                if (from > 0 && before[from - 1].Gap == Gap.Function && !(before[from - 1] is Limits) && !(Next is Token d && d.Kind == TokenKind.Number)) { from--; while (from > 0 && before[from].Glued && before[from - 1].Gap == Gap.Plain) from--; }
                var top = new Row(); top.Items.AddRange(before.Skip(from)); before.RemoveRange(from, before.Count - from);
                var low = new Row(); var first = Item(null);
                if (first != null) { low.Items.Add(first); if (first.Gap == Gap.Function && Item(first) is Node arg) low.Items.Add(arg); }
                return new Over { Top = Bare(top), Below = Bare(low), Glued = top.Items.Count > 0 && top.Items[0].Glued };
            }

            /// <summary>Brackets that only say what belongs together are not shown.</summary>
            static Node Bare(Node n) => n is Fence f && f.Round ? f.Body : n is Row r && r.Items.Count == 1 && r.Items[0] is Fence g && g.Round ? g.Body : n;

            Node Item(Node last)
            {
                if (!(Next is Token k)) return null;
                Node n = Atom(last); if (n == null) return null;
                Node low = null, high = null; bool any = false;
                while (Next is Token s && (s.Is("^") || s.Is("_") || s.Is("′")))
                {
                    i++; any = true;
                    if (s.Is("′")) { n = Join(n, new Dash()); continue; }
                    var part = Part();
                    if (s.Is("^")) high = part; else low = part;
                }
                if (n is Limits m) { m.Low = low; m.High = high; }
                else if (any && (low != null || high != null)) n = new Script { Base = n, Low = low, High = high, Gap = n.Gap };
                n.Glued = k.Glued;
                return n;
            }

            static Node Join(Node a, Node b) { var r = new Row { Gap = a.Gap }; r.Items.Add(a); r.Items.Add(b); return r; }

            /// <summary>What a power or a low letter holds: one thing, with its minus sign.</summary>
            Node Part()
            {
                if (At("−") || At("+")) { var r = new Row(); r.Items.Add(new Sym { Text = t[i++].Text }); var x = Atom(null); if (x != null) r.Items.Add(x); return r; }
                return Bare(Atom(null) ?? new Row());
            }

            Node Atom(Node last)
            {
                if (i >= t.Count) return null;
                var k = t[i++];
                switch (k.Kind)
                {
                    case TokenKind.Number: return new Sym { Text = k.Text };
                    case TokenKind.Quote: return new Sym { Text = k.Text, Gap = k.Glued ? Gap.Plain : Gap.Word };
                    case TokenKind.Letter when char.IsUpper(k.Text[0]) && k.Text != "Δ":
                    {   // The name of a line, a triangle or an angle, such as DE, is one thing.
                        string name = k.Text; while (i < t.Count && t[i].Kind == TokenKind.Letter && t[i].Glued && char.IsUpper(t[i].Text[0]) && t[i].Text != "Δ") name += t[i++].Text;
                        return new Sym { Text = name };
                    }
                    case TokenKind.Letter: return new Sym { Text = k.Text, Italic = char.IsLower(k.Text[0]) && k.Text != "π" };
                    case TokenKind.Open:
                    {
                        var body = Items(); string close = "";
                        if (i < t.Count && t[i].Kind == TokenKind.Close) close = t[i++].Text;
                        return new Fence { Open = k.Text, Close = close, Body = body };
                    }
                    case TokenKind.Name: return Named(k.Text);
                    case TokenKind.Sign: return Signed(k.Text, last);
                }
                i--; return null;
            }

            Node Named(string name)
            {
                if (name == "sum" || name == "lim") return new Limits { Op = name, Gap = name == "lim" ? Gap.Function : Gap.Plain };
                if (name == "or" || name == "and") return new Sym { Text = name, Gap = Gap.Word };
                if (name == "sin" || name == "cos" || name == "tan" || name == "cosec" || name == "sec" || name == "cot" || name == "log") return new Sym { Text = name, Gap = Gap.Function };
                if (name == "sqrt") return new Root { Body = Bare(Atom(null) ?? new Row()) };
                if (name == "hat" || name == "bar") return new Cap { Hat = name == "hat", Body = Bare(Atom(null) ?? new Row()) };
                // root(3 ; x) and col(DC2626 ; x)
                if (i >= t.Count || t[i].Kind != TokenKind.Open) return new Sym { Text = name };
                i++; Node made;
                if (name == "col") { string c = ""; while (Next is Token k && !k.Is(";") && k.Kind != TokenKind.Close) { c += k.Text; i++; } if (At(";")) i++; made = new Tint { Colour = c, Body = Items() }; }
                else { var index = Items(";"); if (At(";")) i++; made = new Root { Index = index, Body = Items() }; }
                if (i < t.Count) i++;
                return made;
            }

            Node Signed(string s, Node last)
            {
                bool first = last == null || last.Gap != Gap.Plain;
                switch (s)
                {
                    case "−": case "+": case "±": return new Sym { Text = s, Gap = first ? Gap.Plain : Gap.Binary };
                    case "·": case "×": case "∪": case "∩": return new Sym { Text = s, Gap = s == "·" ? Gap.Plain : Gap.Binary };
                    case "=": case "<": case ">": case "≤": case "≥": case "≠": case "≈": case "≡": case "→": case "⇒": case "⇔": case "∈": case "∉": case "∥": case "⊥": case "≅": case "∴": return new Sym { Text = s, Gap = Gap.Relation };
                    case "⫴": return new Sym { Text = "|||", Gap = Gap.Relation };
                    case ";": case ",": case ":": return new Sym { Text = s, Gap = Gap.Punctuation };
                    case "^": case "_": return new Row();
                    default: return new Sym { Text = s };
                }
            }
        }

        // ---- what the rest of the lab uses
        static readonly Dictionary<string, MathBox[]> known = new Dictionary<string, MathBox[]>();

        /// <summary>
        /// The line in pieces. A screen may start a new line between two pieces, and leaves a space there. A long equation
        /// can then break before = or +, as a person would write it.
        /// </summary>
        public static MathBox[] Lay(string line, bool heavy = false)
        {
            string key = (heavy ? "B" : "M") + line;
            if (known.TryGetValue(key, out var old)) return old;
            var pieces = new List<Row> { new Row() };
            foreach (var n in new Reader(Lexer.Read(line)).All().Items)
            {
                var now = pieces[pieces.Count - 1];
                if (now.Items.Count > 1 && (n.Gap == Gap.Relation || n.Gap == Gap.Binary || n.Gap == Gap.Word)) pieces.Add(now = new Row());
                now.Items.Add(n);
            }
            var made = pieces.Where(r => r.Items.Count > 0).Select(r => r.Lay(new Pen { Heavy = heavy })).ToArray();
            if (known.Count > 4000) known.Clear();
            return known[key] = made;
        }

        /// <summary>The line in one piece, for a label or a reading.</summary>
        public static MathBox One(string line, bool heavy = false)
        {
            string key = (heavy ? "b" : "m") + line;
            if (!known.TryGetValue(key, out var box)) known[key] = box = new[] { new Reader(Lexer.Read(line)).All().Lay(new Pen { Heavy = heavy }) };
            return box[0];
        }

        /// <summary>A text in parts that are words and mathematics in turn. The first part is words, and may be empty.</summary>
        public static string[] Split(string text) => (text ?? "").Split('`');
        public static bool Has(string text) => text != null && text.IndexOf('`') >= 0;

        /// <summary>A whole text on one line, words and mathematics together, for a label in the scene.</summary>
        public static MathBox Line(string text, bool heavy = false)
        {
            var b = new MathBox(); var parts = Split(text);
            for (int i = 0; i < parts.Length; i++) if (parts[i] != "") b.Put(i % 2 == 1 ? One(parts[i], heavy) : MathBox.Letters(parts[i], 1, false, heavy), b.Width, 0);
            return b;
        }

        /// <summary>The line as plain characters, for screen readers and for copying.</summary>
        public static string Say(string line) => string.Concat(Lexer.Read(line).Select(t => (t.Glued ? "" : " ") + (t.Is("sqrt") ? "√" : t.Is("sum") ? "sum" : t.Is("⫴") ? "|||" : t.Text))).Trim();
        /// <summary>A text with mathematics in it, as plain characters.</summary>
        public static string Words(string text) => string.Concat(Split(text).Select((p, i) => i % 2 == 1 ? Say(p) : p));
    }
}
