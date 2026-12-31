namespace AdventOfCode.Y2026.Day12;

using System;
using System.Collections.Generic;
using System.Linq;
using Shared.Numerics;

[ProblemName("Unfathomable Workshop")]
class Solution : Solver
{
    private class Cache : Dictionary<(char name, Port from, Port to, int level), long>;
    private record Room(char Name, Dictionary<Vector2Int, char> Template, Dictionary<Vector2Int, char> Maze);
    
    private const int LEVELS = 9;
    private const long INF = long.MaxValue;

    public object PartOne(string input) {
        Dictionary<char, Room> rooms = Parse(input);
        return Solve(rooms['T'], Port.LEFT, Port.RIGHT, LEVELS, rooms, new Cache());
    }
    
    /// <summary>
    /// Fewest steps to get from door <paramref name="from"/> to door <paramref name="to"/>
    /// of <paramref name="room"/>, when the room is expanded <paramref name="level"/> times.
    /// Level 0 means the room is a plain maze; level n means every template
    /// cell is itself a room of level n-1.
    /// </summary>
    private long Solve(Room room, Port from, Port to, int level, Dictionary<char, Room> rooms, Cache cache) {
        // Navigation is symmetric, so (a -> b) == (b -> a).
        if (from.Side > to.Side) 
            (from, to) = (to, from);
        

        (char Name, Port from, Port to, int level) key = (room.Name, from, to, level);
        
        if (cache.TryGetValue(key, out long cached)) 
            return cached;

        long result = Dijkstra(room, from, to, level, rooms, cache);
        cache[key] = result;
        return result;
    }

    // Plain Dijkstra over Ports inside one room.
    private long Dijkstra(Room room, Port from, Port to, int level, Dictionary<char, Room> rooms, Cache cache) {
        HashSet<Port> seen = new HashSet<Port>();
        PriorityQueue<Port, long> queue = new PriorityQueue<Port, long>();
        queue.Enqueue(from, 0);

        while (queue.TryDequeue(out Port port, out long dist)) 
        {
            if (!seen.Add(port)) 
                continue;
            
            if (port == to) 
                return dist;
            

            foreach (ESide side in Port.ALL) 
            {
                Port next;
                long cost;

                if (side == port.Side) // Straight Crossing
                {
                    next = new Port(port.Opposite(), port.Cell + port.Step());
                    cost = CrossCost(room, next.Cell, level);
                } 
                else // Turn: stay in the cell, switch to another side.
                {
                    next = port with {Side = side};
                    cost = TurnCost(room, port, side, level, rooms, cache);
                }

                if (cost != INF) 
                    queue.Enqueue(next, dist + cost);
            }
        }

        return INF;
    }
    
    /// <summary>
    /// Cost of stepping into `cell` from a neighboring cell.
    /// </summary>
    private static long CrossCost(Room room, Vector2Int cell, int level) {
        if (!room.Template.ContainsKey(cell) ||     // Outer Bounds
            (level == 0 && room.Maze[cell] == '#')) // Walls
            return INF;
        
        return 1;
    }

    /// <summary>
    /// Cost of moving inside one cell from the side we are on to another side.
    /// </summary>
    private long TurnCost(Room room, Port port, ESide toSide, int level, Dictionary<char, Room> rooms, Cache cache) 
    {
        if (level == 0) 
            return room.Maze[port.Cell] == '#' ? INF : 0;
        
        Room subRoom = rooms[room.Template[port.Cell]];
        return Solve(subRoom, Port.DoorOn(port.Side), Port.DoorOn(toSide), level - 1, rooms, cache);
    }

    private static Dictionary<char, Room> Parse(string input) 
    {
        Dictionary<char, Room> rooms = new Dictionary<char, Room>();
        string[] blocks = input.Replace("\r", "").Trim().Split("\n\n\n");

        foreach (string block in blocks) 
        {
            string[] parts = block.Trim().Split("\n\n");
            char name = parts[0].Split('"')[1][0];
            Dictionary<Vector2Int, char> template = ParseGrid(parts[1]);
            Dictionary<Vector2Int, char> maze = ParseGrid(parts[2]);
            rooms[name] = new Room(name, template, maze);
        }
        return rooms;
    }

    // Reads a text grid into a dictionary keyed by (x = column, y = row).
    private static Dictionary<Vector2Int, char> ParseGrid(string text) 
    {
        Dictionary<Vector2Int, char> grid = new Dictionary<Vector2Int, char>();
        string[] lines = text.Split('\n').Select(l => l.Trim()).ToArray();
        for (int y = 0; y < lines.Length; y++) 
        {
            for (int x = 0; x < lines[y].Length; x++) 
            {
                grid[new Vector2Int(x, y)] = lines[y][x];
            }
        }
        return grid;
    }
}

internal readonly record struct Port(ESide Side, Vector2Int Cell)
{
    private const int SIZE = 19;
    private const int MID = SIZE / 2;
    
    public static readonly Port UP    = new(ESide.Up,    new Vector2Int(MID, 0));
    public static readonly Port DOWN  = new(ESide.Down,  new Vector2Int(MID, SIZE - 1));
    public static readonly Port LEFT  = new(ESide.Left,  new Vector2Int(0, MID));
    public static readonly Port RIGHT = new(ESide.Right, new Vector2Int(SIZE - 1, MID));
    
    public static readonly ESide[] ALL = { ESide.Up, ESide.Down, ESide.Left, ESide.Right };
    
    
    public ESide Opposite() => 
        Side switch 
        {
            ESide.Up => ESide.Down,
            ESide.Down => ESide.Up,
            ESide.Left => ESide.Right,
            ESide.Right => ESide.Left,
            _ => throw new ArgumentOutOfRangeException(nameof(Side))
        };
    
    // Grid offset of one step in a direction (y grows downward, as in the maze text).
    public Vector2Int Step() => 
        Side switch 
        {
            ESide.Up => new Vector2Int(0, -1),
            ESide.Down => new Vector2Int(0, 1),
            ESide.Left => new Vector2Int(-1, 0),
            ESide.Right => new Vector2Int(1, 0),
            _ => throw new ArgumentOutOfRangeException(nameof(Side))
        };
    
    public static Port DoorOn(ESide side) => 
        side switch 
        {
            ESide.Up => UP,
            ESide.Down => DOWN,
            ESide.Left => LEFT,
            ESide.Right => RIGHT,
            _ => throw new ArgumentOutOfRangeException(nameof(side))
        };
}

internal enum ESide
{
    Up, 
    Down, 
    Left, 
    Right
}