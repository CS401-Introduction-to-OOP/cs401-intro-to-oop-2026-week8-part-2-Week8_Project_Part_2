
using Week8;

class Program
{
    public static void Main()
    {
        FileResource resource = new FileResource("File1", false);
        NetworkResource network = new NetworkResource("Network1", false);
        var manager = new Manager<Resource>();
        manager.Add(resource);
        manager.Add(network);
        using (var res = new FileResource("File1", false)) 
        {
            res.Open();
        }
        manager.OpenAll();
        manager.CloseAll();
    }
    
}