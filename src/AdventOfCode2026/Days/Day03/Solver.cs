using System.Drawing;

namespace AdventOfCode2026.Days.Day03;

public class Solver : SolverBase
{
    public override Answer Solve1(string[] input)
    {
        int width = input.First().Length;
        int heigh = input.Length;

        char[,] map = new char[width, heigh];
        List<Point> treeLocations = [];
        List<Point> emptyLocations = [];

        // Parse
        for (int y = 0; y < heigh; y++)
        {

            var line = input.ElementAt(y);

            for (int x = 0; x < width; x++)
            {
                char c = line.ElementAt(x);
                map[x, y] = c;

                if (IsTree(c))
                {
                    treeLocations.Add(new Point(x, y));
                }
                else
                {
                    emptyLocations.Add(new Point(x, y));
                }
            }
        }

        // Solve
        int foundSquares = 0;
        foreach (Point treeLocation in treeLocations)
        {
            // find point in x direction
            Point? candidate = null;
            while (true)
            {
                candidate = FindNextTreeX(map, treeLocation, candidate);

                if (candidate == null)
                    break;

                int offsetX = candidate.Value.X - treeLocation.X;
                int offsetY = candidate.Value.Y - treeLocation.Y;

                bool hasY = IsTree(map, new Point(treeLocation.X + (offsetY * -1), treeLocation.Y + (offsetX)));
                bool hasXY = IsTree(map, new Point(treeLocation.X + (offsetX - offsetY), treeLocation.Y + (offsetY + offsetX)));

                if (hasY && hasXY)
                {
                    foundSquares++;
                }
            }
        }

        return foundSquares;
    }

    public override Answer Solve2(string[] input)
    {
        int width = input.First().Length;
        int heigh = input.Length;

        char[,] map = new char[width, heigh];
        List<Point> treeLocations = [];
        List<Point> emptyLocations = [];

        // Parse
        for (int y = 0; y < heigh; y++)
        {

            var line = input.ElementAt(y);

            for (int x = 0; x < width; x++)
            {
                char c = line.ElementAt(x);
                map[x, y] = c;

                if (IsTree(c))
                {
                    treeLocations.Add(new Point(x, y));
                }
                else
                {
                    emptyLocations.Add(new Point(x, y));
                }
            }
        }

        // Solve
        int foundSquares = 0;
        foreach (Point treeLocation in treeLocations)
        {
            // find point in x direction
            Point? candidate = null;
            while (true)
            {
                candidate = FindNextTreeXY(map, treeLocation, candidate);

                if (candidate == null)
                    break;

                int offsetX = candidate.Value.X - treeLocation.X;
                int offsetY = candidate.Value.Y - treeLocation.Y;

                bool hasY = IsTree(map, new Point(treeLocation.X + (offsetY * -1), treeLocation.Y + (offsetX)));
                bool hasXY = IsTree(map, new Point(treeLocation.X + (offsetX - offsetY), treeLocation.Y + (offsetY + offsetX)));

                if (hasY && hasXY)
                {
                    foundSquares++;
                }
            }
        }

        return foundSquares;
    }

    /* ----------------------------------------------------------------------------  */
    /*                               Helper Functions                                */
    /* ----------------------------------------------------------------------------  */
    private static bool IsTree(char[,] map, Point point)
    {
        if (point.X >= map.GetLength(0) || point.X < 0)
            return false;

        if (point.Y >= map.GetLength(1) || point.Y < 0)
            return false;

        return IsTree(map[point.X, point.Y]);
    }

    private static bool IsTree(char c)
    {
        return c == '#';
    }

    private static Point? FindNextTreeX(char[,] map, Point from, Point? after)
    {
        for (int x = (after?.X ?? from.X) + 1; x < map.GetLength(0); x++)
        {
            if (IsTree(map[x, from.Y]))
            {
                return new Point(x, from.Y);
            }
        }

        return null;
    }

    private static Point? FindNextTreeXY(char[,] map, Point from, Point? after)
    {
        for (int y = (after?.Y ?? from.Y); y < map.GetLength(1); y++)
        {
            int startingX = from.X + 1;
            if (after.HasValue && y == after.Value.Y)
            {
                startingX = after.Value.X + 1;
            }

            for (int x = startingX; x < map.GetLength(0); x++)
            {
                if (IsTree(map[x, y]))
                {
                    return new Point(x, y);
                }
            }
        }

        return null;
    }
}
