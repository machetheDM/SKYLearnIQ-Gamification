using System;
using static Quest.Text;

namespace Quest
{
    /// <summary>Grade 12 momentum and impulse: five missions worth 20 marks, each with four number sets.</summary>
    public static class MomentumMissions
    {
        public const string Topic = "Momentum and Impulse";
        public const int Sets = 4;

        public static Mission[] ForSet(int set) => new Mission[]
        {
            new[] { new SensorMission(1800, 10, 70, 30000), new SensorMission(1950, 15, 70, 45000),
                    new SensorMission(1980, 6, 70, 24000), new SensorMission(1900, 10, 60, 20000) }[set],
            new[] { new BounceMission(2500, 12, 2), new BounceMission(2000, 10, 3),
                    new BounceMission(3000, 8, 2), new BounceMission(2400, 15, 5) }[set],
            new[] { new CrumpleMission(2500, 12, 300000), new CrumpleMission(2400, 15, 300000),
                    new CrumpleMission(2000, 10, 250000), new CrumpleMission(3000, 10, 200000) }[set],
            new[] { new WreckMission(2500, 12, 1250), new WreckMission(2400, 15, 1200),
                    new WreckMission(3000, 12, 1000), new WreckMission(2000, 14, 800) }[set],
            new[] { new HeadOnMission(2500, 10, 2000, -5, 2), new HeadOnMission(3000, 6, 1500, -6, -2),
                    new HeadOnMission(3000, 8, 2000, -7, 0), new HeadOnMission(2000, 8, 2000, -4, -4) }[set]
        };
    }

    /// <summary>p = mv, with the passengers' mass included.</summary>
    public class SensorMission : Mission
    {
        readonly double empty, count, each, target;
        double Mass => empty + count * each;

        public SensorMission(double empty, double count, double each, double target)
        { this.empty = empty; this.count = count; this.each = each; this.target = target; }

        public override string Id => "momentum";
        public override string Title => "Hit the sensor";
        public override string Concept => "Momentum";
        public override int Marks => 3;
        public override string BoardLabel => "Momentum at impact";
        public override Control Control => new Control { Label = "Launch speed", Unit = V, Min = 2, Max = 25, Step = 0.5, Start = 5 };
        public override double Answer => target / Mass;
        public override string Brief => $"The barrier sensor must be checked at a momentum of exactly {Num(target)} {P}. Choose how fast to launch the loaded taxi.";
        public override string[][] Given => new[] { Row("Empty taxi", Num(empty) + " kg"), Row("Test dummies", $"{count} × {each} kg"), Row("Momentum needed", $"{Num(target)} {P}") };

        public override Crash Run(double a) => new Crash
        { Kind = CrashKind.Wall, M1 = Mass, V1 = a, U1 = 0, ContactTime = 0.09, BoardValue = Num(Mass * a, 0), BoardUnit = P };

        public override Verdict Judge(double a, string pick)
        {
            string got = Num(Mass * a, 0) + " " + P;
            if (Near(a, Answer, 0.01)) return Right("Sensor checked", $"{Num(Mass)} kg at {Num(a)} {V} gives exactly {got}.");
            if (Near(a, target / empty, 0.26)) return Wrong("empty-mass", "Too much momentum", $"The sensor read {got}. It looks like you used the empty taxi. The dummies move too, so their mass counts.");
            return a > Answer
                ? Wrong("too-fast", "Too much momentum", $"The sensor read {got}. Momentum is mass × velocity, so launch slower.")
                : Wrong("too-slow", "Too little momentum", $"The sensor read {got}. Momentum is mass × velocity, so launch faster.");
        }

        public override string[] Working => new[]
        {
            $"m = {Num(empty)} + {count}({each}) = {Num(Mass)} kg", "p = mv",
            $"{Num(target)} = ({Num(Mass)})v", $"v = {Num(Answer)} {V}"
        };
    }

