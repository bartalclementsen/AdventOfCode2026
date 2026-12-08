using System.Text.RegularExpressions;

namespace AdventOfCode2026.Days.Day07;

public class Solver : SolverBase
{
    public override Answer Solve1(string[] input)
    {
        List<Marker> markers = BuildMarkers(input);
        AssignPoints(markers, "SHOVEL");

        var shovel = markers.First(m => m.Name == "SHOVEL");

        return shovel.Point?.ToString() ?? "Unknown";
    }

    private static void AssignPoints(List<Marker> markers, string lookingFor)
    {
        // Map Possible
        var target = markers.First(m => m.Name == lookingFor);
        while (target.Point == null)
        {
            var marker = markers.FirstOrDefault(m =>
                m.Point == null &&
                m.DistanceTo.Any(d => d.Key.Point != null)
            );

            if (marker != null)
            {
                var knownDistance = marker.DistanceTo.First(d => d.Key.Point != null);
                var toMarker = knownDistance.Key;
                var distance = knownDistance.Value;
                var knownPoint = toMarker.Point!;

                marker.Point = new Point(knownPoint.X + distance.X, knownPoint.Y + distance.Y);

                foreach (var m in marker.DistanceTo.Where(d => d.Key.Point == null))
                {
                    m.Key.Point = new Point(marker.Point.X - m.Value.X, marker.Point.Y - m.Value.Y);

                    if (m.Key.DistanceTo.ContainsKey(marker) == false)
                    {
                        m.Key.DistanceTo.Add(marker, new Point(distance.X * -1, distance.Y * -1));
                    }
                }

                foreach (var m in marker.Between)
                {
                    if (m.Item1.Point is null && m.Item2.Point is not null)
                    {
                        int x = m.Item2.Point.X;
                        int y = m.Item2.Point.Y;

                        Point p = new((x - marker.Point.X) * -1, (y - marker.Point.Y) * -1);
                        m.Item1.Point = new Point(marker.Point.X + p.X, marker.Point.Y + p.Y);
                    }
                    else if (m.Item1.Point is not null && m.Item2.Point is null)
                    {
                        int x = m.Item1.Point.X;
                        int y = m.Item1.Point.Y;

                        Point p = new((x - marker.Point.X) * -1, (y - marker.Point.Y) * -1);
                        m.Item2.Point = new Point(marker.Point.X + p.X, marker.Point.Y + p.Y);
                    }
                }

                continue;
            }

            marker = markers.FirstOrDefault(m =>
                m.Point == null &&
                m.Between.Any(b => b.Item1.Point != null && b.Item2.Point != null)
            );

            if (marker != null)
            {
                var between = marker.Between.First(b => b.Item1.Point != null && b.Item2.Point != null);
                var marker1 = between.Item1;
                var marker1Point = between.Item1.Point!;
                var marker2 = between.Item2;
                var marker2Point = between.Item2.Point!;

                marker.Point = new Point((marker2Point.X + marker1Point.X) / 2, (marker2Point.Y + marker1Point.Y) / 2);

                foreach (var m in marker.DistanceTo.Where(d => d.Key.Point == null))
                {
                    var point = new Point(marker.Point.X - m.Value.X, marker.Point.Y - m.Value.Y);
                    m.Key.Point = point;

                    if (m.Key.DistanceTo.ContainsKey(marker) == false)
                    {
                        m.Key.DistanceTo.Add(marker, new Point(m.Value.X * -1, m.Value.Y * -1));
                    }
                }

                foreach (var m in marker.Between)
                {
                    if (m.Item1.Point is null && m.Item2.Point is not null)
                    {
                        int x = m.Item2.Point.X;
                        int y = m.Item2.Point.Y;

                        Point p = new((x - marker.Point.X) * -1, (y - marker.Point.Y) * -1);
                        m.Item1.Point = new Point(marker.Point.X + p.X, marker.Point.Y + p.Y);
                    }
                    else if (m.Item1.Point is not null && m.Item2.Point is null)
                    {
                        int x = m.Item1.Point.X;
                        int y = m.Item1.Point.Y;

                        Point p = new((x - marker.Point.X) * -1, (y - marker.Point.Y) * -1);
                        m.Item2.Point = new Point(marker.Point.X + p.X, marker.Point.Y + p.Y);
                    }
                }

                continue;
            }

            foreach (var marker2 in markers.Where(m =>
                m.Point != null &&
                m.Between.Any(b => b.Item1.Point != null || b.Item2.Point != null)
            ))
            {
                foreach (var m in marker2.Between)
                {
                    if (m.Item1.Point is null && m.Item2.Point is not null)
                    {
                        int x = m.Item2.Point.X;
                        int y = m.Item2.Point.Y;

                        Point p = new((x - marker2.Point!.X) * -1, (y - marker2.Point.Y) * -1);
                        m.Item1.Point = new Point(marker2.Point.X + p.X, marker2.Point.Y + p.Y);
                    }
                    else if (m.Item1.Point is not null && m.Item2.Point is null)
                    {
                        int x = m.Item1.Point.X;
                        int y = m.Item1.Point.Y;

                        Point p = new((x - marker2.Point!.X) * -1, (y - marker2.Point.Y) * -1);
                        m.Item2.Point = new Point(marker2.Point.X + p.X, marker2.Point.Y + p.Y);
                    }
                }
            }

            foreach (var marker2 in markers.Where(m => m.Point != null && m.DistanceTo.Any(b => b.Key.Point is null)))
            {
                foreach (var m in marker2.DistanceTo.Where(d => d.Key.Point == null))
                {
                    var point = new Point(marker2.Point!.X - m.Value.X, marker2.Point.Y - m.Value.Y);
                    m.Key.Point = point;

                    if (m.Key.DistanceTo.ContainsKey(marker2) == false)
                    {
                        m.Key.DistanceTo.Add(marker2, new Point(m.Value.X * -1, m.Value.Y * -1));
                    }
                }
            }



            break;
        }
    }

