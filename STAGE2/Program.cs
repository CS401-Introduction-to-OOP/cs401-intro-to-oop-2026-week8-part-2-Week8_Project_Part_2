namespace STAGE2;

class Program
{
    public static void Main() {
        // Value type demo
        Point p1 = new Point { X = 1, Y = 2 };
        Point p2 = p1;
        
// TODO: modify p2 and print both p1 and p2
        p2.X = 20202020;
        Console.WriteLine($"point p1 | " + p1.Print());
        Console.WriteLine($"point p2 | " + p2.Print());
        
        
        Console.WriteLine();
// Reference type demo
        PointRef r1 = new PointRef { X = 1, Y = 2 };
        PointRef r2 = r1;
        
// TODO: modify r2 and print both r1 and r2
        r2.X = 67676767;
        Console.WriteLine($"point r1 | " + r1.Print());
        Console.WriteLine($"point r2 | " + r2.Print());


        Console.WriteLine();
// Boxing demo
        BoxingTester.Test();
    }
}