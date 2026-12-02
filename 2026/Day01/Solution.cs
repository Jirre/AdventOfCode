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
        /// Parses through input and returns the top or bottom three most-occuring IDs of the list
        /// </summary>
        /// <param name="input">string input with newline separation per id</param>
        /// <param name="direction">direction of search (-1 most occuring, 1 least occuring)</param>
        private static long Solve(string input, int direction) =>
            input.Split('\n', '\r')
                .Select(long.Parse)
                .CountBy(x => x)
                .OrderBy(kvp => kvp.Value * direction)
                .Take(3)
                .Aggregate(1L, (acc, kvp) => acc * kvp.Key);
    }