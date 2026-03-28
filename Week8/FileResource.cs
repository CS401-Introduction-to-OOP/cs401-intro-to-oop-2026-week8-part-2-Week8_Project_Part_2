namespace Week8;

public class FileResource: Resource, IDisposable
{
    public FileResource(string name) : base(name)
    {
    }

    public override void Open()
    {
        if (!IsOpen)
        {
            Console.WriteLine($"Name: {Name} is opened.");
            IsOpen = true; 
        }
        
    }

    public override void Close()
    {
        if (IsOpen)
        {
            Console.WriteLine($"Name: {Name} is closed.");
            IsOpen = false;
        }
    }

    public void Dispose()
    {
      Close();
      Console.WriteLine($"Name: {Name} disposed.");
    }
}