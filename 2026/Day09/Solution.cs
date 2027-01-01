namespace AdventOfCode.Y2026.Day09;

using System;
using System.Collections.Generic;
using System.Linq;
using V2 = Shared.Numerics.Vector2<int>;

[ProblemName("Peaceful Parlor")]
class Solution : Solver 
{
    public object PartOne(string input) => new Grid(input).Collapse(false).Score();
    public object PartTwo(string input) => new Grid(input).Collapse(true).Score();
}

public class Grid
{
    private static readonly V2 UP = new(0, -1), RIGHT = new(1, 0), DOWN = new(0, 1), LEFT = new(-1, 0);
    private static readonly V2[] DIRECTIONS = { UP, RIGHT, DOWN, LEFT };

    private const char WALL = '#';
    // Each pipe shape specifies its two connection directions and its score contribution.
    private static readonly Dictionary<char, (V2[] Dirs, int Time)> SHAPES = new()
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
    private char ShapeToConnection(V2 pos) => SHAPES
        .First(s => s.Value.Dirs.Select(d => pos + d).ToHashSet().SetEquals(_solved[pos])).Key;

    private readonly string[] _rows;
    private readonly int _width;
    // Connections are stored symmetrically at both endpoints; unsolved edges are still candidates.
    private readonly Dictionary<V2, HashSet<V2>> _solved = new();
    private readonly Dictionary<V2, HashSet<V2>> _unsolved = new();
    private readonly Group _group;
    private readonly Queue<V2> _pending = new();

    /// <summary>
    /// Builds candidate connections and applies the fixed shapes in the input.
    /// </summary>
    public Grid(string input)
    {
        _rows = input.Replace("\r", "").Split('\n', StringSplitOptions.RemoveEmptyEntries);
        _width = _rows[0].Length;
        
        List<V2> open = 
            Enumerable.Range(0, _rows.Length)
                .SelectMany(y => 
                    Enumerable.Range(0, _width).Select(x => new V2(x, y)))
                .Where(IsAccessible)
                .ToList();
        
        _group = new Group(_rows.Length * _width, open.Count);

        foreach (V2 pos in open)
        {
            _solved[pos] = new HashSet<V2>();
            _unsolved[pos] = DIRECTIONS.Select(d => pos + d).Where(IsAccessible).ToHashSet();
            _pending.Enqueue(pos);
        }

        foreach (V2 pos in open.Where(p => SHAPES.ContainsKey(_rows[p.y][p.x])))
        {
            HashSet<V2> connected = SHAPES[_rows[pos.y][pos.x]].Dirs.Select(d => pos + d).ToHashSet();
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
            while (_pending.TryDequeue(out V2 pos))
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
    private static long PositionFactor(V2 pos) => 1L + pos.y + 1000L * pos.x;

    /// <summary>
    /// Once everything is one group, the last edge may close the loop; before that, none may.
    /// </summary>
    private void PreventPrematureLoops(V2 pos)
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
    private void CollapseCell(V2 pos, Func<V2, bool> connect) =>
        _unsolved[pos].ToList().ForEach(adj => Resolve(pos, adj, connect(adj)));

    /// <summary>
    /// Decides an edge at both endpoints and schedules them for further propagation.
    /// </summary>
    private void Resolve(V2 a, V2 b, bool connect)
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
    
    private int IndexOf(V2 p) => p.y * _width + p.x;
    
    private bool IsAccessible(V2 p) => p.x >= 0 && p.x < _width && p.y >= 0 && p.y < _rows.Length && 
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