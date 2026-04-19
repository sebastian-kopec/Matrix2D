using System;

namespace Matrix2D.Library;

public class Matrix2D : IEquatable<Matrix2D>
{
    public readonly int A;
    public readonly int B;
    public readonly int C;
    public readonly int D;

    public Matrix2D(int a, int b, int c, int d)
    {
        A = a;
        B = b;
        C = c;
        D = d;
    }

    public Matrix2D()
    {
        A = 1;
        B = 0;
        C = 0;
        D = 1;
    }

    public static Matrix2D Id { get; } = new Matrix2D();

    public static Matrix2D Zero { get; } = new Matrix2D(0, 0, 0, 0);

    public override string ToString()
    {
        return $"[[{A}, {B}], [{C}, {D}]]";
    }

    public bool Equals(Matrix2D? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return A == other.A && B == other.B && C == other.C && D == other.D;
    }

    public override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != this.GetType()) return false;
        return Equals((Matrix2D)obj);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(A, B, C, D);
    }

    public static bool operator ==(Matrix2D? left, Matrix2D? right)
    {
        if (left is null) return right is null;
        return left.Equals(right);
    }

    public static bool operator !=(Matrix2D? left, Matrix2D? right)
    {
        return !(left == right);
    }
}
