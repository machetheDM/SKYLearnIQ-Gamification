using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.G8;

namespace Quest.Lab
{
    /// <summary>A price goes down by a percentage and up again by a percentage. The second percentage is of the new price, so equal percentages don't bring the price back.</summary>
    public class PriceTag : Grade8Activity
    {
        double price; int round; bool seen; (int down, int up)[] rounds; readonly HashSet<int> kept = new HashSet<int>(); LabSlider down, up; LabChoice guess; G8Towers towers; Shape line; double h1, h2;

        public override string Id => "g8-price-tag";
        public override string Title => "Down and up again";
        public override string Topic => Grade8Topic.Money;
        public override string Aim => "See what a percentage is a percentage of, and why 20% off and then 20% more does not bring a price back.";
        public override string[] Method => new[] { "The first tower is the price of a pair of soccer boots. Each block is 10% of it.", "Predict first: the price goes down, and then up by the same percentage. Is the last price the same?", "Show the towers, and record them.", "Then find the percentage that brings the price back to the start. Do two of these." };
        public override string Model => "Shops round their prices, often to end on 99 cents. Here every price is exact.";
        public override string[] DataSheet => new[] { "`20% = 20/100 = 0,2`", "Discount: the amount that comes off the price", "VAT in this lab: `15%` of the price without VAT", "Percentage profit `= \"profit\"/\"cost price\" * 100%`" };

        protected override void Build()
        {
            Scene.Room = "FinanceStreet"; price = 100 * From(Random, 4, 12); int first = Of(Random, 20, 30, 40, 10); var undo = new[] { (20, 25), (50, 100), (60, 150) }; if (Random.Next(2) == 0) Array.Reverse(undo); rounds = new[] { (first, first), undo[0], undo[1] };
            towers = new G8Towers(Scene, 3, 2.3, -0.6); line = Scene.Shape(Red, 1, true);
            guess = Choice("guess", "My prediction: the last price is", new[] { "lower", "the same", "higher" }); guess.Visible = () => round == 0 && !seen;
            down = Slider("down", "The price goes down by", 5, 80, 5, first, "%"); up = Slider("up", "Then the new price goes up by", 0, 200, 5, first, "%"); down.Enabled = () => round > 2; up.Enabled = () => round > 0;
            Button("show", "Show the towers", () => { seen = true; Message = $"The last price is {R(Last)}. {(guess.Index == 0 ? "Your prediction was right." : "Look at the red line: the last tower is lower.")} Why? Record it."; }, true).Visible = () => !seen;
            Button("next", "Next task", () => { round++; down.Set(rounds[Math.Min(2, round)].down); if (round < 3) { up.Set(rounds[round].down); Message = $"Task {round + 1}. The boots are {rounds[round].down}% cheaper now. Which increase brings the price back to {R(price)}?"; } else Message = "Try any two percentages."; }, true).Visible = () => kept.Contains(round) && round < 3;
            Read("First price", () => R(price)); Read("After the sale", () => R(Mid)); Read("Last price", () => seen ? R(Last) : "?");
            Formula = () => $"`{Exact.Num(price)} * {Ink(InkRed, Exact.Num(1 - down.Value / 100))}{(seen ? $" * {Ink(InkGreen, Exact.Num(1 + up.Value / 100))} = {Exact.Num(Last)}" : $" = {Exact.Num(Mid)}")}`";
            Table.Columns = new[] { new Column("First price", "R", 2), new Column("Down", "%", 0), new Column("Up", "%", 0), new Column("Last price", "R", 2) }; Table.Needed = 3;
            Message = $"The boots cost {R(price)}. In a sale they are {first}% cheaper. After the sale the new price goes up by {first}%. What will they cost? Predict first."; Ask();
        }
        double Mid => price * (100 - down.Value) / 100; double Last => Mid * (100 + up.Value) / 100; bool Back => Math.Abs(Last - price) < 0.005;
        protected override Cell[] Measure()
        {
            if (!seen) { Message = "Predict first, and then show the towers."; return null; }
            if (round < 3 && kept.Contains(round)) { Message = "You recorded this. Go to the next task."; return null; }
            if ((round == 1 || round == 2) && !Back) { Message = Last < price ? "The last tower is still too low. The new price is smaller, so the same percentage of it is a smaller amount." : "Now the last tower is too high."; return null; }
            kept.Add(round); Message = round == 0 ? "Recorded. Now bring a price back to the start." : round == 1 ? "Recorded. One more." : "Recorded. Answer the questions, or try your own percentages.";
            return new Cell[] { price, down.Value, up.Value, Last };
        }
        protected override void Tick(double dt)
        {
            double unit = 3.0 / price, m = Mid, l = seen ? Last : Mid; h1 = dt <= 0 ? m : Ease(h1, m, 7, dt); h2 = dt <= 0 ? l : Ease(h2, l, 7, dt);
            foreach (var t in towers.All) t.Parts.Clear(); for (int i = 0; i < 10; i++) towers[0].Parts.Add((Blue, price / 10 * unit));
            for (int i = 0; i < 10; i++) { towers[1].Parts.Add(("0EA5E9", h1 / 10 * unit)); towers[2].Parts.Add(("0EA5E9", h1 / 10 * unit)); } towers[1].Parts.Add(("FCA5A5", Math.Max(0, price - h1) * unit)); towers[2].Parts.Add(("10B981", Math.Max(0, h2 - h1) * unit));
            towers[0].Under = "first price"; towers[0].Above = R(price); towers[1].Under = $"{down.Value}% off"; towers[1].Above = R(m); towers[2].Under = seen ? $"then {up.Value}% more" : "then more"; towers[2].Above = seen ? R(Last) : "?"; towers.Draw();
            line.Visible = seen; line.Strips(new[] { (new V3(-3.2, 3.0, -1.25), new V3(3.2, 3.0, -1.25)) }, 2.5 * Scene.Pixel, new V3(0, 0, -1));
            PatternsParts.Frame(Scene, new V3(0, Math.Max(3, h2 * unit) / 2 + 0.05, -0.6), 7.6, Math.Max(3, h2 * unit) + 1.1, 0, 8); Scene.LowPitch = 2;
        }

