// ReSharper disable InconsistentNaming
namespace Shared.Numerics;

using System;
using System.Numerics;

internal interface IVector<T, TSelf> : IComparable<TSelf>
    where T : INumber<T>, ISignedNumber<T>
    where TSelf : IVector<T, TSelf>
{
    /// <summary> Returns a vector with all components set to zero. </summary>
    static abstract TSelf Zero { get; }
    /// <summary> Returns a vector with all components set to one. </summary>
    static abstract TSelf One { get; }
    
    static abstract TSelf operator +(TSelf a, TSelf b);
    
    static abstract TSelf operator -(TSelf a, TSelf b);
    
    static abstract TSelf operator *(TSelf a, TSelf b);
    static abstract TSelf operator *(T a, TSelf b);
    static abstract TSelf operator *(TSelf a, T b);
    
    static abstract TSelf operator /(TSelf a, TSelf b);
    static abstract TSelf operator /(TSelf a, T b);
    static abstract TSelf operator /(T a, TSelf b);
    
    static abstract TSelf operator %(TSelf a, TSelf b);
    static abstract TSelf operator %(TSelf a, T b);
    static abstract TSelf operator %(T a, TSelf b);

    /// <summary> Returns a vector with the absolute value of each component. </summary>
    static abstract TSelf Abs(TSelf value);

    /// <summary> Returns a vector containing the smaller value of each corresponding component. </summary>
    static abstract TSelf Min(TSelf a, TSelf b);

    /// <summary> Returns a vector containing the largest value of each corresponding component. </summary>
    static abstract TSelf Max(TSelf a, TSelf b);

    /// <summary> Calculates the squared distance between two vectors (using the sqrt is only applicable on a case by case basis).</summary>
    static abstract T SquaredDistance(TSelf a, TSelf b);
    
    /// <summary> Calculates the manhattan distance between two vectors. </summary>
    static abstract T ManhattanDistance(TSelf a, TSelf b);
}

public readonly record struct Vector2<T>(T x, T y) : IVector<T, Vector2<T>>
    where T : INumber<T>, ISignedNumber<T>
{
    /// <inheritdoc/>
    public static Vector2<T> Zero => new(T.Zero, T.Zero);
    /// <inheritdoc/>
    public static Vector2<T> One => new(T.One, T.One);
    /// <summary> Returns a Vector of (0, 1). </summary>
    public static Vector2<T> Up => new(T.Zero, T.One);
    /// <summary> Returns a Vector of (0, -1). </summary>
    public static Vector2<T> Down => new(T.Zero, -T.One);
    /// <summary> Returns a Vector of (-1, 0). </summary>
    public static Vector2<T> Left => new(-T.One, T.Zero);
    /// <summary> Returns a Vector of (1, 0). </summary>
    public static Vector2<T> Right => new(T.One, T.Zero);
 
    public static Vector2<T> operator +(Vector2<T> a, Vector2<T> b) => new(a.x + b.x, a.y + b.y);
    public static Vector2<T> operator -(Vector2<T> a, Vector2<T> b) => new(a.x - b.x, a.y - b.y);
    public static Vector2<T> operator *(Vector2<T> a, Vector2<T> b) => new(a.x * b.x, a.y * b.y);
    public static Vector2<T> operator *(Vector2<T> a, T b) => new(a.x * b, a.y * b);
    public static Vector2<T> operator *(T a, Vector2<T> b) => b * a;
    public static Vector2<T> operator /(Vector2<T> a, Vector2<T> b) => new(a.x / b.x, a.y / b.y);
    public static Vector2<T> operator /(Vector2<T> a, T b) => new(a.x / b, a.y / b);
    public static Vector2<T> operator /(T a, Vector2<T> b) => new(a / b.x, a / b.y);
    public static Vector2<T> operator %(Vector2<T> a, Vector2<T> b) => new(a.x % b.x, a.y % b.y);
    public static Vector2<T> operator %(Vector2<T> a, T b) => new(a.x % b, a.y % b);
    public static Vector2<T> operator %(T a, Vector2<T> b) => new(a % b.x, a % b.y);
 
    /// <inheritdoc/>
    public static Vector2<T> Abs(Vector2<T> v) => new(T.Abs(v.x), T.Abs(v.y));
    /// <inheritdoc/>
    public static Vector2<T> Min(Vector2<T> a, Vector2<T> b) => new(T.Min(a.x, b.x), T.Min(a.y, b.y));
    /// <inheritdoc/>
    public static Vector2<T> Max(Vector2<T> a, Vector2<T> b) => new(T.Max(a.x, b.x), T.Max(a.y, b.y));
    
    /// <inheritdoc/>
    public static T ManhattanDistance(Vector2<T> a, Vector2<T> b) => T.Abs(a.x - b.x) + T.Abs(a.y - b.y);
    /// <inheritdoc/>
    public static T SquaredDistance(Vector2<T> a, Vector2<T> b)
    {
        Vector2<T> d = a - b;
        return d.x * d.x + d.y * d.y;
    }

    /// <summary> Converts this vector to a vector with components of the specified numeric type. </summary>
    public Vector2<TOther> To<TOther>()
        where TOther : INumber<TOther>, ISignedNumber<TOther>
        => new(TOther.CreateChecked(x), TOther.CreateChecked(y));

    /// <summary> Compares this vector with another vector by x component, then by y component. </summary>
    public int CompareTo(Vector2<T> o)
    {
        int cmp = x.CompareTo(o.x);
        return cmp != 0 ? cmp : y.CompareTo(o.y);
    }
    
    public override string ToString() => $"({x}, {y})";
}

