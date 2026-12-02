namespace AdventOfCode.Y2026.Day02;

using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Text.RegularExpressions;
using System.Text;
using System.Numerics;

[ProblemName("Fulminating Farmland")]
class Solution : Solver
{
    private const string WAYPOINTS = "roygbv";
    
    /// <summary>
    /// Finds the total distance traveled moving along the circular WAYPOINTS string.
    /// </summary>
    public object PartOne(string input)
    {
        int position = 0;
        int total = 0;

        foreach (char c in input)
        {
            int target = WAYPOINTS.IndexOf(c);
            if (target < 0) continue;

            int distance = (target - position + 6) % 6;
            total += distance == 0 ? 6 : distance;
            position = target;
        }

        return total;
    }

    /// <summary>
    /// Finds the longest distance traveled moving along the circular WAYPOINTS string through greedy selection.
    /// </summary>
    public object PartTwo(string input) 
    {
        int[] counts = new int[6];
        
        foreach (char c in input)
        {
            int index = WAYPOINTS.IndexOf(c);
            if (index >= 0) counts[index]++;
        }
        
        int position = 0;
        long total = 0;
        
        while (counts.Sum() > 0)
        {
            for (int i = 0; i < 6; i++)
            {
                int color = (position - i + 6) % 6;

                if (counts[color] == 0) continue;

                total += i == 0 ? 6 : 6 - i;
                counts[color]--;
                position = color;
                break;
            }
        }

        return total;
    }
}