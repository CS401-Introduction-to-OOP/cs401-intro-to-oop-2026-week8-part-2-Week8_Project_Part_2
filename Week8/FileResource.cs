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
        throw new NotImplementedException();

    }

    public override void Close()
    {
        if (IsOpen)
        {
            Console.WriteLine($"Name: {Name} is closed.");
            IsOpen = false;
        }
        throw new NotImplementedException();


    }

    public void Dispose()
    {
      Close();
      Console.WriteLine($"Name: {Name} disposed.");
      throw new NotImplementedException();

    }
}