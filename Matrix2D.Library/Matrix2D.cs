using System;

namespace Matrix2D.Library;

public class Matrix2D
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
}