    /// <summary>Change in momentum when the direction reverses.</summary>
    public class BounceMission : Mission
    {
        readonly double m, before, back;

        public BounceMission(double m, double before, double back) { this.m = m; this.before = before; this.back = back; }

        public override string Id => "impulse";
        public override string Title => "Catch the bounce";
        public override string Concept => "Change in momentum";
        public override int Marks => 4;
        public override string BoardLabel => "Change in momentum";
        public override string Note => "Right is positive.";
        public override Control Control => new Control { Label = "Change in momentum", Unit = P, Min = -60000, Max = 60000, Step = 1000, Start = 0, Signed = true };
        public override double Answer => m * (-back - before);
        public override string Brief => $"This time the barrier is rubber. The taxi hits it at {Num(before)} {V} and bounces straight back at {Num(back)} {V}. Set the recorder to the taxi's change in momentum.";
        public override string[][] Given => new[] { Row("Taxi", Num(m) + " kg"), Row("Before", $"{Num(before)} {V} right"), Row("After", $"{Num(back)} {V} left") };

        public override Crash Run(double a) => new Crash
        { Kind = CrashKind.Bounce, M1 = m, V1 = before, U1 = -back, ContactTime = 0.15, BoardValue = Num(Answer), BoardUnit = P };

        public override Verdict Judge(double a, string pick)
        {
            if (Near(a, Answer, 1)) return Right("Recorder matched", $"The taxi's momentum changed by {Num(Answer)} {P}. The minus sign means the push was to the left.");
            if (Near(a, -Answer, 1)) return Wrong("sign", "Right size, wrong direction", "The barrier pushes the taxi to the left, and right is positive. What does that do to the sign?");
            if (Near(Math.Abs(a), m * (before - back), 1)) return Wrong("ignored-bounce", "The bounce was missed", $"You treated both velocities as if they pointed the same way. After the bounce the velocity is −{Num(back)} {V}.");
            if (Near(Math.Abs(a), m * before, 1)) return Wrong("stopped-only", "The taxi did more than stop", $"That is only enough to stop it. The barrier also threw it back at {Num(back)} {V}.");
            return Wrong("other", "Recorder missed it", "Work out final momentum minus initial momentum, and give the velocity after the bounce a minus sign.");
        }

        public override string[] Working => new[]
        {
            "Δp = mv<sub>f</sub> − mv<sub>i</sub>", $"= ({Num(m)})(−{Num(back)}) − ({Num(m)})({Num(before)})",
            $"= {Num(Answer)} {P}", $"= {Num(-Answer)} {P} to the left"
        };
    }

    /// <summary>The same impulse over a longer time gives a smaller force.</summary>
    public class CrumpleMission : Mission
    {
        readonly double m, v, limit;

        public CrumpleMission(double m, double v, double limit) { this.m = m; this.v = v; this.limit = limit; }

        public override string Id => "crumple";
        public override string Title => "Build the crumple zone";
        public override string Concept => "Impulse, force and time";
        public override int Marks => 4;
        public override string BoardLabel => "Net force on taxi";
        public override Control Control => new Control { Label = "Stopping time", Unit = "s", Min = 0.02, Max = 0.3, Step = 0.01, Start = 0.03 };
        public override double Answer => m * v / limit;
        public override string Brief => $"Now save the passengers. The taxi hits solid concrete and stops. Set how long the crumple zone takes to fold, so the net force is no more than {Num(limit)} N. Use the shortest safe time: a longer zone costs more.";
        public override string[][] Given => new[] { Row("Loaded taxi", Num(m) + " kg"), Row("Speed at impact", $"{Num(v)} {V}"), Row("Largest safe force", Num(limit) + " N") };
        public override double? Zone(double a) => v * a / 2;
        bool TooDeep(double a) => v * a / 2 > Crash.Nose + 1e-9;

