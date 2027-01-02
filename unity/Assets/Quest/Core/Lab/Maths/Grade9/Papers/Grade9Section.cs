using System;
using System.Collections.Generic;
using System.Linq;

namespace Quest.Lab
{
    /// <summary>
    /// Section A (30 multiple-choice questions) or Section B (15 short answers) of a mock paper of Grade 9. Both are made from Grade9Bank. The seed decides which items each
    /// section asks, so two sections with the same seed share none. It stands in no list: only a mock paper opens it. A picture of a question stands in the scene.
    /// </summary>
    public class Grade9Section : MathsProblem
    {
        public const string Mixed = "Questions on all topics";
        readonly int paper; readonly bool brief; readonly List<BankFigure> pictures = new List<BankFigure>(); int shown;
        internal IReadOnlyList<BankFigure> Pictures => pictures;
        public Grade9Section(int paper, bool brief) { this.paper = paper; this.brief = brief; }

        /// <summary>The ids: paper-9-1-choice, paper-9-1-short and the same for Paper 2. They don't begin with exam-, so a section never counts for a star.</summary>
        public static string IdOf(int paper, bool brief) => $"paper-9-{paper}-{(brief ? "short" : "choice")}";
        public static bool Is(string id) => (id ?? "").StartsWith("paper-9-", StringComparison.Ordinal);
        public static string TitleOf(string id) => id.EndsWith("short", StringComparison.Ordinal) ? "Short answers" : "Multiple choice";

        public override string Id => IdOf(paper, brief);
        public override string Title => TitleOf(Id);
        public override string Topic => Mixed;
        public override int PaperNumber => paper;
        public override int SchoolGrade => 9;
        public override string Aim => "Answer one question on each idea.";
        public override string[] Problem => new[]
        {
            brief ? "Write down only the answer. Each question has 1 mark." : "Choose the right answer for each question. Each question has 1 mark.",
            pictures.Any(f => f.Number > 0) ? "Some questions have a picture. Press the button under the question, and the picture shows in the scene." : "These questions have no pictures."
        };
        public override string[] PastPapers => new[] { $"GEC 2026 P{paper}, question {(brief ? 2 : 1)}" };
        public override string Model => "The pictures are drawn to scale, but don't measure them. Calculate.";

        protected override void Build()
        {
            Scene.Room = "FunctionsWall"; var (choices, shorts) = Grade9Paper.Questions(paper, Seed); int n = 0;
            foreach (var item in brief ? shorts : choices) Questions.Add(Ask(item, item.Draw(Random), ++n));
            if (pictures.Count == 0) { var empty = new BankFigure(Scene, 0); empty.Axes(); pictures.Add(empty); } else shown = 1;
            Read("Picture", () => shown == 0 ? "none" : $"{shown}"); Message = "";
        }

        Question Ask(BankItem item, BankDraft d, int n)
        {
            var q = new Question { Number = $"1.{n}", Concept = item.Concept, Marks = 1, Level = item.Level, Ask = d.Ask }; var wrong = d.Wrong.Where(w => w.help != "").ToArray();
            if (brief)
            {
                q.Reply = d.Reply; q.Unit = d.Unit; q.Working = () => new[] { d.Why };
                foreach (var (text, help) in wrong) q.Slips.Add(new Slip { Code = Code(help, wrong), Typed = () => text, Help = help });
            }
            else { q.Options = d.Options; q.Why = d.Why; for (int i = 0; i < Math.Min(3, d.Wrong.Length); i++) if (d.Wrong[i].help != "") q.Slips.Add(new Slip { Code = Code(d.Wrong[i].help, wrong), Option = i + 1, Help = d.Wrong[i].help }); }
            if (d.See == null) return q;
            var f = new BankFigure(Scene, pictures.Count + 1); pictures.Add(f); d.See(f); string id = "picture-" + f.Number; Action look = () => { shown = f.Number; Message = $"This is picture {f.Number}."; };
            Button(id, "Show picture " + f.Number, look); q.Uses = new[] { id }; q.Show = look; q.Ask = q.Ask.Replace("the picture", "picture " + f.Number); return q;
        }
        static string Code(string help, (string text, string help)[] all) => "known-mistake-" + (Array.FindIndex(all, w => w.help == help) + 1);

        protected override void Pose(double dt) { foreach (var f in pictures) f.Show(f.Number == shown); }
    }
}