public readonly record struct Vector3<T>(T x, T y, T z) : IVector<T, Vector3<T>>
    where T : INumber<T>, ISignedNumber<T>
{
    /// <inheritdoc/>
    public static Vector3<T> Zero => new(T.Zero, T.Zero, T.Zero);
    /// <inheritdoc/>
    public static Vector3<T> One => new(T.One, T.One, T.One);
    public static Vector3<T> Up => new(T.Zero, T.One, T.Zero);
    public static Vector3<T> Down => new(T.Zero, -T.One, T.Zero);
    public static Vector3<T> Left => new(-T.One, T.Zero, T.Zero);
    public static Vector3<T> Right => new(T.One, T.Zero, T.Zero);
    public static Vector3<T> Forward => new(T.Zero, T.Zero, T.One);
    public static Vector3<T> Back => new(T.Zero, T.Zero, -T.One);
 
    public static Vector3<T> operator +(Vector3<T> a, Vector3<T> b) => new(a.x + b.x, a.y + b.y, a.z + b.z);
    public static Vector3<T> operator -(Vector3<T> a, Vector3<T> b) => new(a.x - b.x, a.y - b.y, a.z - b.z);
    public static Vector3<T> operator *(Vector3<T> a, Vector3<T> b) => new(a.x * b.x, a.y * b.y, a.z * b.z);
    public static Vector3<T> operator *(Vector3<T> a, T b) => new(a.x * b, a.y * b, a.z * b);
    public static Vector3<T> operator *(T a, Vector3<T> b) => b * a;
    public static Vector3<T> operator /(Vector3<T> a, Vector3<T> b) => new(a.x / b.x, a.y / b.y, a.z / b.z);
    public static Vector3<T> operator /(Vector3<T> a, T b) => new(a.x / b, a.y / b, a.z / b);
    public static Vector3<T> operator /(T a, Vector3<T> b) => new(a / b.x, a / b.y, a / b.z);
    public static Vector3<T> operator %(Vector3<T> a, Vector3<T> b) => new(a.x % b.x, a.y % b.y, a.z % b.z);
    public static Vector3<T> operator %(Vector3<T> a, T b) => new(a.x % b, a.y % b, a.z % b);
    public static Vector3<T> operator %(T a, Vector3<T> b) => new(a % b.x, a % b.y, a % b.z);
 
    /// <inheritdoc/>
    public static Vector3<T> Abs(Vector3<T> v) => new(T.Abs(v.x), T.Abs(v.y), T.Abs(v.z));
    /// <inheritdoc/>
    public static Vector3<T> Min(Vector3<T> a, Vector3<T> b) => new(T.Min(a.x, b.x), T.Min(a.y, b.y), T.Min(a.z, b.z));
    /// <inheritdoc/>
    public static Vector3<T> Max(Vector3<T> a, Vector3<T> b) => new(T.Max(a.x, b.x), T.Max(a.y, b.y), T.Max(a.z, b.z));
 
    /// <inheritdoc/>
    public static T ManhattanDistance(Vector3<T> a, Vector3<T> b) => T.Abs(a.x - b.x) + T.Abs(a.y - b.y) + T.Abs(a.z - b.z);
    /// <inheritdoc/>
    public static T SquaredDistance(Vector3<T> a, Vector3<T> b)
    {
        Vector3<T> d = a - b;
        return d.x * d.x + d.y * d.y + d.z * d.z;
    }
    
    public Vector3<TOther> To<TOther>() 
        where TOther : INumber<TOther>, ISignedNumber<TOther>
        => new(TOther.CreateChecked(x), TOther.CreateChecked(y), TOther.CreateChecked(z));
    
    public static implicit operator Vector3<T>(Vector2<T> v) => new(v.x, v.y, T.Zero);
    public static explicit operator Vector2<T>(Vector3<T> v) => new(v.x, v.y);
 
    public int CompareTo(Vector3<T> o)
    {
        int cmp = x.CompareTo(o.x);
        if (cmp != 0) return cmp;
        cmp = y.CompareTo(o.y);
        return cmp != 0 ? cmp : z.CompareTo(o.z);
    }
    
    public override string ToString() => $"({x}, {y}, {z})";
}