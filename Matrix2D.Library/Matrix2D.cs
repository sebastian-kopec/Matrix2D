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

    public static Matrix2D operator +(Matrix2D left, Matrix2D right)
    {
        if (left is null) throw new ArgumentNullException(nameof(left));
        if (right is null) throw new ArgumentNullException(nameof(right));
        return new Matrix2D(left.A + right.A, left.B + right.B, left.C + right.C, left.D + right.D);
    }

    public static Matrix2D operator -(Matrix2D left, Matrix2D right)
    {
        if (left is null) throw new ArgumentNullException(nameof(left));
        if (right is null) throw new ArgumentNullException(nameof(right));
        return new Matrix2D(left.A - right.A, left.B - right.B, left.C - right.C, left.D - right.D);
    }

    public static Matrix2D operator *(Matrix2D left, Matrix2D right)
    {
        if (left is null) throw new ArgumentNullException(nameof(left));
        if (right is null) throw new ArgumentNullException(nameof(right));
        return new Matrix2D(
            left.A * right.A + left.B * right.C,
            left.A * right.B + left.B * right.D,
            left.C * right.A + left.D * right.C,
            left.C * right.B + left.D * right.D
        );
    }

    public static Matrix2D operator *(int k, Matrix2D matrix)
    {
        if (matrix is null) throw new ArgumentNullException(nameof(matrix));
        return new Matrix2D(k * matrix.A, k * matrix.B, k * matrix.C, k * matrix.D);
    }

    public static Matrix2D operator *(Matrix2D matrix, int k)
    {
        if (matrix is null) throw new ArgumentNullException(nameof(matrix));
        return new Matrix2D(matrix.A * k, matrix.B * k, matrix.C * k, matrix.D * k);
    }

    public static Matrix2D operator -(Matrix2D matrix)
    {
        if (matrix is null) throw new ArgumentNullException(nameof(matrix));
        return new Matrix2D(-matrix.A, -matrix.B, -matrix.C, -matrix.D);
    }

    public static Matrix2D Transpose(Matrix2D matrix)
    {
        if (matrix is null) throw new ArgumentNullException(nameof(matrix));
        return new Matrix2D(matrix.A, matrix.C, matrix.B, matrix.D);
    }

    public static int Determinant(Matrix2D matrix)
    {
        if (matrix is null) throw new ArgumentNullException(nameof(matrix));
        return matrix.A * matrix.D - matrix.B * matrix.C;
    }

    public int Det()
    {
        return A * D - B * C;
    }

    public static explicit operator int[,](Matrix2D matrix)
    {
        if (matrix is null) throw new ArgumentNullException(nameof(matrix));
        return new int[,] { { matrix.A, matrix.B }, { matrix.C, matrix.D } };
    }

    public static Matrix2D Parse(string s)
    {
        if (s == null) throw new ArgumentNullException(nameof(s));
        string t = s.Trim();
        if (!t.StartsWith("[[") || !t.EndsWith("]]")) throw new FormatException();
        t = t.Substring(2, t.Length - 4);
        string[] parts = t.Split(new string[] { "], [" }, StringSplitOptions.None);
        if (parts.Length != 2) throw new FormatException();
        string[] row1 = parts[0].Split(',');
        string[] row2 = parts[1].Split(',');
        if (row1.Length != 2 || row2.Length != 2) throw new FormatException();
        try
        {
            return new Matrix2D(
                int.Parse(row1[0].Trim()),
                int.Parse(row1[1].Trim()),
                int.Parse(row2[0].Trim()),
                int.Parse(row2[1].Trim())
            );
        }
        catch (FormatException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new FormatException("Invalid format", ex);
        }
    }
}
