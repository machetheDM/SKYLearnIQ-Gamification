using System;
using System.Collections.Generic;
using System.Globalization;

namespace Quest.Lab
{
    /// <summary>How wide the lab's fonts are, so that mathematics and labels can be laid out without a screen.</summary>
    public static partial class Widths
    {
        static readonly Dictionary<char, int> medium = Read(MediumTable), bold = Read(BoldTable);

        static Dictionary<char, int> Read(string table)
        {
            var all = new Dictionary<char, int>();
            foreach (var item in table.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries))
            {
                var parts = item.Split(':');
                foreach (var code in parts[1].Split(' ')) all[(char)int.Parse(code, NumberStyles.HexNumber)] = int.Parse(parts[0]);
            }
            return all;
        }

        /// <summary>The width of one line of text when its letters are 1 high.</summary>
        public static double Of(string text, bool heavy = false)
        {
            int sum = 0;
            foreach (char c in text) sum += (heavy ? bold : medium).TryGetValue(c, out int w) ? w : 600;
            return sum / 1000.0;
        }

        public static bool Has(char c) => medium.ContainsKey(c) && bold.ContainsKey(c);
    }
}
