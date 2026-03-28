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

    }

    public override void Close()
    {
        if (IsOpen)
        {
            Console.WriteLine($"Name: {Name} is disconnected.");
            IsOpen = false;
        }

    }

    public void Dispose()
    {
        Close();
        Console.WriteLine($"Name: {Name} disposed.");
    }
}