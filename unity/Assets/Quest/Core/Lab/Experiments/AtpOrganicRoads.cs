using System;
using System.Collections.Generic;
using System.Linq;

namespace Quest.Lab
{
    /// <summary>A road map: towns are homologous series, and roads are reactions. A road is grey until the learner has driven it.</summary>
    class AtpOrganicRoads
    {
        public const double TownHalf = 0.34;
        class Road { public V3 From, To; public Shape Tar; public Sign Number; public string Colour = ""; }
        readonly Scene scene; readonly Dictionary<string, (V3 at, double half)> towns = new Dictionary<string, (V3, double)>(); readonly List<Road> roads = new List<Road>();
        readonly Shape edge; readonly Prop taxi;
        public const string Tar = "64748B", Chosen = "2563EB";
        public int Count => roads.Count;

        /// <summary>The land of the map, and a sign for each town.</summary>
        public AtpOrganicRoads(Scene scene, double x, double y, double width, double height, params (string name, double x, double y, double width)[] put)
        {
            this.scene = scene;
            Flat("64748B", 0.09, (new V3(x - width / 2 - 0.05, y, 0), new V3(x + width / 2 + 0.05, y, 0), height / 2 + 0.05)); Flat("DDEBCF", 0.06, (new V3(x - width / 2, y, 0), new V3(x + width / 2, y, 0), height / 2));
            edge = Flat("FFFFFF", 0.02);
            Flat("166534", -0.02, put.Select(p => (new V3(p.x - p.width / 2, p.y, 0), new V3(p.x + p.width / 2, p.y, 0), TownHalf)).ToArray());
            Flat("FFFFFF", -0.03, put.Select(p => (new V3(p.x - p.width / 2 + 0.06, p.y, 0), new V3(p.x + p.width / 2 - 0.06, p.y, 0), TownHalf - 0.06)).ToArray());
            foreach (var p in put) { towns[p.name] = (new V3(p.x, p.y, 0), p.width / 2); scene.Label(p.name, p.x, p.y, -0.12, 0.25, "14532D"); }
            taxi = scene.Add("TaxiVan"); taxi.Scale = 0.095;
        }
        Shape Flat(string colour, double z, params (V3 a, V3 b, double half)[] strips)
        {
            var points = new List<V3>(); var tri = new List<int>(); foreach (var (a, b, half) in strips) OrganicArt.Line(points, tri, a, b, half);
            var s = scene.Shape(colour, 1, true).Set(points, tri); s.At = new V3(0, 0, z); return s;
        }

        /// <summary>A road from one town to another. Beside moves it to the left of its own direction. Mark is how far along it the number stands.</summary>
        public void Add(string from, string to, double beside, double mark = 0.45)
        {
            var (p, w) = towns[from]; var (q, v) = towns[to]; bool level = Math.Abs(p.Y - q.Y) < 0.01, upright = Math.Abs(p.X - q.X) < 0.4; if (upright) { q = new V3(p.X, q.Y, 0); }
            var d = (q - p).Unit; var n = new V3(-d.Y, d.X, 0) * beside; p = p + n; q = q + n; double length = (q - p).Length;
            bool Out(V3 at, V3 town, double half) => Math.Abs(at.X - town.X) > half + 0.05 || Math.Abs(at.Y - town.Y) > TownHalf + 0.05;
            double a = 0, b; while (!Out(p + d * a, towns[from].at, w)) a += 0.01; for (b = a; b < length && Out(p + d * b, towns[to].at, v);) b += 0.01;
            var r = new Road { From = p + d * a, To = p + d * b, Tar = scene.Shape(Tar, 1, true) }; r.Tar.At = new V3(0, 0, 0);
            // The road ends in an arrow head, so that its direction is clear.
            var points = new List<V3>(); var tri = new List<int>(); var side = new V3(-d.Y, d.X, 0); OrganicArt.Line(points, tri, r.From, r.To - d * 0.3, 0.1);
            int k = points.Count; points.AddRange(new[] { r.To, r.To - d * 0.34 + side * 0.2, r.To - d * 0.34 - side * 0.2 }); tri.AddRange(new[] { k, k + 1, k + 2 }); r.Tar.Set(points, tri);
            var mid = V3.Lerp(r.From, r.To, mark); roads.Add(r); r.Number = scene.Label(roads.Count.ToString(), mid.X, mid.Y, -0.1, 0.23, "334155");
            Line();
        }
        /// <summary>A white line down the middle of every road.</summary>
        void Line()
        {
            var points = new List<V3>(); var tri = new List<int>();
            foreach (var r in roads) { var d = (r.To - r.From).Unit; double length = (r.To - r.From).Length - 0.45; for (double x = 0.08; x + 0.12 < length; x += 0.26) OrganicArt.Line(points, tri, r.From + d * x, r.From + d * (x + 0.12), 0.016); }
            edge.Set(points, tri); edge.At = new V3(0, 0, -0.01);
        }

        /// <summary>Colour is the colour of its kind of reaction once the road is open, or null while it is closed.</summary>
        public void Paint(int road, string colour, bool chosen)
        {
            var r = roads[road]; string now = chosen ? Chosen : colour ?? Tar; if (r.Colour == now) return; r.Colour = now;
            r.Tar.Colour = now; r.Number.Colour = chosen ? "1D4ED8" : colour ?? "334155";
        }

        /// <summary>Puts the taxi on a road, seen from above. Along runs from 0 to 1.</summary>
        public void Drive(int road, double along, double shake = 0)
        {
            var r = roads[road]; var d = (r.To - r.From).Unit; taxi.At = V3.Lerp(r.From + d * 0.35, r.To - d * 0.3, along) + d * shake - new V3(0, 0, 0.1); taxi.Turn = Heading(d);
        }
        /// <summary>The turn of a car on a map: its front points along d, and its roof faces the viewer.</summary>
        public static V3 Heading(V3 d)
        {
            const double r = 180 / Math.PI; if (Math.Abs(d.Y) < 1e-4) d = new V3(d.X, 1e-4, 0); d = d.Unit;
            return new V3(-Math.Asin(d.X) * r, d.Y > 0 ? -90 : 90, d.Y > 0 ? 90 : -90);
        }
        public V3 TaxiAt => taxi.At;
    }
}
