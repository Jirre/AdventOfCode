namespace AdventOfCode.Y2026.Day09;

using System;
using System.Collections.Generic;
using System.Linq;
using Shared.Numerics;

[ProblemName("Peaceful Parlor")]
class Solution : Solver 
{
    public object PartOne(string input) => new Grid(input).Collapse(false).Score();
    public object PartTwo(string input) => new Grid(input).Collapse(true).Score();
}

public class Grid
{
    private static readonly Vector2Int UP = new(0, -1), RIGHT = new(1, 0), DOWN = new(0, 1), LEFT = new(-1, 0);
    private static readonly Vector2Int[] DIRECTIONS = { UP, RIGHT, DOWN, LEFT };

    private const char WALL = '#';
    // Each pipe shape specifies its two connection directions and its score contribution.
    private static readonly Dictionary<char, (Vector2Int[] Dirs, int Time)> SHAPES = new()
    {
        ['|'] = (new[] { UP, DOWN }, 2),
        ['-'] = (new[] { LEFT, RIGHT }, 3),
        ['F'] = (new[] { DOWN, RIGHT }, 5),
        ['7'] = (new[] { DOWN, LEFT }, 7),
        ['L'] = (new[] { UP, RIGHT }, 11),
        ['J'] = (new[] { UP, LEFT }, 13),
    };
    
    /// <summary>
    /// Finds the shape matching a cell's confirmed connections.
    /// </summary>
    private char ShapeToConnection(Vector2Int pos) => SHAPES
        .First(s => s.Value.Dirs.Select(d => pos + d).ToHashSet().SetEquals(_solved[pos])).Key;

    private readonly string[] _rows;
    private readonly int _width;
    // Connections are stored symmetrically at both endpoints; unsolved edges are still candidates.
    private readonly Dictionary<Vector2Int, HashSet<Vector2Int>> _solved = new();
    private readonly Dictionary<Vector2Int, HashSet<Vector2Int>> _unsolved = new();
    private readonly Group _group;
    private readonly Queue<Vector2Int> _pending = new();

    /// <summary>
    /// Builds candidate connections and applies the fixed shapes in the input.
    /// </summary>
    public Grid(string input)
    {
        _rows = input.Replace("\r", "").Split('\n', StringSplitOptions.RemoveEmptyEntries);
        _width = _rows[0].Length;
        
        List<Vector2Int> open = 
            Enumerable.Range(0, _rows.Length)
                .SelectMany(y => 
                    Enumerable.Range(0, _width).Select(x => new Vector2Int(x, y)))
                .Where(IsAccessible)
                .ToList();
        
        _group = new Group(_rows.Length * _width, open.Count);

        foreach (Vector2Int pos in open)
        {
            _solved[pos] = new HashSet<Vector2Int>();
            _unsolved[pos] = DIRECTIONS.Select(d => pos + d).Where(IsAccessible).ToHashSet();
            _pending.Enqueue(pos);
        }

        foreach (Vector2Int pos in open.Where(p => SHAPES.ContainsKey(_rows[p.y][p.x])))
        {
            HashSet<Vector2Int> connected = SHAPES[_rows[pos.y][pos.x]].Dirs.Select(d => pos + d).ToHashSet();
            CollapseCell(pos, connected.Contains);
        }
    }

    /// <summary>
    /// Propagates forced connections until no further edges can be resolved.
    /// </summary>
    /// <param name="singleLoop">Whether to prevent loops before all accessible cells are connected.</param>
    public Grid Collapse(bool singleLoop)
    {
        do
        {
            while (_pending.TryDequeue(out Vector2Int pos))
            {
                int connected = _solved[pos].Count, undecided = _unsolved[pos].Count;

                // Every pipe has two connections: reject extras or require all remaining candidates.
                if (connected == 2) CollapseCell(pos, _ => false);
                else if (connected + undecided <= 2) CollapseCell(pos, _ => true);
            }

            if (singleLoop)
                _solved.Keys.ToList().ForEach(PreventPrematureLoops);
        } while (_pending.Count > 0);

        return this;
    }
    
    /// <summary>
    /// Scores cells whose two connections have been determined.
    /// </summary>
    public long Score() =>
        _solved.Keys
            .Where(pos => _solved[pos].Count == 2)
            .Sum(pos => SHAPES[ShapeToConnection(pos)].Time * PositionFactor(pos));

    /// <summary>
    /// 1 + tiles from the top edge + 1000 * tiles from the left edge
    /// </summary>
    private static long PositionFactor(Vector2Int pos) => 1L + pos.y + 1000L * pos.x;

    /// <summary>
    /// Once everything is one group, the last edge may close the loop; before that, none may.
    /// </summary>
    private void PreventPrematureLoops(Vector2Int pos)
    {
        if (_group.Count == 1) return;

        _unsolved[pos]
            .Where(adj => _group.SameGroup(IndexOf(pos), IndexOf(adj)))
            .ToList()
            .ForEach(adj => Resolve(pos, adj, connect: false));
    }

    /// <summary>
    /// Resolves every remaining candidate edge at a cell using the supplied rule.
    /// </summary>
    private void CollapseCell(Vector2Int pos, Func<Vector2Int, bool> connect) =>
        _unsolved[pos].ToList().ForEach(adj => Resolve(pos, adj, connect(adj)));

    /// <summary>
    /// Decides an edge at both endpoints and schedules them for further propagation.
    /// </summary>
    private void Resolve(Vector2Int a, Vector2Int b, bool connect)
    {
        _unsolved[a].Remove(b);
        _unsolved[b].Remove(a);

        if (connect)
        {
            _solved[a].Add(b);
            _solved[b].Add(a);
            _group.Merge(IndexOf(a), IndexOf(b));
        }

        _pending.Enqueue(a);
        _pending.Enqueue(b);
    }
    
    private int IndexOf(Vector2Int p) => p.y * _width + p.x;
    
    private bool IsAccessible(Vector2Int p) => p.x >= 0 && p.x < _width && p.y >= 0 && p.y < _rows.Length && 
                                               _rows[p.y][p.x] != WALL;
    
    private class Group(int capacity, int count)
    {
        private readonly int[] _parent = Enumerable.Range(0, capacity).ToArray();

        public int Count { get; private set; } = count;

        private int Find(int x)
        {
            while (_parent[x] != x) x = _parent[x] = _parent[_parent[x]];
            return x;
        }

        public bool SameGroup(int a, int b) => Find(a) == Find(b);

        public void Merge(int a, int b)
        {
            int ra = Find(a), rb = Find(b);
            if (ra == rb) return;
            _parent[ra] = rb;
            Count--;
        }
    }
}