
using Week8;

class Program
{
    public static void Main()
    {
        /*FileResource resource = new FileResource("File1", false);
        NetworkResource network = new NetworkResource("Network1", false);
        var manager = new Manager<Resource>();
        manager.Add(resource);
        manager.Add(network);
        using (var res = new FileResource("File1", false)) 
        {
            res.Open();
        }
        manager.OpenAll();
        manager.CloseAll();*/
        
        Point structOrigin = new Point(10, 10);
        Point structCopy = structOrigin;
        structCopy.X = 100;
        Console.Write("Origin: "); structOrigin.Print();
        Console.Write("Copy: "); structCopy.Print();
        
        PointRef classOrigin = new PointRef(10, 10);
        PointRef classCopy = classOrigin;
        classCopy.X = 100;
        Console.Write("Origin: "); classOrigin.Print();
        Console.Write("Copy: "); classCopy.Print();
        
        // при копіюванні структури створюється новий незалежний обєкт зміна
        // зміна якого не змінює саму структуру
        // для класів ми копіюємо лище посилання тому зміна копії впливає
        // на зміну оригіналу
    }
    
}