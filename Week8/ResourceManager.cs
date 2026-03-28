using System.ComponentModel;

namespace Week8;

public class ResourceManager<T> where T : Resource
{
    private readonly List<T> _resources = new();
    public void Add(T resource)
    {
        _resources.Add(resource); 
        throw new NotImplementedException();
    }
    public void OpenAll()
    {
        foreach (var res  in _resources)
        {
            res.Open();
        }
        throw new NotImplementedException();
    }
    public void CloseAll()
    {
        foreach (var res  in _resources)
        {
            res.Close();
        }
        throw new NotImplementedException();
    }
}