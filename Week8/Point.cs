namespace Week8;

public struct Point
{
    private int X;
    private int Y;

    public Point(int x, int y)
    {
        X = x;
        Y = y;
    }

    public void Print()
    {
        Console.WriteLine($"({X},{Y})");
    }
}