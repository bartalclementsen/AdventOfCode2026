namespace AdventOfCode2026.Days.Day04;

public class Solver : SolverBase
{
    public override Answer Solve1(string[] input)
    {
        int sum = 0;
        foreach (string barcode in input)
        {
            List<string> potentialSequences = [];

            for (int j = 0; j < barcode.Length; j++)
            {
                string sequence = barcode.Substring(0, j + 1).ToString();

                bool didMatch = true;
                // CHECK IF OK
                for (int i = 0; i < barcode.Length; i++)
                {
                    char c = barcode[i];
                    char s = sequence[i % sequence.Length];

                    if (c != '?' && s == '?')
                    {
                        char[] chars = sequence.ToCharArray();
                        chars[i % sequence.Length] = c;
                        sequence = new string(chars);
                        s = c;
                    }

                    if (c != '?' && c != s)
                    {
                        didMatch = false;
                        break;
                    }
                }

                while (sequence.Contains('?'))
                {
                    sequence = sequence.Replace('?', 'a');
                }

                if (didMatch)
                {
                    sum += sequence.Length;
                    break;
                }
            }
        }

        return sum;
    }

    public override Answer Solve2(string[] input)
    {
        int sum = 0;
        string barcode = string.Join("", input);

        List<string> potentialSequences = [];

        for (int j = 0; j < barcode.Length; j++)
        {
            string sequence = barcode.Substring(0, j + 1).ToString();

            bool didMatch = true;
            // CHECK IF OK
            for (int i = 0; i < barcode.Length; i++)
            {
                char c = barcode[i];
                char s = sequence[i % sequence.Length];

                if (c != '?' && s == '?')
                {
                    char[] chars = sequence.ToCharArray();
                    chars[i % sequence.Length] = c;
                    sequence = new string(chars);
                    s = c;
                }

                if (c != '?' && c != s)
                {
                    didMatch = false;
                    break;
                }
            }

            while (sequence.Contains('?'))
            {
                sequence = sequence.Replace('?', 'a');
            }

            if (didMatch)
            {
                sum += sequence.Length;
                break;
            }
        }

        return sum;
    }
}
