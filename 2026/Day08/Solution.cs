namespace AdventOfCode.Y2026.Day08;

using System;
using System.Linq;

[ProblemName("Word Pass")]
class Solution : Solver {


    public object PartOne(string input) => Solve(input, 0);
    public object PartTwo(string input) => Solve(input, 100_000_000_000_000L);

    private static string Solve(string input, long offset)
    {
        string[] properties = input.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(l => l.Split(':')[1].Trim())
            .ToArray();

        string seed = properties[0];
        long start = long.Parse(properties[1]) + offset - 1;
        int length = int.Parse(properties[2]);

        return new string(Enumerable.Range(0, length).Select(i => CharAt(seed, start + i)).ToArray());
    }

    private static char CharAt(string seed, long position)
    {
        long seedLength = seed.Length;

        while (position >= seedLength)
        {
            // Index into the part of the string that was appended after the seed
            long append = position - seedLength;
            
            // number of appended letters: 1 + 2 + ... + n = n(n+1)/2
            // the appended index: n(n+1)/2 <= index
            //  Quadratic Formula: n² + n - 2(index) <= 0
            //  To get the current step: n = (-1 + sqrt(1 + 8(index))) / 2
            long completed = (long)((Math.Sqrt(8.0 * append + 1) - 1) / 2);
            long blockOffset = append - completed * (completed + 1) / 2;

            // Position the letter was copied from
            position = 2 * completed - blockOffset;
        }

        return seed[(int)position];
    }
}