    public override Answer Solve2(string[] input)
    {
        List<Marker> markers = BuildMarkers(input);
        AssignPoints(markers, "X");


        var remaining = markers.Where(p => p.Point is null);

        var v = markers.Where(m => m.DistanceTo.Count > 1);
        var v2 = markers.Where(m => m.Between.Count > 1);

        var x = markers.First(m => m.Name == "X");

        return x.Point?.ToString() ?? "unknown";
    }

    private List<Marker> BuildMarkers(string[] input)
    {
        List<Marker> markers = [];

        foreach (var pointInput in input)
        {
            var match = Regex.Match(pointInput, "([A-Z]+) is at (\\d+),(\\d+)");
            if (match.Success)
            {
                string name = match.Groups[1].Value;
                int x = int.Parse(match.Groups[2].Value);
                int y = int.Parse(match.Groups[3].Value);

                var marker = GetOrCreateMarker(markers, name);
                marker.Point = new Point(x, y);
            }

            var match2 = Regex.Match(pointInput, "([A-Z]+) is ([+,-]\\d+),([+,-]\\d+) from ([A-Z]+)");
            if (match2.Success)
            {
                string name = match2.Groups[1].Value;
                int x = int.Parse(match2.Groups[2].Value);
                int y = int.Parse(match2.Groups[3].Value);
                string from = match2.Groups[4].Value;

                var marker = GetOrCreateMarker(markers, name);
                var markerfrom = GetOrCreateMarker(markers, from);
                marker.DistanceTo.Add(markerfrom, new Point(x, y));
                markerfrom.DistanceTo.Add(marker, new Point(x * -1, y * -1));
            }

            var match3 = Regex.Match(pointInput, "([A-Z]+) is between ([A-Z]+) and ([A-Z]+)");
            if (match3.Success)
            {
                string name = match3.Groups[1].Value;
                string name2 = match3.Groups[2].Value;
                string name3 = match3.Groups[3].Value;

                var marker = GetOrCreateMarker(markers, name);
                var marker2 = GetOrCreateMarker(markers, name2);
                var marker3 = GetOrCreateMarker(markers, name3);
                marker.Between.Add(new Tuple<Marker, Marker>(marker2, marker3));
            }
        }

        return markers;
    }

    private Marker GetOrCreateMarker(List<Marker> markers, string name)
    {
        var marker = markers.FirstOrDefault(m => m.Name == name);
        if (marker == null)
        {
            marker = new Marker
            {
                Name = name,
            };
            markers.Add(marker);
        }

        return marker;
    }

    public class Marker : IEquatable<Marker?>
    {
        public required string Name { get; init; }

        public Point? Point { get; set; }

        public Dictionary<Marker, Point> DistanceTo { get; } = [];

        public List<Tuple<Marker, Marker>> Between { get; } = [];

        public override bool Equals(object? obj)
        {
            return Equals(obj as Marker);
        }

        public bool Equals(Marker? other)
        {
            return other is not null &&
                   Name == other.Name;
        }

        public override int GetHashCode()
        {
            return Name.GetHashCode();
        }

        public static bool operator ==(Marker? left, Marker? right)
        {
            return EqualityComparer<Marker>.Default.Equals(left, right);
        }

        public static bool operator !=(Marker? left, Marker? right)
        {
            return !(left == right);
        }

        public override string ToString()
        {
            return $"{Name} {Point}";

        }
    }

    public record Point(int X, int Y)
    {
        public override string ToString()
        {
            return $"{X},{Y}";
        }
    }
}
