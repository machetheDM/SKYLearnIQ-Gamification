using System;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>Ball-and-stick models of nine homologous series, with chain, positional and functional isomers. 1 ångström is about 0,8 units.</summary>
    public class MoleculeBuilder : OrganicExperiment
    {
        static readonly (string name, string group, string general, string shape)[] facts =
        {
            ("Alkane", "C–C only", "C<sub>n</sub>H<sub>2n+2</sub>", "The bonds around each carbon atom are tetrahedral, about 109,5° apart."), ("Alkene", "C=C", "C<sub>n</sub>H<sub>2n</sub>", "The bonds around each carbon atom of C=C are trigonal planar, about 120° apart."),
            ("Alkyne", "C≡C", "C<sub>n</sub>H<sub>2n−2</sub>", "The bonds around each carbon atom of C≡C are linear, 180° apart."), ("Haloalkane", "C–X (X is Cl)", "C<sub>n</sub>H<sub>2n+1</sub>X", "The bonds around each carbon atom are tetrahedral, about 109,5° apart."),
            ("Alcohol", "–OH", "C<sub>n</sub>H<sub>2n+1</sub>OH", "The bonds around each carbon atom are tetrahedral, about 109,5° apart."), ("Aldehyde", "–CHO", "C<sub>n</sub>H<sub>2n</sub>O", "The bonds around the carbon atom of C=O are trigonal planar, about 120° apart."),
            ("Ketone", "C=O inside", "C<sub>n</sub>H<sub>2n</sub>O", "The bonds around the carbon atom of C=O are trigonal planar, about 120° apart."), ("Carboxylic acid", "–COOH", "C<sub>n</sub>H<sub>2n</sub>O<sub>2</sub>", "The bonds around the carbon atom of C=O are trigonal planar, about 120° apart."),
            ("Ester", "–COO–", "C<sub>n</sub>H<sub>2n</sub>O<sub>2</sub>", "The bonds around the carbon atom of C=O are trigonal planar, about 120° apart.")
        };

        /// <summary>The functional group as a structural formula, as the papers ask for it. Z is an open bond to the rest of the molecule.</summary>
        public static readonly (string name, string code)[] Groups =
        {
            ("Alkanes have no functional group", ""), ("Carbon–carbon double bond", "ZC(Z)=C(Z)Z"), ("Carbon–carbon triple bond", "ZC#CZ"), ("Halogen atom (here Cl)", "ZC(Z)(Z)Cl"),
            ("Hydroxyl group", "ZO"), ("Formyl group", "ZC(=O)H"), ("Carbonyl group", "ZC(=O)Z"), ("Carboxyl group", "ZC(=O)O"), ("Ester group", "ZC(=O)OZ")
        };
        OrganicPage groupPage; Shape groupCard, groupRim; Sign groupName;

        LabChoice series, isomer;
        LabSlider carbons, place;
        MoleculeModel one, two;
        Sign nameOne, nameTwo;
        Prop table;
        Molecule first, second;
        double angle; bool turning = true;

        public override string Id => "molecule-builder";
        public override string Title => "Build organic molecules and their isomers";
        public override Kind Kind => Kind.Demonstration;
        public override string Aim => "See the shape, name and functional group of molecules from nine homologous series, and compare isomers.";
        public override string[] Method => new[]
        {
            "Choose a homologous series and the number of carbon atoms.",
            "Find the functional group. It glows yellow. Read the name and the condensed structural formula.",
            "Move the functional group or the double bond along the chain, and see how the name changes.",
            "Compare the molecule with an isomer. Drag the model to look at it from another side."
        };
        public override string Model => "The angles are the ideal ones. Real angles differ by a few degrees, and real atoms touch each other, so they fill the space between the sticks. Real molecules also twist about single bonds.";
        public override string[] DataSheet => new[] { "Black: carbon. White: hydrogen. Red: oxygen. Green: chlorine.", "Isomers have the same molecular formula but different structural formulae." };

        Homologous Type => (Homologous)series.Index;

        protected override void Build()
        {
            Scene.Room = "";
            Scene.Look(0, 3.1, 0, 14.5, 0, 7);
            table = Scene.Add("MoleculeStand");
            one = new MoleculeModel(Scene, 0.8); two = new MoleculeModel(Scene, 0.8);
            nameOne = Scene.Label("", 0, 0, 0, 0.42); nameTwo = Scene.Label("", 0, 0, 0, 0.42, "1D4ED8");
            groupRim = Scene.Shape("C026D3", 1, true).Panel(CardWide + 0.1, CardHigh + 0.1); groupCard = Scene.Shape("FFFFFF", 1, true).Panel(CardWide, CardHigh);
            groupPage = new OrganicPage(Scene); groupName = Scene.Label("", 0, 0, 0, 0.3, OrganicPage.GroupColour); groupName.Card = false;

            series = Choice("series", "Homologous series", facts.Select(f => f.name).ToArray(), () => { place.Set(Molecule.FirstPlace(Type)); Rebuild(); }); series.Index = 4;
            carbons = Slider("carbons", "Carbon atoms", 1, 6, 1, 3, "", Rebuild);
            place = Slider("place", "Position of the group", 1, 5, 1, 1, "", Rebuild);
            place.Format = v => Type == Homologous.Ester ? $"{Num(v)} C in the alcohol part" : "Carbon " + Num(v);
            place.Visible = () => Molecule.LastPlace(Type, N) > Molecule.FirstPlace(Type);
            isomer = Choice("isomer", "Compare with", new[] { "No isomer", "Chain isomer", "Positional isomer", "Functional isomer" }, Rebuild);
            Button("turn", "Stop turning", () => turning = !turning).Text = () => turning ? "Stop turning" : "Turn the model";
            Read("Functional group", () => facts[(int)Type].group);
            Read("General formula", () => facts[(int)Type].general);
            Read("Molecular formula", () => first.Formula);
            Questions_();
            Rebuild();
        }

        int N => (int)carbons.Value;
        const double CardWide = 3.4, CardHigh = 2.7;

        void Rebuild()
        {
            if (place == null || isomer == null) return;
            string said = "";
            if (N < Molecule.Least(Type)) { carbons.Value = Molecule.Least(Type); said = $"The smallest {facts[(int)Type].name.ToLowerInvariant()} has {N} carbon atoms. "; }
            int from = Molecule.FirstPlace(Type), to = Molecule.LastPlace(Type, N), p = (int)Clamp(place.Value, from, to);
            if (p < place.Value && place.Visible()) said = Type == Homologous.Ester ? "The acid part needs at least one carbon atom. " : "Further along, you would count from the other end, because the group gets the lowest number. ";
            place.Value = p;
            first = Molecule.Make(Type, N, p);
            second = null;
            if (isomer.Index == 1)
            {
                if (N >= Molecule.LeastBranched(Type)) { second = Type == Homologous.Ester ? Molecule.Ester(N - 1, 1, true) : Molecule.Make(Type, N, Molecule.FirstPlace(Type), true); if (Type == Homologous.Ester) first = Molecule.Make(Type, N, 1); else first = Molecule.Make(Type, N, from); place.Value = from; said = "Chain isomers have different carbon chains: one is straight and one is branched."; }
                else said = $"With so few carbon atoms, this {facts[(int)Type].name.ToLowerInvariant()} can't have a branched chain. Try {Molecule.LeastBranched(Type)} or more.";
            }
            else if (isomer.Index == 2)
            {
                if (Type == Homologous.Alkane) said = "An alkane has no functional group to move, so it has no positional isomers.";
                else if (Type == Homologous.Aldehyde || Type == Homologous.CarboxylicAcid) said = "This group is always at the end of the chain, so it has no other position.";
                else if (Type == Homologous.Ester) said = "Move the slider to share the carbon atoms differently between the two parts of the ester.";
                else if (to > from) { second = Molecule.Make(Type, N, p == from ? from + 1 : from); said = "Positional isomers have the same chain, but the group is on a different carbon atom."; }
                else said = "This chain is too short to put the group anywhere else. Add carbon atoms.";
            }
            else if (isomer.Index == 3)
            {
                var other = Type switch { Homologous.Aldehyde => Homologous.Ketone, Homologous.Ketone => Homologous.Aldehyde, Homologous.CarboxylicAcid => Homologous.Ester, Homologous.Ester => Homologous.CarboxylicAcid, _ => Type };
                if (other == Type) said = "Look for functional isomers in two pairs: aldehydes with ketones, and carboxylic acids with esters.";
                else if (N < Molecule.Least(other)) said = "Add carbon atoms. The other series needs a longer chain.";
                else { second = Molecule.Make(other, N, Molecule.FirstPlace(other)); said = "Functional isomers have the same atoms in different functional groups, so they belong to different homologous series."; }
            }
            else if (said == "") said = $"This is {first.Name}. {facts[(int)Type].shape}";
            Message = (said + (second != null ? $" Both molecules are {first.Formula}." : "")).Trim();

            one.Show(first); one.Visible = true;
            if (second != null) two.Show(second);
            two.Visible = second != null;
            nameOne.Text = first.Name + "\n" + first.Condensed; nameTwo.Text = second == null ? "" : second.Name + "\n" + second.Condensed;
            bool pair = second != null;
            // Show long molecules from a little further back.
            double reach = Math.Max(first.Atoms.Max(a => a.at.X), second?.Atoms.Max(a => a.at.X) ?? 0) * 0.8 + 0.5;
            double left = reach + CardWide + 0.6;   // the card with the functional group stands to the left of the molecule
            Scene.Look(-(CardWide + 0.6) / 2, pair ? 4.45 : 2.75, 0, Math.Max(pair ? 18.8 : 11.5, (left + reach) / 0.62), 0, 7);
            nameOne.At = pair ? new V3(0, 4.35, 0) : new V3(0, 0.75, -2.3); nameTwo.At = new V3(0, 0.3, -2.3);
            ShowGroup(reach, pair);
            heightOne = pair ? 6.35 : 2.95; heightTwo = 2.5;
        }
        double heightOne, heightTwo;

        /// <summary>The structural formula of the functional group on a card beside the molecule, with its name.</summary>
        void ShowGroup(double reach, bool pair)
        {
            var (name, code) = Groups[(int)Type]; double x = -(reach + 0.4 + CardWide / 2), y = pair ? 4.4 : 3.0, z = 0;
            groupCard.At = new V3(x, y, z); groupRim.At = new V3(x, y, z + 0.03);
            groupName.Text = name.Replace("–carbon ", "–carbon\n").Replace(" (here", "\n(here"); groupName.At = new V3(x, y + CardHigh / 2 - (groupName.Text.Contains("\n") ? 0.45 : 0.3), z - 0.05);
            if (code != "") { groupPage.Show(new OrganicStructure(code), new V3(x, y - 0.3, z - 0.02), CardWide - 0.4, CardHigh - 1.0, 0.95); groupPage.Visible = true; } else groupPage.Visible = false;
        }
        /// <summary>For the tests: the functional group of each series, drawn.</summary>
        public static OrganicStructure GroupDrawing(Homologous s) => Groups[(int)s].code == "" ? null : new OrganicStructure(Groups[(int)s].code);

        protected override void Tick(double dt)
        {
            if (turning) angle += dt * 14;
            // Rock to and fro, so that the chain never points straight at the viewer for long.
            double yaw = 42 * Math.Sin(angle * Math.PI / 180 * 2.2);
            one.Put(new V3(0, heightOne, 0), new V3(-12, yaw, 0)); two.Put(new V3(0, heightTwo, 0), new V3(-12, yaw, 0));
            table["Top"].Turn = new V3(0, yaw, 0);
        }

        void Questions_()
        {
            Ask("Homologous series", 1, "A hydrocarbon has the molecular formula C₅H₁₀ and decolourises bromine water. To which homologous series does it belong?",
                "Five carbon atoms with ten hydrogen atoms fit CₙH₂ₙ, and the quick reaction shows a double bond.", "Alkenes", ("Alkanes", "", ""), ("Alkynes", "", ""), ("Alcohols", "", ""));
            Ask("IUPAC names", 2, "Write the IUPAC name of CH₃CH₂CH(Cl)CH₃.", "The longest chain has 4 carbon atoms. Count from the end nearest to the chlorine, so the chlorine is on carbon 2.",
                "2-chlorobutane", ("3-chlorobutane", "numbered-from-wrong-end", "Count from both ends. Which end gives the chlorine the lower number?"), ("2-chlorobutene", "ane-ene", "Look for a double bond. Is there one?"), ("1-chloro-1-methylpropane", "longest-chain", "Find the longest chain of carbon atoms. It may turn a corner."));
            Ask("Functional isomers", 2, "Which compound is a functional isomer of propanoic acid, CH₃CH₂COOH?", "Both are C₃H₆O₂. One is a carboxylic acid and the other is an ester.",
                "Methyl ethanoate, CH₃COOCH₃", ("Ethyl ethanoate, CH₃COOCH₂CH₃", "atoms-not-counted", "Count the carbon atoms in both molecules."), ("Propanal, CH₃CH₂CHO", "atoms-not-counted", "Count the oxygen atoms in both molecules."), ("Propan-1-ol, CH₃CH₂CH₂OH", "atoms-not-counted", "Count the oxygen atoms in both molecules."));
            Questions.Add(new Question
            {
                Concept = "Chain isomers", Marks = 2, Within = 0, Ask = "How many different structures have the molecular formula C₅H₁₂?", Answer = () => 3, Unit = "",
                Slips = { new Slip { Code = "missed-double-branch", Value = () => 2, Help = "Try a chain of three carbon atoms with two methyl groups." }, new Slip { Code = "same-molecule-twice", Value = () => 4, Help = "Two of your structures may be the same molecule, turned around. Name each one to check." } },
                Working = () => new[] { "Pentane: CH₃CH₂CH₂CH₂CH₃", "2-methylbutane: CH₃CH₂CH(CH₃)CH₃", "2,2-dimethylpropane: C(CH₃)₄" }
            });
            Ask("Shape", 1, "In which molecule do all the atoms lie in one straight line?", "Each carbon atom of ethyne has a triple bond and one single bond. These two point in opposite directions.",
                "Ethyne, HC≡CH", ("Ethene, H₂C=CH₂", "", ""), ("Ethane, CH₃CH₃", "", ""), ("Methanol, CH₃OH", "", ""));
        }
    }
}
