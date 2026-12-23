using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Quest
{
    /// <summary>Numbers and units as printed in NSC papers: 2 500 and 0,1.</summary>
    public static class Text
    {
        public const string V = "m·s⁻¹", P = "kg·m·s⁻¹";
        const string Nbsp = "\u00a0";

        public static string Num(double n, int places = 2)
        {
            var rounded = Math.Round((decimal)Math.Abs(n), places, MidpointRounding.AwayFromZero);
            var parts = rounded.ToString("0.####", CultureInfo.InvariantCulture).Split('.');
            var whole = Regex.Replace(parts[0], @"\B(?=(\d{3})+$)", Nbsp);
            return (n < 0 ? "−" : "") + whole + (parts.Length > 1 ? "," + parts[1] : "");
        }

        public static string Signed(double n, int places = 2) => (n > 0 ? "+" : "") + Num(n, places);

        /// <summary>Keeps a number and its unit on one line.</summary>
        public static string Tie(string text) => Regex.Replace(text, @"(\d) (?=(kg|m|N|s|J)\b)", "$1" + Nbsp);
    }
}
