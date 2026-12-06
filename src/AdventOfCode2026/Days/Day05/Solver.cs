using System.Text.RegularExpressions;

namespace AdventOfCode2026.Days.Day05;

public class Solver : SolverBase
{
    public override Answer Solve1(string[] input)
    {
        List<Button> buttons = [.. input[0].Split(" ").Select(i => new Button(i))];
        buttons.Add(new Button(string.Empty));

        return Solve(buttons, 3);
    }

    public override Answer Solve2(string[] input)
    {
        List<Button> buttons = [.. input[0].Split(" ").Select(i => new Button(i))];
        return Solve(buttons);
    }

    private long Solve(List<Button> buttons, int? maxDebth = null)
    {
        HashSet<long> checkedNumbers = [0];
        List<long> foundNumbers = [0];
        List<string> foundNumbersCombinations = [""];

        Queue<long> numbersToCheck2 = new(); ;
        numbersToCheck2.Enqueue(0);

        int depth = 0;
        while (numbersToCheck2.Count > 0 && (maxDebth == null || depth < maxDebth))
        {
            depth++;

            Queue<long> numbersToCheck = new(numbersToCheck2);
            numbersToCheck2.Clear();

            while (numbersToCheck.Count > 0)
            {
                long foundNumber = numbersToCheck.Dequeue();

                foreach (Button button in buttons)
                {
                    long newSum = PerformOperation(foundNumber, button);

                    if (newSum >= 10000)
                    {
                        continue; // skip
                    }

                    if (foundNumbers.Contains(newSum) == false)
                    {
                        foundNumbers.Add(newSum);
                    }

                    if (checkedNumbers.Contains(newSum) == false)
                    {
                        numbersToCheck2.Enqueue(newSum);
                        checkedNumbers.Add(newSum);
                    }
                }
            }

            foundNumbers.Sort();
        }

        return foundNumbers.Sum();
    }

    private long PerformOperation(long value, Button b)
    {
        long result = 0;
        if (b.IsDigit)
        {
            result = (value * 10) + b.Value1!.Value;
        }
        else if (b.IsMultiplication)
        {
            result = value * b.Value1!.Value;
        }
        else if (b.IsDivision)
        {
            result = value / b.Value1!.Value;
        }
        else if (b.IsChange)
        {
            string stringValue = value.ToString();
            string from = b.Value1!.Value.ToString();
            string to = b.Value2!.Value.ToString();

            while (stringValue.Contains(from))
            {
                stringValue = stringValue.Replace(from, to);
            }

            result = long.Parse(stringValue);
        }
        else if (b.IsOctal)
        {
            string ocal = Convert.ToString(value, 8);
            result = long.Parse(ocal);
        }
        else if (b.IsBackspace)
        {
            result = (int)((double)value / 10);
        }

        return result;
    }

    public class Button
    {
        public int? Value1 { get; set; }

        public int? Value2 { get; set; }

        public bool IsEmpty { get; set; }

        public bool IsDigit { get; set; }

        public bool IsMultiplication { get; set; }

        public bool IsDivision { get; set; }

        public bool IsChange { get; set; }

        public bool IsOctal { get; set; }

        public bool IsBackspace { get; set; }

        private readonly string _value;

        public Button(string value)
        {
            _value = value;

            if (value == string.Empty)
            {
                IsEmpty = true;
            }

            var digitMatch = Regex.Match(value, "\\[(\\d+)\\]");
            if (digitMatch.Success)
            {
                Value1 = int.Parse(digitMatch.Groups[1].Value);
                IsDigit = true;
            }

            digitMatch = Regex.Match(value, "\\[\\*(\\d+)\\]");
            if (digitMatch.Success)
            {
                Value1 = int.Parse(digitMatch.Groups[1].Value);
                IsMultiplication = true;
            }

            digitMatch = Regex.Match(value, "\\[/(\\d+)\\]");
            if (digitMatch.Success)
            {
                Value1 = int.Parse(digitMatch.Groups[1].Value);
                IsDivision = true;
            }

            digitMatch = Regex.Match(value, "\\[(\\d+)->(\\d+)\\]");
            if (digitMatch.Success)
            {
                Value1 = int.Parse(digitMatch.Groups[1].Value);
                Value2 = int.Parse(digitMatch.Groups[2].Value);
                IsChange = true;
            }

            if (value == "[oct]")
            {
                IsOctal = true;
            }

            if (value == "[bksp]")
            {
                IsBackspace = true;
            }
        }

        public override string ToString()
        {
            return _value;
        }
    }
}
