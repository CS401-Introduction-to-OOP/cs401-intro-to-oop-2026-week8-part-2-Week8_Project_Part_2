namespace Week8
{
    class Program
    {
        public static void Main()
        {
            var file = new FileResource("report.txt");
            var network = new NetworkResource("api.company.local");
            var manager = new ResourceManager<Resource>();

// 1. Add resources to manager
            manager.Add(file);
// 2. Open all resources
            manager.OpenAll();
// 3. Demonstrate using with one disposable resource
            using (var tFile = new FileResource("t.txt"))
            {
                tFile.Open();
            }

// 4. Close all resources
            manager.CloseAll();
            Console.WriteLine("Done.");

            // Second task
            // Value type demo
            Point p1 = new Point { X = 1, Y = 2 };
            Point p2 = p1;

            p2.X = 11;//создаємо нову копію
            p1.Print();
            p2.Print();
            Console.WriteLine();
// Reference type demo
            PointRef r1 = new PointRef { X = 1, Y = 2 };
            PointRef r2 = r1;
            //копіюється покликання 
            r2.X = 11;
            r1.Print(); //Виведе х=11, у=2
            r2.Print(); //Виведе х=11, у=2
            Console.WriteLine();
// Boxing demo
            BoxingTester.Test();
        //Task 3
        var container = new DataContainer<DataItem>();
            for (int i = 0; i < 10000; i++)
        {
            var item = new DataItem
            {
                Id = $"item-{i}",
                Payload = new byte[1024]
            };
container.AddItem(item);
        }
        Console.WriteLine($"Total size before GC: {container.GetTotalSize()} bytes");
GC.Collect();
GC.WaitForPendingFinalizers();
GC.Collect();
Console.WriteLine("GC.Collect() was called.");
        Console.WriteLine($"Total size after GC: {container.GetTotalSize()} bytes");
        }
    }
}