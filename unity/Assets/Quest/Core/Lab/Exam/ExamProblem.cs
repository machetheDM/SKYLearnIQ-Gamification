using System;

namespace Quest.Lab
{
    /// <summary>
    /// A problem of the kind asked in the NSC papers, with a scene that the learner can run, stop and look around in while
    /// answering the questions. See docs/exam-authoring.md before writing one.
    /// </summary>
    public abstract class ExamProblem : Experiment
    {
        public sealed override Kind Kind => Kind.Exam;
        /// <summary>The problem as the learner reads it, one paragraph for each item. It is read after Build, so it can use this attempt's values.</summary>
        public abstract string[] Problem { get; }
        /// <summary>The problem for the screen. In a mock paper it names the questions by their numbers in the paper.</summary>
        public string[] Paragraphs => System.Linq.Enumerable.ToArray(System.Linq.Enumerable.Select(Problem, Numbered));
        /// <summary>Past questions with the same idea, such as "NSC November 2024 P1, question 3". The newest comes first.</summary>
        public abstract string[] PastPapers { get; }
        public override string[] Method => new[] { "Read the problem.", "Run the scene and look at it from all sides.", "Answer the questions. Press Show me to see the moment that a question is about." };

        // ---- the clock, for problems in which something moves
        /// <summary>The problem's own time.</summary>
        protected double Now { get; private set; }
        protected double End { get; private set; }
        protected bool Playing { get; private set; }
        LabSlider time; LabChoice pace;
        double rate = 1, stop;
        Func<bool> known = () => true;

        /// <summary>
        /// Adds Play, a speed choice and a time slider. Rate is how much of the problem's time passes in one second.
        /// Give known when a question asks for a time: the clock shows ? until it is true.
        /// </summary>
        protected void Timeline(double end, double rate = 1, string unit = "s", int places = 2, Func<bool> known = null)
        {
            this.rate = rate; this.known = known ?? (() => true); End = stop = end;
            var play = Button("play", "Play", () => { if (Playing) { Playing = false; return; } if (Now >= End - 1e-9) Now = 0; stop = End; Playing = true; }, true);
            play.Text = () => Playing ? "Pause" : Now <= 0 ? "Play" : Now >= End - 1e-9 ? "Play again" : "Carry on";
            pace = Choice("pace", "Speed of the picture", new[] { "Normal", "Slow", "Very slow" });
            time = Slider("time", "Time", 0, end, end / 200, 0, unit, () => { Now = Math.Min(End, time.Value); Playing = false; });
            time.Format = v => this.known() ? Quest.Text.Num(v, places) + " " + unit : "?";
        }

        /// <summary>Call this when the learner's choices change how long the problem lasts.</summary>
        protected void SetEnd(double end) { End = stop = end; time.Max = end; time.Step = end / 200; if (Now > end) Now = end; time.Value = Now; }

        /// <summary>For Question.Show and Question.Prove: stops the clock at a moment.</summary>
        protected Action Freeze(Func<double> at, string say, Action also = null) => () => { Playing = false; Now = Math.Max(0, Math.Min(End, at())); Message = say; also?.Invoke(); };
        /// <summary>For Question.Show and Question.Prove: plays from one moment to another, and stops there.</summary>
        protected Action Run(Func<double> from, Func<double> to, string say, Action also = null) => () => { Now = Math.Max(0, from()); stop = Math.Min(End, to()); Playing = true; Message = say; also?.Invoke(); };

        protected sealed override void Tick(double dt)
        {
            if (Playing)
            {
                Now += dt * rate * (pace.Index == 0 ? 1 : pace.Index == 1 ? 0.35 : 0.1);
                if (Now >= stop) { Now = stop; Playing = false; }
            }
            if (time != null) time.Value = Now;
            Pose(dt);
        }

        /// <summary>Put everything where it belongs at the time Now. dt is the real time that passed, for easing and small movements.</summary>
        protected abstract void Pose(double dt);

        /// <summary>A reading that stays hidden until a question is closed, so the scene doesn't answer it.</summary>
        protected void ReadAfter(Question question, string name, Func<string> value) => Read(name, () => question.Closed ? value() : "?");
    }
}
