namespace AdventOfCode.Y2026.Day01;

using System;
using System.Collections.Generic;
using System.Linq;

[ProblemName("Dusty Shed")]
class Solution : Solver 
{
    /// <summary>
    /// 3 Most occuring IDs multiplied together.
    /// </summary>
    public object PartOne(string input) => 
        Parse(input)
            .OrderByDescending(kvp => kvp.Value)
            .Take(3)
            .Select(kvp => (long) kvp.Key)
            .Aggregate(1L, (acc, key) => acc * key);

    /// <summary>
    /// 3 Least occuring IDs multiplied together.
    /// </summary>
    public object PartTwo(string input) => 
        Parse(input)
            .OrderBy(kvp => kvp.Value)
            .Take(3)
            .Select(kvp => (long)kvp.Key)
            .Aggregate(1L, (acc, key) => acc * key);

    /// <summary>
    /// Converts input into a dictionary of IDs and their respective number of occurences.
    /// </summary>
    private static Dictionary<int, int> Parse(string input)
    {
        Dictionary<int, int> hits = new Dictionary<int, int>();
        foreach (ReadOnlySpan<char> line in input.AsSpan().EnumerateLines())
        {
            if (!int.TryParse(line.Trim(), out int id))
                continue;

            if (!hits.TryAdd(id, 1))
                hits[id]++;
        }

        return hits;
    }
}