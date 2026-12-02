namespace AdventOfCode2026.Days.Day02;

public class Solver : SolverBase
{
    Dictionary<char, Waypoint> _waypoints = new()
    {
        { 'r', new Waypoint('r', 0) },
        { 'o', new Waypoint('o', 1) },
        { 'y', new Waypoint('y', 2) },
        { 'g', new Waypoint('g', 3) },
        { 'b', new Waypoint('b', 4) },
        { 'v', new Waypoint('v', 5) },
    };

    public override Answer Solve1(string[] input)
    {
        string program = input.First();
        char[] operations = program.ToCharArray();

        int totalDistance = 0;
        var currentWaypoint = _waypoints['r'];

        foreach (char op in operations)
        {
            var waypoint = _waypoints[op];

            var distance = (waypoint.Index - currentWaypoint.Index + 6) % 6;
            if (distance == 0)
                distance = 6;

            totalDistance += distance;

            currentWaypoint = waypoint;
        }

        return totalDistance;
    }

    public override Answer Solve2(string[] input)
    {
        string program = input.First();
        char[] operations = program.ToCharArray();
        var sorted = operations.OrderByDescending(o => _waypoints[o].Index == 0 ? 6 : _waypoints[o].Index).ToList();

        int totalDistance = 0;
        var currentWaypoint = _waypoints['r'];

        foreach (char op in sorted)
        {
            var waypoint = _waypoints[op];

            var distance = (waypoint.Index - currentWaypoint.Index + 6) % 6;
            if (distance == 0)
                distance = 6;

            totalDistance += distance;

            currentWaypoint = waypoint;
        }

        return totalDistance;
    }
}

public record Waypoint(char Color, int Index) : IEquatable<char>
{
    public bool Equals(char other)
    {
        return Color.Equals(other);
    }
}


// colofull waypoints
// Six colors
// r, o, y , g, b , v

//
