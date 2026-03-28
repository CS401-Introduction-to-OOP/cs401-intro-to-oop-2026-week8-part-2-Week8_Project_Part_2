namespace STAGE2;

public static class BoxingTester
{
    public static void Test()
    {
        int a = 10;
// TODO:
// 1. box a into object
        object toObject = a;
        
// 2. unbox back into int
        int toInt = (int)toObject;

// 3. print all values
        Console.WriteLine($"a - int: {a}");
        Console.WriteLine($"a - object: {toObject}");
        Console.WriteLine($"a - int from object: {toInt}");
        
// 4. add comments explaining what happens
        //ми значення а скопіювали в купу зі стеку, потім із купи у стек
    }
}