        void Ask()
        {
            double p = 20 * From(Random, 12, 40), d = Of(Random, 15, 20, 25, 30, 35), off = p * d / 100;
            Questions.Add(Typed("Price after a discount", 2, 2, $"A jacket costs {R(p)}. There is a discount of {d}%. What do you pay?", Reply.Money(p - off), new[] { $"Discount: `{d}/100 * {p} = {Exact.Num(off)}`", $"`{p} - {Exact.Num(off)} = {Exact.Num(p - off)}`, so {R(p - off)}" }, () => Message = "You pay the price without the blocks that came off.", S("only-the-discount", Exact.Num(off), "That is the discount. What is left to pay?"), S("added", Exact.Num(p + off), "A discount makes the price lower."), S("took-off-rands", Exact.Num(p - d), $"{d}% is not {R(d)}. It is {d} hundredths of the price.")));
            double e = 20 * From(Random, 10, 60), vat = e * 0.15;
            Questions.Add(Typed("Price with VAT", 2, 2, $"A phone cover costs {R(e)} without VAT. VAT is 15%. What is the price with VAT?", Reply.Money(e + vat), new[] { $"VAT: `15/100 * {e} = {Exact.Num(vat)}`", $"`{e} + {Exact.Num(vat)} = {Exact.Num(e + vat)}`, so {R(e + vat)}" }, () => Message = "The price without VAT is 100%. How many percent is the price with VAT?", S("only-the-vat", Exact.Num(vat), "That is only the VAT. Add it to the price."), S("added-rands", Exact.Num(e + 15), "15% is not R15. It is 15 hundredths of the price.")));
            double cost = 50 * From(Random, 2, 10); int pr = Of(Random, 20, 25, 40, 50, 60); double sell = cost * (100 + pr) / 100;
            Questions.Add(Typed("Percentage profit", 3, 2, $"Thabo buys a cap for {R(cost)} and sells it for {R(sell)}. Calculate his profit as a percentage of the cost price.", Num(pr, "… %"), new[] { $"Profit: `{Exact.Num(sell)} - {Exact.Num(cost)} = {Exact.Num(sell - cost)}`", $"`{Exact.Num(sell - cost)}/{Exact.Num(cost)} * 100`", $"`= {pr}`%" }, () => Message = "Which price was there first? It is the 100%.",
                S("of-selling-price", Exact.Num(Math.Round((sell - cost) / sell * 100, 2)), "You divided by the selling price. The question asks for a percentage of the cost price."), S("rands", Exact.Num(sell - cost), "That is the profit in rand. What percentage of the cost price is it?")));
            Questions.Add(Pick("What the percentage is of", 2, 3, "A price drops by 30% and then rises by 30%. Why is the last price lower than the first price?", "The drop is 30% of the first price. The rise is 30% of the smaller price, so it is a smaller amount.", () => Message = "Compare the red part of the second tower with the green part of the third tower.",
                "The rise is 30% of a smaller price", ("30% up is always less than 30% down, for any number", "For the same number they are equal. Is it the same number here?"), ("The shop keeps the VAT", "VAT plays no part here. What is each 30% a percentage of?"), ("It is not lower, it is the same", "Try it with R100: first R70, and then 30% of R70 more.")));
            int o = Of(Random, 20, 25, 40, 10); double w = 100 * From(Random, 3, 12), sale = w * (100 - o) / 100;
            Questions.Add(Typed("The price before the discount", 3, 4, $"In a sale, {o}% is taken off every price. A bag costs {R(sale)} in the sale. What did it cost before?", Reply.Money(w), new[] { $"The sale price is `100% - {o}% = {100 - o}%` of the old price", $"`1% = {Exact.Num(sale)}/{100 - o} = {Exact.Num(w / 100)}`", $"`100% = {Exact.Num(w)}`, so {R(w)}" }, () => Message = $"The sale price is not the 100%. How many percent of the old price is it?",
                S("percentage-of-sale-price", Exact.Num(sale * (100 + o) / 100), $"You added {o}% of the sale price. The {o}% was taken from the old price, which was larger."), S("took-off-again", Exact.Num(sale * (100 - o) / 100), "The price before the sale was higher.")));
        }
    }
}
