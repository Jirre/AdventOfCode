namespace AdventOfCode.Y2024.Day15;

using System.Collections.Generic;
using System.Linq;
using Shared.Parsing;
using V2 = Shared.Numerics.Vector2<int>;

[ProblemName("Warehouse Woes")]
class Solution : Solver {
    public object PartOne(string input) => Solve(input);
    public object PartTwo(string input) => Solve(ScaleUp(input));
    private static string ScaleUp(string input) =>
        input.Replace("#", "##").Replace("O", "[]").Replace(".", "..").Replace("@", "@.");

    private static long Solve(string input) {
        (char[][] grid, V2[] moves, V2 robot) = Parse(input);

        foreach (V2 dir in moves)
        {
            if (!TryPush(grid, robot, dir, out List<V2> affectedNodes)) continue;
            ApplyMove(grid, affectedNodes, dir);
            robot += dir;
        }

        return CalcSum(grid);
    }

    private static bool TryPush(char[][] grid, V2 start, V2 dir, out List<V2> affected) {
        affected = [start];
        HashSet<V2> seen = [start];

        for (int i = 0; i < affected.Count; i++) {
            V2 next = affected[i] + dir;
            char cell = grid[next.y][next.x];

            switch (cell)
            {
                case '#':
                    return false; // Immediate failure on wall
                case '.':
                    continue;     // Empty space is a no-op
            }
            
            if (!seen.Add(next)) continue;
            affected.Add(next);
            AddBoxDependencies(next, cell, dir, seen, affected);
        }
        return true;
    }

    private static void AddBoxDependencies(
        V2 pos, char cell, V2 dir, HashSet<V2> seen, List<V2> affected
    ) {
        if (dir.y == 0) return;

        V2 otherHalf = cell switch {
            '[' => pos + V2.Right,
            ']' => pos + V2.Left,
            _   => pos
        };

        if (otherHalf != pos && seen.Add(otherHalf)) {
            affected.Add(otherHalf);
        }
    }

    private static void ApplyMove(char[][] grid, List<V2> nodes, V2 dir) {
        List<(V2 Pos, char Val)> changes = nodes.Select(p => (Pos: p, Val: grid[p.y][p.x])).ToList();
        foreach ((V2 Pos, char Val) c in changes) grid[c.Pos.y][c.Pos.x] = '.';
        foreach ((V2 Pos, char Val) c in changes) grid[c.Pos.y + dir.y][c.Pos.x + dir.x] = c.Val;
    }

    private static long CalcSum(char[][] grid) => (
        from y in Enumerable.Range(0, grid.Length)
        from x in Enumerable.Range(0, grid[y].Length)
        where grid[y][x] is 'O' or '['
        select (long)(100 * y + x)
    ).Sum();

    private static (char[][] grid, V2[] moves, V2 robot) Parse(string input) {
        string[] blocks = input.Split("\n\n");
        char[][] grid = blocks[0].Lines().Select(l => l.ToCharArray()).ToArray();
        
        V2[] moves = blocks[1].Where(c => "^v<>".Contains(c)).Select(c => c switch {
            '^' => new V2(0, -1),
            'v' => new V2(0, 1),
            '<' => new V2(-1, 0),
            '>' => new V2(1, 0),
            _ => V2.Zero
        }).ToArray();

        V2 robot = Enumerable.Range(0, grid.Length)
            .SelectMany(y => Enumerable.Range(0, grid[y].Length).Select(x => new V2(x, y)))
            .First(p => grid[p.y][p.x] == '@');

        return (grid, moves, robot);
    }
}