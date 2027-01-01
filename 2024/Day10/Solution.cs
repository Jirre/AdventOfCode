namespace AdventOfCode.Y2024.Day10;

using System;
using System.Collections.Generic;
using System.Linq;
using V2 = Shared.Numerics.Vector2<int>;

[ProblemName("Hoof It")]
class Solution : Solver {

    public object PartOne(string input) {
        Dictionary<V2, List<V2>> routes = ParseRoutes(input);
        return routes.Sum(r => r.Value.Distinct().Count());
    }

    public object PartTwo(string input) {
        Dictionary<V2, List<V2>> routes = ParseRoutes(input);
        return routes.Sum(r => r.Value.Count);
    }

    private static Dictionary<V2, char> ParseMap(string input) {
        string[] rows = input.Split('\n', StringSplitOptions.RemoveEmptyEntries);
        Dictionary<V2, char> map = new Dictionary<V2, char>(rows.Length * rows[0].Length);
        for (int y = 0; y < rows.Length; y++) {
            int invY = -y;
            for (int x = 0; x < rows[0].Length; x++) {
                map[new V2(x, invY)] = rows[y][x];
            }
        }
        return map;
    }
    
    private Dictionary<V2, List<V2>> ParseRoutes(string input) {
        Dictionary<V2, char> map = ParseMap(input);
        IEnumerable<V2> trailHeads = GetStarts(map);
        Dictionary<V2, List<V2>> result = new Dictionary<V2, List<V2>>();
        foreach (V2 head in trailHeads) {
            result[head] = Pathfind(map, head);
        }
        return result;
    }

    private static IEnumerable<V2> GetStarts(Dictionary<V2, char> map) {
        foreach (KeyValuePair<V2, char> kv in map) {
            if (kv.Value == '0') yield return kv.Key;
        }
    }

    private static List<V2> Pathfind(Dictionary<V2, char> map, V2 trailHead) {
        Queue<V2> positions = new Queue<V2>();
        positions.Enqueue(trailHead);
        List<V2> trails = new List<V2>();

        while (positions.Count > 0) {
            V2 point = positions.Dequeue();
            if (map[point] == '9') {
                trails.Add(point);
            } else {
                foreach (V2 dir in new[] { V2.Up, V2.Down, V2.Left, V2.Right }) {
                    V2 next = point + dir;
                    if (map.TryGetValue(next, out char val) && val == map[point] + 1) {
                        positions.Enqueue(next);
                    }
                }
            }
        }

        return trails;
    }
}