using System;
using System.Linq;

namespace Quest.Lab
{
    /// <summary>The topics of Grade 8 Mathematics, in the order of the 2027 ATP, with the term that teaches each one.</summary>
    public static class Grade8Topic
    {
        public const string Whole = "Whole numbers", Money = "Ratio, rate and money", Integers = "Integers, squares and roots", Fractions = "Fractions and decimals", Patterns = "Patterns and rules",
            Exponents = "Exponents", Expressions = "Algebraic expressions", Equations = "Equations", Graphs = "Functions and graphs",
            Data = "Data and probability", Lines = "Angles and straight lines", Shapes = "Triangles and quadrilaterals",
            Pythagoras = "Theorem of Pythagoras", Area = "Area and perimeter", Solids = "Surface area and volume", Moves = "Transformations";
        static readonly (string topic, int term)[] all =
        {
            (Money, 1), (Whole, 1), (Integers, 1), (Fractions, 1), (Patterns, 1), (Exponents, 2), (Expressions, 2), (Equations, 2), (Graphs, 2),
            (Data, 3), (Lines, 3), (Shapes, 3), (Pythagoras, 4), (Area, 4), (Solids, 4), (Moves, 4)
        };
        public static readonly string[] All = all.Select(x => x.topic).ToArray();
        public static bool Has(string topic) => Array.IndexOf(All, topic) >= 0;
        /// <summary>The school term, 1 to 4.</summary>
        public static int TermOf(string topic) => all.First(x => x.topic == topic).term;
        /// <summary>Most provinces put numbers and algebra in Paper 1, and geometry, measurement and data in Paper 2.</summary>
        public static int PaperOf(string topic) => TermOf(topic) <= 2 ? 1 : 2;
    }

    /// <summary>A concept activity or investigation for Grade 8. Topic is one of Grade8Topic. See docs/mathematics-grade-8-plan.md.</summary>
    public abstract class Grade8Activity : MathsActivity
    {
        public sealed override int SchoolGrade => 8;
        public override Kind Kind => Kind.Informal;
    }

    /// <summary>A problem of the kind asked in Grade 8 November papers.</summary>
    public abstract class Grade8Problem : MathsProblem
    {
        public sealed override int SchoolGrade => 8;
        public override string[] Method => new[] { "Read the problem.", "Move the scene and look at it from all sides.", "Work on paper, as in the exam. Then type or build your answers.", "Press Show me to see what a question is about." };
        /// <summary>Adds a question with its number, such as 1.2.</summary>
        protected Question Add(string number, Question q, System.Action prove = null) { q.Number = number; q.Prove = prove; Questions.Add(q); return q; }
    }

    /// <summary>Everything for Grade 8 Mathematics, in the order of the ATP: the activities of a topic, and then its problems.</summary>
    public static class Grade8Lab
    {
        public static readonly Func<Experiment>[] All = new Func<Experiment>[]
        {
            // Term 1
            () => new JuiceRatio(), () => new PriceTag(), () => new HirePurchase(), () => new TaxiTrip(),
            () => new TuckShop(), () => new SchoolTrip(),
            () => new EqualPieces(), () => new FoodParcels(),
            () => new ZeroPairs(), () => new RootTiles(), () => new MineLift(),
            () => new SlabOfSlab(), () => new DecimalZoom(), () => new WaterTank(),
            () => new MatchPattern(), () => new GardenPaving(),
            // Term 2
            () => new PowerChain(), () => new BigNumbers(), () => new SpaceNumbers(),
            () => new ExpressionTiles(), () => new FieldExpression(), () => new TermTowers(),
            () => new BalanceSteps(), () => new StoryBars(), () => new FenceEquation(),
            () => new NumberMachine(), () => new JourneyGraph(), () => new ShopJourney(), () => new PlotRule(),
            // Term 3
            () => new FairShare(), () => new MarbleBag(), () => new GoalScores(), () => new TravelSurvey(),
            () => new CrossingLines(), () => new ParallelStreets(), () => new AngleHunt(), () => new BridgeAngles(), () => new ParkPaths(),
            () => new TornCorners(), () => new TwoSticks(), () => new SizeCopies(), () => new KiteFrame(), () => new LoadingRamps(),
            // Term 4
            () => new SquaresOnSides(), () => new MastCables(),
            () => new CutAndSlide(), () => new CircleSlices(), () => new RoundPond(), () => new WallToPaint(),
            () => new UnfoldBox(), () => new FillTheBox(), () => new SchoolTent(), () => new MoveTheShape(), () => new FlagMoves()
        };
    }
}
