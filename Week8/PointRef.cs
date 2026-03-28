namespace Week8;

public class PointRef
{
    public int X;
    public int Y;

    public PointRef(int x, int y)
    {
        X = x;
        Y = y;
    }

    public void Print()
    {
        Console.WriteLine($"({X},{Y})");
    }
}