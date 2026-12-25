using System;
using System.Collections.Generic;

namespace Quest.Lab
{
    /// <summary>Something the learner can set or press.</summary>
    public abstract class LabControl
    {
        public string Id = "", Label = "";
        public Func<bool> Enabled = () => true, Visible = () => true;
        /// <summary>The learner works it by tapping something in the scene, so the panel doesn't show it.</summary>
        public bool InScene;
    }

    public class LabSlider : LabControl
    {
        public double Min, Max, Step, Value;
        public string Unit = "";
        public Func<double, string> Format;
        public Action Changed = () => { };
        public string Text => Format != null ? Format(Value) : Quest.Text.Num(Value) + (Unit == "" ? "" : " " + Unit);
        public void Set(double v)
        {
            v = Math.Round(Math.Min(Max, Math.Max(Min, Min + Math.Round((v - Min) / Step) * Step)), 6);
            if (v == Value) return;
            Value = v; Changed();
        }
    }

    public class LabChoice : LabControl
    {
        public string[] Options = new string[0];
        public int Index;
        public string Picked => Options[Index];
        public Action Changed = () => { };
        public void Set(int i) { if (i < 0 || i >= Options.Length || i == Index) return; Index = i; Changed(); }
    }

    public class LabButton : LabControl
    {
        public Action Press = () => { };
        /// <summary>The label may change, for example from Start to Stop.</summary>
        public Func<string> Text;
        public string Caption => Text != null ? Text() : Label;
        /// <summary>Highlights the step the learner most likely wants next.</summary>
        public bool Main;
    }

    /// <summary>A live value from an instrument.</summary>
    public class Reading
    {
        public string Name = "";
        public Func<string> Value = () => "";
    }

    /// <summary>One table cell: a number, or an observation in words.</summary>
    public struct Cell
    {
        public double Number;
        public string Text;
        public static implicit operator Cell(double n) => new Cell { Number = n };
        public static implicit operator Cell(string t) => new Cell { Text = t };
    }

    public class Column
    {
        public readonly string Name, Unit;
        public readonly int Places;
        public Column(string name, string unit = "", int places = 2) { Name = name; Unit = unit; Places = places; }
        public string Heading => Unit == "" ? Name : $"{Name} ({Unit})";
    }

    public class Table
    {
        public Column[] Columns = new Column[0];
        public readonly List<Cell[]> Rows = new List<Cell[]>();
        public int MaxRows = 10;
        /// <summary>Rows needed before the questions open.</summary>
        public int Needed = 3;

        /// <summary>A cell as printed: always with the column's decimals, as a learner should record it.</summary>
        public string Show(int row, int column)
        {
            var c = Rows[row][column];
            if (c.Text != null) return c.Text;
            int places = Columns[column].Places;
            string s = Quest.Text.Num(c.Number, places);
            if (places <= 0) return s;
            int comma = s.IndexOf(',');
            if (comma < 0) { s += ","; comma = s.Length - 1; }
            return s.PadRight(comma + 1 + places, '0');
        }

        /// <summary>The numbers in one column, by its name.</summary>
        public List<double> Numbers(string name)
        {
            int c = Array.FindIndex(Columns, x => x.Name == name);
            if (c < 0) throw new ArgumentException("There is no column " + name);
            var all = new List<double>();
            foreach (var r in Rows) if (r[c].Text == null) all.Add(r[c].Number);
            return all;
        }
    }
}
