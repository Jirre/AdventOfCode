namespace AdventOfCode.Y2026.Day01;

using System.Linq;

[ProblemName("Dusty Shed")]
class Solution : Solver 
{
    /// <summary>
    /// 3 Most occuring IDs multiplied together.
    /// </summary>
    public object PartOne(string input) => Solve(input, -1);

    /// <summary>
    /// 3 Least occuring IDs multiplied together.
    /// </summary>
    public object PartTwo(string input) => Solve(input, 1);

    /// <summary>
    /// Converts input into a dictionary of IDs and their respective number of occurences.
    /// </summary>
    private static long Solve(string input, int direction) =>
        input.Split('\n', '\r')
            .Select(long.Parse)
            .CountBy(x => x)
            .OrderBy(kvp => kvp.Value * direction)
            .Take(3)
            .Aggregate(1L, (acc, kvp) => acc * kvp.Key);
}