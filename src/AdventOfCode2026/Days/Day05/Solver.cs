using System.Text.RegularExpressions;

namespace AdventOfCode2026.Days.Day05;

public class Solver : SolverBase
{
    public override Answer Solve1(string[] input)
    {
        List<Button> buttons = [.. input[0].Split(" ").Select(i => new Button(i))];
        buttons.Add(new Button(string.Empty));

        Dictionary<int, List<Button>> combinations = [];

        foreach (Button button in buttons)
        {
            DoStuff(buttons, combinations, 0, [], button, 3);
        }



        //Dictionary<int, List<Button>> combinations2 = [];

        //for (int k = 0; k < buttons.Count; k++)
        //{
        //    for (int j = 0; j < buttons.Count; j++)
        //    {
        //        for (int i = 0; i < buttons.Count; i++)
        //        {
        //            int result = 0;
        //            result = PerformOperation(result, buttons[k]);
        //            result = PerformOperation(result, buttons[j]);
        //            result = PerformOperation(result, buttons[i]);

        //            if (combinations2.ContainsKey(result) == false)
        //            {
        //                combinations2[result] = [buttons[k], buttons[j], buttons[i]];
        //            }
        //        }
        //    }
        //}

        //Console.WriteLine("Missing in new");
        //foreach (var item in combinations2)
        //{
        //    if(combinations.ContainsKey(item.Key) == false)
        //    {
        //        Console.WriteLine($"{item.Key} {string.Join("", item.Value)}");
        //    }
        //}

        //Console.WriteLine("Missing in Old");
        //foreach (var item in combinations)
        //{
        //    if (combinations2.ContainsKey(item.Key) == false)
        //    {
        //        Console.WriteLine($"{item.Key} {string.Join("", item.Value)}");
        //    }
        //}


        return combinations.Keys.Sum();
    }

    private int PerformOperation(int value, Button b)
    {
        int result = 0;
        if(b.IsDigit)
        {
            result = value * 10 + b.Value1!.Value;
        }
        else if(b.IsMultiplication)
        {
            result = value * b.Value1!.Value;
        }
        else if(b.IsDivision)
        {
            result = value / b.Value1!.Value;
        }
        else if(b.IsChange)
        {
            var stringValue = value.ToString();
            var from = b.Value1!.Value.ToString();
            var to = b.Value2!.Value.ToString();

            while(stringValue.Contains(from))
            {
                stringValue = stringValue.Replace(from, to);
            }

            result = int.Parse(stringValue);
        }
        else if(b.IsOctal)
        {
            string ocal = Convert.ToString(value, 8);
            result = int.Parse(ocal);
        }
        else if(b.IsBackspace)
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

        private string _value;

        public Button(string value)
        {
            _value = value;

            if(value == string.Empty)
            {
                IsEmpty = true;
            }

            var digitMatch = Regex.Match(value, "\\[(\\d+)\\]");
            if(digitMatch.Success)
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

            if(value == "[oct]")
            {
                IsOctal = true;
            }

            if(value == "[bksp]")
            {
                IsBackspace = true;
            }
        }

        public override string ToString()
        {
            return _value;
        }
    }



    public override Answer Solve2(string[] input)
    {
        List<Button> buttons = [.. input[0].Split(" ").Select(i => new Button(i))];
        Dictionary<int, List<Button>> combinations = new();


        foreach (Button button in buttons)
        {
            DoStuff(buttons, combinations, 0, [], button);
        }

        var V = combinations.Keys.Sum(); ;

        return combinations.Keys.Sum();
    }

    private void DoStuff(List<Button> allButtons, Dictionary<int, List<Button>> combinations, int sum, List<Button> pressedButtons, Button button, int? maxDepth = null)
    {
        int newSum = PerformOperation(sum, button);

        if (maxDepth.HasValue && pressedButtons.Count >= maxDepth)
            return;

        if(newSum != 0 && newSum == sum || newSum > 10000)
        {
            return;
        }

        var newPressedButtons = new List<Button>(pressedButtons)
        {
            button
        };

        if (newSum != 0 && combinations.ContainsKey(newSum))
        {
            if (combinations[newSum].Count > newPressedButtons.Count)
            {
                combinations[newSum] = newPressedButtons;
            }
            else
            {
                return;
            }
        }

        if (combinations.ContainsKey(newSum) == false)
        {
            combinations.Add(newSum, newPressedButtons);
        }

        foreach (Button newButton in allButtons)
        {
            DoStuff(allButtons, combinations, newSum, newPressedButtons, newButton, maxDepth);
        }
    }
}
