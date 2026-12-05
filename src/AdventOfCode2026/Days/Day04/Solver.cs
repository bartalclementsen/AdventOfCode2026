using System.Linq;
using System.Security.Cryptography;

namespace AdventOfCode2026.Days.Day04;

public class Solver : SolverBase
{
    public override Answer Solve1(string[] input)
    {
        int sum = 0;
        foreach (string barcode in input)
        {
            List<string> potentialSequences = [];
            string bestSequence = "123456789123456789";

            foreach (string potentialSequence in GetSeguencesToCheck(barcode))
            {
                if (CanSequenceProduceBarcode(barcode, potentialSequence))
                {
                    potentialSequences.Add(potentialSequence);
                    if (bestSequence.Length > potentialSequence.Length)
                        bestSequence = potentialSequence;
                }
            }
            sum += GetColorCount(bestSequence);
        }

        return sum;
    }

    private IEnumerable<string> GetSeguencesToCheck(string barcode)
    {
        for (int i = 0; i < barcode.Length; i++)
        {
            for (int j = i + 1; j < barcode.Length + 1 + i; j++)
            {
                int length = j - i;

                HashSet<char> colors = [.. barcode.GroupBy(c => c).Distinct().Select(c => c.Key).Where(c => c != '?')];

                string sequenceFeed = (barcode + barcode + barcode + barcode + barcode);
                string fullSequence = sequenceFeed.Substring(i, length);
                string sequence = sequenceFeed.Replace("?", "").Substring(i, length);

                yield return sequence;



                yield return sequence;
                yield return sequence.Replace("?", "");
                yield return sequence.Replace("?", "x");
            }
        }
    }

    private int GetColorCount(string sequence)
    {
        return sequence.Length;
    }

    private bool CanSequenceProduceBarcode(string barcode, string sequence)
    {
        int barcodeLength = barcode.Length;
        int sequenceLength = sequence.Length;

        if (barcodeLength == 0 || sequenceLength == 0)
            return false;

        string producedString = string.Empty;

        while(producedString.Length < barcodeLength)
        {
            producedString += sequence;
            if (producedString.Length > barcodeLength)
                producedString = producedString.Substring(0, barcodeLength);
        }

        return DoBarcodesMatch(barcode, producedString);
    }

    private bool DoBarcodesMatch(string barcode1, string barcode2)
    {
        if (barcode1.Length != barcode2.Length)
            return false;

        for(int i = 0; i < barcode1.Length; i++)
        {
            if (DoColorsMatch(barcode1[i], barcode2[i]) == false)
                return false;
        }

        return true;
    }
    private bool DoBarcodesStartWith(string barcode1, string barcode2)
    {
        for (int i = 0; i < barcode2.Length; i++)
        {
            if (DoColorsMatch(barcode1[i], barcode2[i]) == false)
                return false;
        }

        return true;
    }

    private int SequenceScore(string barcode, string sequence)
    {
        int barcodeLength = barcode.Length;
        int sequenceLength = sequence.Length;

        if (barcodeLength == 0 || sequenceLength == 0)
            return 0;

        int score = 0;

        string producedString = string.Empty;
        for (int i = 0; i < barcodeLength; i++)
        {
            producedString += sequence[i % sequence.Length];
            if(DoBarcodesStartWith(barcode, producedString))
            {
                score = i + 1;
            }
            else
            {
                break;
            }
        }

        return score;
    }

    private bool DoColorsMatch(char color1, char color2)
    {
        return color1 == '?' || color2 == '?' || color1 == color2;
    }

    public override Answer Solve2(string[] input)
    {
        throw new NotImplementedException();
    }
}
