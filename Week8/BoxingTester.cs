namespace Week8;

public class BoxingTester
{
    public void Test()
    {
        int a = 10;
        object b = a;
        int c = (int)b;
        Console.WriteLine(a);
        Console.WriteLine(b);
        Console.WriteLine(c);
    }
}