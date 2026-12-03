namespace AdventOfCode2026.Days.Day03;

public class Solver : SolverBase
{
    public override Answer Solve1(string[] input)
    {
        int width = input.First().Length;
        int heigh = input.Length;

        char[,] map = new char[width, heigh];
        List<Point> treeLocations = [];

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
            }
        }

        // Solve
        int foundSquares = 0;
        foreach (Point treeLocation in treeLocations)
        {
            foreach(var candidate in FindNextTreeX(treeLocations, treeLocation))
            {
                int offsetX = candidate.X - treeLocation.X;
                int offsetY = candidate.Y - treeLocation.Y;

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
            }
        }

        // Solve
        int foundSquares = 0;
        foreach (Point treeLocation in treeLocations)
        {
            // find point in x direction
            foreach (var candidate in FindNextTreeXY(treeLocations, treeLocation))
            {
                int offsetX = candidate.X - treeLocation.X;
                int offsetY = candidate.Y - treeLocation.Y;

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

    private static IEnumerable<Point> FindNextTreeX(IEnumerable<Point> treeList, Point from)
    {
        Point? after = null;
        foreach (Point tree in treeList)
        {
            bool isValidCorner = tree.X > from.X && tree.Y == from.Y;
            if (isValidCorner == false)
                continue;

            if (after.HasValue == false)
            {
                after = tree;
                yield return tree;
            }
                
            else if (tree.X > after.Value.X)
            {
                after = tree;
                yield return tree;
            }
        }
    }

    private static IEnumerable<Point> FindNextTreeXY(IEnumerable<Point> treeList, Point from)
    {
        Point? previous = null;
        foreach (Point tree in treeList)
        {
            bool isValidCorner = tree.X > from.X && tree.Y >= from.Y;
            if (isValidCorner == false)
                continue;

            if (previous.HasValue == false)
            {
                previous = tree;
                yield return tree;
            }
            else if (tree.Y == previous.Value.Y && tree.X > previous.Value.X || tree.Y > previous.Value.Y)
            {
                previous = tree;
                yield return tree;
            }
        }
    }
}

public readonly record struct Point(int X, int Y);
