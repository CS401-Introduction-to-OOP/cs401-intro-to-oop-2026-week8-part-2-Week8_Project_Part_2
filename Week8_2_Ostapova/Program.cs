// See https://aka.ms/new-console-template for more information
namespace Week8_2_Ostapova;
class Program
{
    static void Main() {
        var file = new FileResource("report.txt");
        var network = new NetworkResource("api.company.local");
        var manager = new ResourceManager<Resource>();
        
       // TODO:
       // 1. Add resources to manager
       manager.Add(file);
       manager.Add(network);
       
       // 2. Open all resources
       manager.OpenAll();
       
       // 3. Demonstrate using with one disposable resource
       using (var i = new FileResource("Timoshenko")) {
           i.Open();
       }
       
       // 4. Close all resources
        manager.CloseAll();
    }
}