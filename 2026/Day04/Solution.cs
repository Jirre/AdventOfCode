namespace AdventOfCode.Y2026.Day04;

using System;
using System.Linq;

[ProblemName("Perilous Pier")]
class Solution : Solver 
{
    /// <summary>
    /// Solve the individual barcode lines.
    /// </summary>
    public object PartOne(string input) =>
        Solve(input.Split(
            new[] { '\r', '\n' },
            StringSplitOptions.RemoveEmptyEntries
        ));

    /// <summary>
    /// Solve the joining the input.
    /// </summary>
    public object PartTwo(string input) =>
        Solve(new[] { string.Concat(input.Where(c => !char.IsWhiteSpace(c))) });

    /// <summary>
    /// Parses the barcodes and sums their shortest valid repeating pattern lengths.
    /// </summary>
    private static int Solve(string[] barcodes)
    {
        int total = 0;

        foreach (string barcode in barcodes)
        {
            total += FindMinimumInstructions(barcode);
        }

        return total;
    }

    /// <summary>
    /// Finds the shortest repeating pattern compatible with the barcode.
    /// </summary>
    private static int FindMinimumInstructions(string barcode)
    {
        int n = barcode.Length;

        char[] pattern = new char[n];

        // Try pattern lengths in ascending order so the first valid length is minimal.
        for (int length = 1; length <= n; length++)
        {
            Array.Clear(pattern, 0, length);

            if (IsValidPattern(barcode, length, pattern))
            {
                return length;
            }
        }

        return n;
    }

    /// <summary>
    /// Checks whether known barcode characters agree at each position in a repeating pattern.
    /// </summary>
    private static bool IsValidPattern(
        string barcode,
        int length,
        char[] pattern)
    {
        for (int i = 0; i < barcode.Length; i++)
        {
            char current = barcode[i];

            // Unknown characters can match any pattern character.
            if (current == '?')
                continue;

            int position = i % length;

            // If the current character in the pattern is null (not already set):
            // set it to the current character of the barcode for future reference.
            if (pattern[position] == '\0')
            {
                pattern[position] = current;
            }
            // If the current character in the pattern does not match the current barcode character and is set:
            // return false as the pattern is not valid and a longer pattern must be tried.
            else if (pattern[position] != current)
            {
                return false;
            }
        }

        return true;
    }
}