        public override Crash Run(double a) => new Crash
        {
            Kind = CrashKind.Wall, M1 = m, V1 = v, U1 = 0, ContactTime = a, SafeLimit = limit, BoardValue = Num(m * v / a, 0), BoardUnit = "N",
            Hurt = m * v / a > limit * 1.0001 || TooDeep(a)
        };

        public override Verdict Judge(double a, string pick)
        {
            string force = Num(m * v / a, 0) + " N";
            if (a < Answer - 1e-9) return Wrong("too-short", "Too stiff: the passengers are hurt", $"The net force was {force}. The taxi must lose the same momentum either way, so spread it over a longer time.");
            if (a <= Answer + 0.0101) return Right("Everyone walks away", $"Stopping in {Num(a)} s keeps the net force at {force}.");
            if (TooDeep(a)) return Wrong("too-long", "The zone folded into the driver", $"The force was only {force}, but the zone needed {Num(v * a / 2)} m and the taxi has {Num(Crash.Nose)} m. Try a shorter time.");
            return Wrong("not-shortest", "Safe, but longer than it needs to be", $"The net force was {force}, well under the limit. Find the time where the force just reaches the limit.");
        }

        public override string[] Working => new[]
        {
            "F<sub>net</sub>Δt = Δp = mv<sub>f</sub> − mv<sub>i</sub>", $"(−{Num(limit)})Δt = 0 − ({Num(m)})({Num(v)})",
            $"Δt = {Num(m * v)} ÷ {Num(limit)}", $"Δt = {Num(Answer)} s"
        };
    }

    /// <summary>Conservation of momentum when two vehicles lock together.</summary>
    public class WreckMission : Mission
    {
        readonly double m1, v1, m2;

        public WreckMission(double m1, double v1, double m2) { this.m1 = m1; this.v1 = v1; this.m2 = m2; }

        public override string Id => "conservation";
        public override string Title => "Track the wreck";
        public override string Concept => "Conservation of momentum";
        public override int Marks => 4;
        public override Control Control => new Control { Label = "Drone speed", Unit = V, Min = 0, Max = 20, Step = 0.5, Start = 3 };
        public override double Answer => m1 * v1 / (m1 + m2);
        public override string Brief => "The taxi runs into the back of a parked car and the two lock together. Set the camera drone's speed so that it stays right above the wreck.";
        public override string[][] Given => new[] { Row("Taxi", $"{Num(m1)} kg at {Num(v1)} {V}"), Row("Parked car", Num(m2) + " kg"), Row("Friction", "Ignore it") };

        public override Crash Run(double a) => new Crash
        { Kind = CrashKind.Pair, M1 = m1, V1 = v1, U1 = Answer, M2 = m2, V2 = 0, U2 = Answer, ContactTime = 0.12, Drone = a };

        public override Verdict Judge(double a, string pick)
        {
            const string hint = "Total momentum before equals total momentum after. After the crash, the moving mass is taxi plus car.";
            if (Near(a, Answer, 0.01)) return Right("Drone locked on", $"The wreck moves at {Num(Answer)} {V}. More mass is moving, so it is slower, but the total momentum is still {Num(m1 * v1)} {P}.");
            if (Near(a, v1, 0.01)) return Wrong("unchanged", "The drone flew ahead", "That is the taxi's speed before the crash. Now the same momentum has to move the car's mass as well.");
            if (Near(a, v1 / 2, 0.01)) return Wrong("halved", "The drone lost the wreck", "The speed only halves if the two masses are equal. Use the total momentum and the total mass.");
            return a > Answer ? Wrong("too-fast", "The drone flew ahead", hint) : Wrong("too-slow", "The drone fell behind", hint);
        }

        public override string[] Working => new[]
        {
            "Σp<sub>before</sub> = Σp<sub>after</sub>", $"({Num(m1)})({Num(v1)}) + 0 = ({Num(m1)} + {Num(m2)})v",
            $"{Num(m1 * v1)} = {Num(m1 + m2)}v", $"v = {Num(Answer)} {V} to the right"
        };
    }

