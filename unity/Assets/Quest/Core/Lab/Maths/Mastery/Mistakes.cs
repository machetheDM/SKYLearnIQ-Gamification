using System.Collections.Generic;

namespace Quest.Lab
{
    /// <summary>
    /// Says in plain words what a mistake was. The codes here are those that the marking gives by itself, in Reply, Steps, Gaps and Question. Any other
    /// code belongs to a Slip or a Check, which has its own Help.
    /// </summary>
    public static class Mistakes
    {
        static readonly Dictionary<string, string> General = new Dictionary<string, string>
        {
            ["rounded"] = "You gave a rounded number where the exact value was asked, or you rounded before the end.",
            ["rounded-early"] = "You rounded too early. Keep all the digits in your calculator, and round only the last answer.",
            ["sign"] = "The number was right, but the sign was wrong. Check each minus sign.",
            ["swapped"] = "You swapped the two coordinates. The x-coordinate comes first.",
            ["one-coordinate"] = "One coordinate was right and the other one was wrong.",
            ["no-solution"] = "You said that there is no answer, but there was one.",
            ["extra-value"] = "You kept a value that did not belong. Test every value in the question.",
            ["value-missing"] = "You did not find all the values. Look for another one before you stop.",
            ["one-value-wrong"] = "Some of your values were right, and at least one was wrong.",
            ["nothing-left"] = "You joined two conditions with \"and\", but no number can do both. Look if it must be \"or\".",
            ["end-points"] = "The numbers were right, but not the end points. Ask if each end belongs to the answer: is it < or ≤?",
            ["wrong-side"] = "The numbers were right, but you chose the wrong part of the number line. Test a number in your answer.",
            ["no-period"] = "You gave single angles. A general solution also needs + k times the period.",
            ["extra-solution"] = "Some of your angles did not belong. Check the period.",
            ["solution-missing"] = "Some angles were missing. Look for the second family of angles, and check the period.",
            ["one-family-wrong"] = "Some of your angles were right, and some were wrong. Check each family of angles.",
            ["not-fully"] = "You factorised, but you stopped too early. Look at every factor again: can it be factorised once more?",
            ["extra-line"] = "You used a line that does not belong in the solution.",
            ["line-missing"] = "You left out a line of the solution.",
            ["order"] = "The lines of the solution were not in the right order. Each line must follow from the lines before it.",
            ["gaps-wrong"] = "The gaps in the solution were filled in wrongly. Read the line before each gap.",
            ["some-gaps-wrong"] = "Some gaps in the solution were filled in wrongly. Read the line before each gap.",
            ["extra-option"] = "You chose an answer that did not belong.",
            ["option-missing"] = "Your choices were right, but you did not find all of them.",
            // only in a mock paper, where an answer has one try
            ["form"] = "Your answer was equal to the right one, but not in the form that the question asked for. Read how the answer must be written.",
            ["unreadable"] = "Your answer could not be read. Check the brackets and signs before you go on.",
            ["not-marked"] = "Your answer could not be marked. Compare it with the memo yourself.",
            ["follow-through"] = "Your method was right, but it began with an earlier answer that was wrong.",
        };

        public static bool IsGeneral(string code) => General.ContainsKey(code ?? "");

        /// <summary>A sentence for a mistake: its own help, or the sentence for a general code, or one that fits the level of the question.</summary>
        public static string Say(string code, string help, int level) =>
            !string.IsNullOrWhiteSpace(help) ? help : General.TryGetValue(code ?? "", out var text) ? text : ForLevel(level);

        /// <summary>For an answer that is wrong in a way that we don't know.</summary>
        static string ForLevel(int level) => level switch
        {
            1 => "The answer was wrong. This is something to know well: read it again and say it in your own words.",
            2 => "The answer was wrong. Practise the steps, and compare each line of your work with the memo.",
            3 => "The answer was wrong. There are a few steps here. Write each one down, and look for the first line that differs from the memo.",
            _ => "The answer was wrong. Begin with what you know and what is asked, and make a sketch. Then follow the memo line by line."
        };

        public const string Empty = "There was no answer. Try it, because a first step can earn marks.";
    }
}
