namespace Week8;

public static class BoxingTester
{
    public static void Test()
    {
        int a = 10;

// 1. box  into object
        object b = a; 
// 2. unbox back into int
        int c = (int)b; 
// 3. print all values
Console.WriteLine($"a={a}");//а як локальна змінна лежить в стеці 
Console.WriteLine($"b={b}");//б це покликання на об'єкт в купі
Console.WriteLine($"c={c}");//с це ми зробили знову value type, тобто по новому скопіювали в стек (відбувся unboxing)

// 4. add comments explaining what happens

    }
}