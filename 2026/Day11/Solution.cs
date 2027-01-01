namespace AdventOfCode.Y2026.Day11;

using System;
using System.Collections.Generic;
using System.Linq;
using Shared.Parsing;

[ProblemName("Sprawling Warehouse")]
class Solution : Solver 
{
    private record Range(long Source, long Target);
    
    public object PartOne(string input)
    {
        long value = 2026L;

        foreach (string line in input.Lines())
        {
            string[] parts = line.Split(' ');

            if (line.Contains("if"))
            {
                string condition = parts[7];
                long argument = long.Parse(parts[8]);
                switch (condition)
                {
                    case ">" when value <= argument:
                    case "<" when value >= argument:
                        continue;
                }
            }

            if (line.Contains("acc +")) {
                value += long.Parse(parts[4]);
            } else {
                value = long.Parse(parts[2]) - value;
            }
        }

        return value;
    }

    public object PartTwo(string input) 
    {
        List<Range> ranges = new List<Range> { new Range(2026L, 2026L) };

        foreach (string line in input.Split("\n").Reverse()) 
        {
            ranges = Compact(Solve(ranges, line));
        }

        return ranges.Sum(r => r.Target - r.Source + 1);
    }

    /// <summary>
    /// Maps the specified ranges backward through a single instruction line, applying transformations and conditional filtering described by the instruction.
    /// </summary>
    private static List<Range> Solve(List<Range> ranges, string line)
    {
        string[] parts = line.Split(' ');
        bool isAcc = parts[2] == "acc";
        bool isConditional = line.Contains("if");

        long.TryParse(parts[2], out long a);
        long.TryParse(parts[4], out long b);

        List<Range> result = new List<Range>();

        foreach (Range range in ranges) {
            Range mapped = isAcc
                ? Add(range, b)
                : Subtract(range, a);

            if (isConditional) 
            {
                string cond = parts[7];
                long arg = long.Parse(parts[8]);
                switch (cond) 
                {
                    case ">":
                        result.AddRange(GreaterThan(range, mapped, arg));
                        break;
                    
                    case "<": 
                        result.AddRange(LessThan(range, mapped, arg));
                        break;

                    default: throw new Exception($"Unknown condition: {cond}");
                }
            } 
            else result.Add(mapped);
        }

        return result;
    }
    
    private static Range Add(Range range, long b) 
    {
        return new Range(range.Source - b, range.Target - b);
    }
    
    private static Range Subtract(Range range, long a) 
    {
        return new Range(a - range.Target, a - range.Source);
    }
    
    private static IEnumerable<Range> GreaterThan(Range range, Range mapped, long arg) 
    {
        yield return range with { Target = Math.Min(range.Target, arg) };
        yield return mapped with { Source = Math.Max(mapped.Source, arg + 1) };
    }
    
    private static IEnumerable<Range> LessThan(Range range, Range mapped, long arg)
    {
        yield return range with { Source = Math.Max(range.Source, arg) };
        yield return mapped with { Target = Math.Min(mapped.Target, arg - 1) };
    }

    /// <summary>
    /// Removes invalid ranges, sorts and de-duplicates the remaining ranges, and merges any overlapping or adjacent ranges into compact continuous intervals.
    /// </summary>
    private static List<Range> Compact(List<Range> ranges)
    {
        ranges = ranges.Where(r => r.Source <= r.Target).OrderBy(x => x.Source).Distinct().ToList();
        List<Range> result = new List<Range>();
        Range range = ranges[0];
        for (int i = 1; i < ranges.Count; i++) 
        {
            if (ranges[i].Source <= range.Target + 1) 
            {
                range = new Range(range.Source, ranges[i].Target);
            } 
            else 
            {
                result.Add(range);
                range = ranges[i];
            }
        }
        result.Add(range);
        return result;
    }
}