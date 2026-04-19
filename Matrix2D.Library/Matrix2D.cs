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
}