    /// <summary>Conservation of momentum with signs, then elastic or inelastic from kinetic energy.</summary>
    public class HeadOnMission : Mission
    {
        readonly double m1, v1, m2, v2, u1;

        public HeadOnMission(double m1, double v1, double m2, double v2, double u1)
        { this.m1 = m1; this.v1 = v1; this.m2 = m2; this.v2 = v2; this.u1 = u1; }

        double Before => Crash.Kinetic(m1, v1) + Crash.Kinetic(m2, v2);
        double After => Crash.Kinetic(m1, u1) + Crash.Kinetic(m2, Answer);
        public bool Elastic => Near(Before, After, 1);

        public override string Id => "collision";
        public override string Title => "Solve the head-on";
        public override string Concept => "Elastic and inelastic collisions";
        public override int Marks => 5;
        public override string Note => "Right is positive. Ignore friction.";
        public override string ChoiceLabel => "Type of collision";
        public override string[] Choices => new[] { "Elastic", "Inelastic" };
        public override Control Control => new Control { Label = "Bakkie's velocity after", Unit = V, Min = -15, Max = 15, Step = 0.5, Start = 0, Signed = true };
        public override double Answer => (m1 * v1 + m2 * v2 - m1 * u1) / m2;
        public override string Brief => "The taxi and a bakkie meet head-on. Both have test bumpers. The taxi's velocity after the crash is known. Set the drone to follow the bakkie, then decide what type of collision it was.";
        public override string[][] Given => new[] { Row("Taxi", $"{Num(m1)} kg at {Signed(v1)} {V}"), Row("Bakkie", $"{Num(m2)} kg at {Signed(v2)} {V}"), Row("Taxi afterwards", $"{Signed(u1)} {V}") };

        public override Crash Run(double a) => new Crash
        { Kind = CrashKind.Pair, OtherIsBakkie = true, M1 = m1, V1 = v1, U1 = u1, M2 = m2, V2 = v2, U2 = Answer, ContactTime = 0.12, Drone = a, Springy = Elastic };

        public override Verdict Judge(double a, string pick)
        {
            bool speedOk = Near(a, Answer, 0.01), typeOk = pick == (Elastic ? "Elastic" : "Inelastic");
            if (speedOk && typeOk)
                return Right("Case closed", $"The bakkie moves at {Signed(Answer)} {V}. Kinetic energy " +
                    (Elastic ? $"stayed at {Num(Before)} J, so the collision is elastic." : $"dropped from {Num(Before)} J to {Num(After)} J, so the collision is inelastic."));
            if (speedOk) return Wrong("type", "Velocity right, type wrong", "Momentum is conserved in both types. Compare the total kinetic energy before and after.");
            double wrongSign = (m1 * v1 - m2 * v2 - m1 * u1) / m2;
            string more = typeOk ? " The collision type is right." : "";
            if (Near(a, -Answer, 0.01) && Answer != 0) return Wrong("sign", "The drone flew the wrong way", "The size is right. Check which way the bakkie ends up moving." + more);
            if (Near(a, wrongSign, 0.01)) return Wrong("sign-before", "The drone lost the bakkie", "Before the crash the bakkie moves left, so its momentum is negative." + more);
            return Wrong("other", "The drone lost the bakkie", "Add the momenta before the crash, with signs. Take away the taxi's momentum after it, and the rest belongs to the bakkie." + more);
        }

        public override string[] Working => new[]
        {
            "Σp<sub>before</sub> = Σp<sub>after</sub>", $"({Num(m1)})({Num(v1)}) + ({Num(m2)})({Num(v2)}) = ({Num(m1)})({Num(u1)}) + ({Num(m2)})v",
            $"v = {Signed(Answer)} {V}", $"ΣE<sub>k</sub> before = {Num(Before)} J", $"ΣE<sub>k</sub> after = {Num(After)} J", Elastic ? "Equal, so elastic" : "Not equal, so inelastic"
        };
    }
}
