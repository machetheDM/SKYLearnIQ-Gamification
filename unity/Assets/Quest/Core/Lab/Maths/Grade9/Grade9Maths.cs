using System;
using System.Collections.Generic;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 9 Mathematics: the topics of the 2027 ATP in the order of the year, and the paper of the General Education Certificate that asks each one.
    /// See docs/mathematics-grade-9-plan.md and docs/atp-coverage-maths-grade-9.md.
    /// </summary>
    public static class Grade9Maths
    {
        public const string Numbers = "Whole numbers, ratio, rate and money", Integers = "Integers and fractions", Exponents = "Exponents", Patterns = "Numeric and geometric patterns",
            Functions = "Functions and relationships", Expressions = "Algebraic expressions", Equations = "Algebraic equations", Graphs = "Graphs",
            Lines = "Geometry of straight lines", Shapes = "Geometry of 2D shapes", Measurement = "Area, perimeter and Pythagoras", Data = "Data handling", Chance = "Probability",
            Objects = "3D objects, surface area and volume", Transformations = "Transformation geometry";

        public static readonly MathsShelf Shelf = new MathsShelf
        {
            Grade = 9,
            Topics = new[]
            {
                new ShelfTopic(Numbers, 1), new ShelfTopic(Integers, 1), new ShelfTopic(Exponents, 1), new ShelfTopic(Patterns, 1), new ShelfTopic(Functions, 1), new ShelfTopic(Expressions, 1), new ShelfTopic(Equations, 1),
                new ShelfTopic(Graphs, 1), new ShelfTopic(Lines, 2), new ShelfTopic(Shapes, 2), new ShelfTopic(Measurement, 2), new ShelfTopic(Data, 2), new ShelfTopic(Chance, 2), new ShelfTopic(Objects, 2), new ShelfTopic(Transformations, 2)
            },
            Also = new Dictionary<string, string> { ["algebra-tiles"] = Equations, ["many-tries"] = Chance },
            PastPaper = @"(GEC|Gauteng November|Eastern Cape November) 20\d\d( P[12])?",
            Items = new Func<Experiment>[]
            {
                () => new TileRows(),
                () => new MoneyGrows(),
                () => new ShareAndRate(),
                () => new IntegerSteps(),
                () => new ExponentStacks(),
                () => new PatternBuilder(),
                () => new GardenBeds(),
                () => new CutTheSquare(),
                () => new EquationBalance(),
                () => new LineGraphs(),
                () => new SquaresOnSides(),
                () => new NetsAndSolids(),
                () => new MoveTheShape(),
                () => new CrossedSticks(),
                () => new TwinTriangles(),
                () => new ScaledTriangles(),
                () => new CircleSlices(),
                () => new DataStory(),
                () => new AngleDetective(),
                () => new TriangleCorners(),
                () => new BridgeBars(),
                () => new PaperFold(),
                () => new WeddingTables(),
                () => new SheepKraal(),
                () => new HallChairs(),
                () => new TankGraphs(),
                () => new Playground(),
                () => new PaintedWall(),
                () => new RiverWidth(),
                () => new SewingMoney(),
                () => new MineLevels(),
                () => new TripCost(),
                () => new FarmTank(),
                () => new MealieRow(),
                () => new TwoBoxes(),
            }
        };
    }
}
