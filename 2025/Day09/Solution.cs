namespace AdventOfCode.Y2025.Day09;

using System;
using System.Collections.Generic;
using System.Linq;
using V2 = Shared.Numerics.Vector2<int>;
using Rect = Shared.Numerics.Rect<long>;

[ProblemName("Movie Theater")]
class Solution : Solver
{
   
    public object PartOne(string input)
    {
        V2[] points = ParsePoints(input);

        return ParseRects(points)
            .OrderByDescending(r => r.Area)
            .FirstOrDefault().Area;
    }

    public object PartTwo(string input)
    {
        V2[] points = ParsePoints(input);
        Rect[] boundaries = ParseBoundaries(points);

        return ParseRects(points)
            .Where(r => !boundaries.Any(r.Overlaps))
            .OrderByDescending(r => r.Area)
            .FirstOrDefault().Area;
    }

    private static V2[] ParsePoints(string input) {
        string[] lines = input.Split('\n', StringSplitOptions.RemoveEmptyEntries);
        V2[] points = new V2[lines.Length];
        for (int i = 0; i < lines.Length; i++) {
            string[] parts = lines[i].Split(',');
            points[i] = new V2(int.Parse(parts[0]), int.Parse(parts[1]));
        }
        return points;
    }

    private static IEnumerable<Rect> ParseRects(V2[] points)
    {
        for (int i = 0; i < points.Length - 1; i++)
        for (int j = i + 1; j < points.Length; j++)
            yield return new Rect(points[i].To<long>(), points[j].To<long>());
    }

    /// <summary>
    /// Converts a closed polyline into a set of boundary rectangles
    /// </summary>
    private static Rect[] ParseBoundaries(V2[] points) =>
        points.Select((p, i) => 
            new Rect(p.To<long>(), points[(i + 1) % points.Length].To<long>())).ToArray();
}