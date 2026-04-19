using System;
using Matrix2D.Library;

namespace Matrix2D.App;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Matrix2D Demo ===");

        var id = Library.Matrix2D.Id;
        Console.WriteLine($"Id Matrix:\n{id}\n");

        var zero = Library.Matrix2D.Zero;
        Console.WriteLine($"Zero Matrix:\n{zero}\n");

        var m1 = new Library.Matrix2D(1, 2, 3, 4);
        var m2 = new Library.Matrix2D(5, 6, 7, 8);
        
        Console.WriteLine($"M1: {m1}");
        Console.WriteLine($"M2: {m2}\n");

        Console.WriteLine($"M1 + M2  : {m1 + m2}");
        Console.WriteLine($"M1 - M2  : {m1 - m2}");
        Console.WriteLine($"M1 * M2  : {m1 * m2}");
        Console.WriteLine($"2 * M1   : {2 * m1}");
        Console.WriteLine($"M1 * 3   : {m1 * 3}");
        Console.WriteLine($"-M1      : {-m1}\n");

        Console.WriteLine($"Transpose(M1)    : {Library.Matrix2D.Transpose(m1)}");
        Console.WriteLine($"Determinant(M1)  : {Library.Matrix2D.Determinant(m1)}");
        Console.WriteLine($"M1.Det()         : {m1.Det()}\n");

        int[,] array = (int[,])m1;
        Console.WriteLine($"Cast to int[,]: [{array[0,0]}, {array[0,1]}], [{array[1,0]}, {array[1,1]}]\n");

        string s = "[[2, 1], [3, 2]]";
        var parsed = Library.Matrix2D.Parse(s);
        Console.WriteLine($"Parse(\"{s}\") : {parsed}");
        
        try
        {
            var invalid = "[[2, 1] [3, 2]]";
            Library.Matrix2D.Parse(invalid);
        }
        catch (FormatException)
        {
            Console.WriteLine("Parse(\"[[2, 1] [3, 2]]\") : Rzucono wyjątek FormatException (zgodnie z planem)");
        }
    }
}
