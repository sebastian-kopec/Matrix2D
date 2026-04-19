using Matrix2D.Library;

namespace Matrix2D.Tests;

public class UnitTest1
{
    [Fact]
    public void Constructor_WithParameters_SetsProperties()
    {
        var matrix = new Library.Matrix2D(1, 2, 3, 4);
        Assert.Equal(1, matrix.A);
        Assert.Equal(2, matrix.B);
        Assert.Equal(3, matrix.C);
        Assert.Equal(4, matrix.D);
    }

    [Fact]
    public void ParameterlessConstructor_CreatesIdentityMatrix()
    {
        var matrix = new Library.Matrix2D();
        Assert.Equal(1, matrix.A);
        Assert.Equal(0, matrix.B);
        Assert.Equal(0, matrix.C);
        Assert.Equal(1, matrix.D);
    }

    [Fact]
    public void Id_Property_ReturnsIdentityMatrix()
    {
        var matrix = Library.Matrix2D.Id;
        Assert.Equal(1, matrix.A);
        Assert.Equal(0, matrix.B);
        Assert.Equal(0, matrix.C);
        Assert.Equal(1, matrix.D);
    }

    [Fact]
    public void Zero_Property_ReturnsZeroMatrix()
    {
        var matrix = Library.Matrix2D.Zero;
        Assert.Equal(0, matrix.A);
        Assert.Equal(0, matrix.B);
        Assert.Equal(0, matrix.C);
        Assert.Equal(0, matrix.D);
    }

    [Fact]
    public void ToString_ReturnsCorrectFormat()
    {
        var matrix = new Library.Matrix2D(1, 2, 3, 4);
        var result = matrix.ToString();
        Assert.Equal("[[1, 2], [3, 4]]", result);
    }

    [Fact]
    public void Equals_ReturnsTrueForEqualMatrices()
    {
        var m1 = new Library.Matrix2D(1, 2, 3, 4);
        var m2 = new Library.Matrix2D(1, 2, 3, 4);
        Assert.True(m1.Equals(m2));
        Assert.True(m1.Equals((object)m2));
        Assert.True(m1 == m2);
        Assert.False(m1 != m2);
        Assert.Equal(m1.GetHashCode(), m2.GetHashCode());
    }

    [Fact]
    public void Arithmetic_Addition_Works()
    {
        var m1 = new Library.Matrix2D(1, 2, 3, 4);
        var m2 = new Library.Matrix2D(5, 6, 7, 8);
        var res = m1 + m2;
        Assert.Equal(new Library.Matrix2D(6, 8, 10, 12), res);
    }

    [Fact]
    public void Arithmetic_Subtraction_Works()
    {
        var m1 = new Library.Matrix2D(5, 6, 7, 8);
        var m2 = new Library.Matrix2D(1, 2, 3, 4);
        var res = m1 - m2;
        Assert.Equal(new Library.Matrix2D(4, 4, 4, 4), res);
    }

    [Fact]
    public void Arithmetic_Multiplication_Works()
    {
        var m1 = new Library.Matrix2D(1, 2, 3, 4);
        var m2 = new Library.Matrix2D(2, 0, 1, 2);
        var res = m1 * m2;
        Assert.Equal(new Library.Matrix2D(4, 4, 10, 8), res);
    }

    [Fact]
    public void Arithmetic_ScalarMultiplication_Works()
    {
        var m1 = new Library.Matrix2D(1, -2, 3, -4);
        var res1 = 2 * m1;
        var res2 = m1 * 2;
        var expected = new Library.Matrix2D(2, -4, 6, -8);
        Assert.Equal(expected, res1);
        Assert.Equal(expected, res2);
    }

    [Fact]
    public void Arithmetic_UnaryMinus_Works()
    {
        var m1 = new Library.Matrix2D(1, -2, 3, -4);
        var res = -m1;
        Assert.Equal(new Library.Matrix2D(-1, 2, -3, 4), res);
    }

    [Fact]
    public void Transpose_Works()
    {
        var m1 = new Library.Matrix2D(1, 2, 3, 4);
        var res = Library.Matrix2D.Transpose(m1);
        Assert.Equal(new Library.Matrix2D(1, 3, 2, 4), res);
    }

    [Fact]
    public void Determinant_Works()
    {
        var m1 = new Library.Matrix2D(4, 3, 6, 3);
        Assert.Equal(-6, Library.Matrix2D.Determinant(m1));
        Assert.Equal(-6, m1.Det());
    }

    [Fact]
    public void ExplicitCast_ToIntArray_Works()
    {
        var m1 = new Library.Matrix2D(1, 2, 3, 4);
        int[,] arr = (int[,])m1;
        Assert.Equal(1, arr[0, 0]);
        Assert.Equal(2, arr[0, 1]);
        Assert.Equal(3, arr[1, 0]);
        Assert.Equal(4, arr[1, 1]);
    }

    [Fact]
    public void Parse_ValidString_ReturnsMatrix()
    {
        var s = "[[2, 1], [3, 2]]";
        var res = Library.Matrix2D.Parse(s);
        Assert.Equal(new Library.Matrix2D(2, 1, 3, 2), res);
    }

    [Fact]
    public void Parse_InvalidString_ThrowsFormatException()
    {
        var s = "[[2, 1] [3, 2]]";
        Assert.Throws<FormatException>(() => Library.Matrix2D.Parse(s));
    }
}
