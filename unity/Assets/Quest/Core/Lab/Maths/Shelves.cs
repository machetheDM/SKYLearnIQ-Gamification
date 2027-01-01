using System;
using System.Collections.Generic;
using System.Linq;

namespace Quest.Lab
{
    /// <summary>One topic of a grade's ATP. Paper is the exam paper that asks it, 1 or 2.</summary>
    public readonly struct ShelfTopic
    {
        public readonly string Name; public readonly int Paper;
        public ShelfTopic(string name, int paper) { Name = name; Paper = paper; }
    }

    /// <summary>
    /// The Mathematics lab of one grade below Grade 12: its topics in the order of its ATP, its own items, and the Grade 12 items that fit it as they are.
    /// A new grade needs one of these and a line in MathsShelves.All. The catalogue, the page, its own build and the tests read the rest from here.
    /// </summary>
    public sealed class MathsShelf
    {
        public int Grade; public ShelfTopic[] Topics;
        /// <summary>The items made for this grade. Each one says so with SchoolGrade, and its Topic is one of Topics.</summary>
        public Func<Experiment>[] Items = new Func<Experiment>[0];
        /// <summary>Grade 12 items of which every question suits this grade, each with the topic of this grade that it stands under.</summary>
        public Dictionary<string, string> Also = new Dictionary<string, string>();
        /// <summary>How the past papers of this grade may be written in an item, as a regular expression.</summary>
        public string PastPaper;
        /// <summary>What the page calls this lab.</summary>
        public string Field => MathsShelves.FieldOf(Grade);
        public bool Has(Experiment e) => e.SchoolGrade == Grade && e.Subject == "Mathematics" || Also.ContainsKey(e.Id);
        public string TopicOf(Experiment e) => Also.TryGetValue(e.Id, out var t) ? t : e.Topic;
        public int Order(string topic) => Array.FindIndex(Topics, t => t.Name == topic);
        public int PaperOf(string topic) { int i = Order(topic); return i >= 0 ? Topics[i].Paper : throw new ArgumentException($"There is no Grade {Grade} Mathematics topic " + topic); }
    }

    /// <summary>Where an item stands on one lab's list.</summary>
    public readonly struct Place
    {
        public readonly string Field, Topic; public readonly int Paper, Order;
        public Place(string field, string topic, int paper, int order) { Field = field; Topic = topic; Paper = paper; Order = order; }
    }

    public static class MathsShelves
    {
        public static readonly MathsShelf[] All = { Grade9Maths.Shelf };
        public static string FieldOf(int grade) => grade == 12 ? "Mathematics" : "Mathematics Grade " + grade;
        public static MathsShelf Of(int grade) => All.FirstOrDefault(s => s.Grade == grade) ?? throw new ArgumentException("There is no Mathematics shelf for Grade " + grade);
        public static int PaperOf(int grade, string topic) => grade == 12 ? MathsTopic.PaperOf(topic) : Of(grade).PaperOf(topic);
        /// <summary>Every list that shows this item, its own first. The items of one list stand in the order of Order, and then of the catalogue.</summary>
        public static IEnumerable<Place> Places(Experiment e)
        {
            if (e.Subject != "Mathematics") { yield return new Place("Physical Sciences", e.Topic, e.PaperNumber, 0); yield break; }
            if (e.SchoolGrade == 12) yield return new Place(FieldOf(12), e.Topic, e.PaperNumber, 0);
            foreach (var s in All) if (s.Has(e)) yield return new Place(s.Field, s.TopicOf(e), s.PaperOf(s.TopicOf(e)), s.Order(s.TopicOf(e)));
        }
    }
}
