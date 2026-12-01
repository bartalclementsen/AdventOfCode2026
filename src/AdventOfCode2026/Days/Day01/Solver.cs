namespace AdventOfCode2026.Days.Day01;

public class Solver : SolverBase
{
    public override Answer Solve1(string[] input)
    {
        IEnumerable<int> values = input.Select(i => int.Parse(i));

        IEnumerable<IGrouping<int, int>> groups = values.GroupBy(i => i);

        IOrderedEnumerable<IGrouping<int, int>> orderdGroup = groups.OrderByDescending(g => g.Count());

        IEnumerable<IGrouping<int, int>> top3 = orderdGroup.Take(3);

        return string.Join("", top3.Select(o => o.Key).Aggregate((a,b) => a*b));
    }

    public override Answer Solve2(string[] input)
    {
        IEnumerable<int> values = input.Select(i => int.Parse(i));

        IEnumerable<IGrouping<int, int>> groups = values.GroupBy(i => i);

        IOrderedEnumerable<IGrouping<int, int>> orderdGroup = groups.OrderBy(g => g.Count());

        IEnumerable<IGrouping<int, int>> top3 = orderdGroup.Take(3);

        return string.Join("", top3.Select(o => o.Key).Aggregate((a, b) => a * b));
    }
}
