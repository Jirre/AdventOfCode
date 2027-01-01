// ReSharper disable InconsistentNaming
namespace Shared.Numerics;

using System.Numerics;

/// <summary>
/// An axis-aligned rectangle. Min and Max are both inclusive.
/// Integer types count cells (0 to 2 is 3 wide); other types measure distance (0 to 2 is 2 wide).
/// </summary>
public readonly record struct Rect<T>
    where T : INumber<T>, ISignedNumber<T>
{
    // 1 for integer types (1 / 2 truncates to 0), otherwise 0.
    private static readonly T Step = T.One / (T.One + T.One) == T.Zero ? T.One : T.Zero;

    public Vector2<T> Min { get; }
    public Vector2<T> Max { get; }

    public T x => Min.x;
    public T y => Min.y;
    public T w => Max.x - Min.x + Step;
    public T h => Max.y - Min.y + Step;

    public T Area => w * h;
    public bool IsEmpty => w == T.Zero || h == T.Zero;

    /// <summary> Creates a rectangle spanning two opposite corners, given in any order. </summary>
    public Rect(Vector2<T> a, Vector2<T> b)
    {
        Min = Vector2<T>.Min(a, b);
        Max = Vector2<T>.Max(a, b);
    }

    /// <summary> Creates a rectangle from an origin and size. A negative size extends left or up. </summary>
    public Rect(T x, T y, T w, T h)
    {
        Min = new Vector2<T>(x + T.Min(w, T.Zero), y + T.Min(h, T.Zero));
        Max = new Vector2<T>(Min.x + T.Abs(w) - Step, Min.y + T.Abs(h) - Step);
    }

    // Used to move a rectangle without re-sorting the corners of an empty one.
    private Rect(Vector2<T> min, Vector2<T> max, bool _) => (Min, Max) = (min, max);

    /// <summary> Determines whether the rectangle contains the point, edges included. </summary>
    public bool Contains(Vector2<T> p)
        => p.x >= Min.x && p.x <= Max.x && p.y >= Min.y && p.y <= Max.y;

    /// <summary> Determines whether the other, non-empty rectangle lies entirely within this one. </summary>
    public bool Contains(Rect<T> o) => !o.IsEmpty && Contains(o.Min) && Contains(o.Max);

    /// <summary> AABB check. Shared cells, edges and corners count as overlapping. </summary>
    public static bool Intersects(Rect<T> a, Rect<T> b)
        => !a.IsEmpty && !b.IsEmpty
           && a.Min.x <= b.Max.x && b.Min.x <= a.Max.x
           && a.Min.y <= b.Max.y && b.Min.y <= a.Max.y;

    /// <inheritdoc cref="Intersects(Rect{T}, Rect{T})"/>
    public bool Intersects(Rect<T> o) => Intersects(this, o);

    /// <summary> Strict AABB check: rectangles that only share an edge or corner do not overlap. </summary>
    public bool Overlaps(Rect<T> o)
        => Max.x > o.Min.x && Min.x < o.Max.x
           && Max.y > o.Min.y && Min.y < o.Max.y;

    public static Rect<T> operator +(Rect<T> r, Vector2<T> offset)
        => new(r.Min + offset, r.Max + offset, true);

    public static Rect<T> operator -(Rect<T> r, Vector2<T> offset)
        => new(r.Min - offset, r.Max - offset, true);

    public override string ToString() => $"[{Min} .. {Max}]";
}