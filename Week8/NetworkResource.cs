using System.Net.NetworkInformation;

namespace Week8;

public class NetworkResource:Resource, IDisposable
{
    public NetworkResource(string name) : base(name)
    {
    }

    public override void Open()
    {
        if (!IsOpen)
        {
            Console.WriteLine($"Name: {Name} is connected.");
            IsOpen = true; 
        }
        throw new NotImplementedException();
        
    }

    public override void Close()
    {
        if (IsOpen)
        {
            Console.WriteLine($"Name: {Name} is disconnected.");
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