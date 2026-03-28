using System.Collections.Generic;
namespace Week8_2_Ostapova;

public class ResourceManager<T> where T : Resource
{
    private readonly List<T> _resources = new();
    public void Add(T resource) {
// TODO: add resource to list
        this._resources.Add(resource);
    }
    
    public void OpenAll() {
// TODO: open every resource
        foreach (T i in _resources) {
            i.Open();
        }
    }
    
    public void CloseAll() {
// TODO: close every resource
        foreach (T i in _resources) {
            i.Close();
        }
    }
}