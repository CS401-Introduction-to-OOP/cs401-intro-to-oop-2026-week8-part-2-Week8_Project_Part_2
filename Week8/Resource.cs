namespace Week8;

public abstract class Resource
{
    protected string Name;
    protected bool IsOpen = false;
    
    public Resource(string name, bool isOpen)
    {
        Name = name;
        IsOpen = isOpen;
    }
    
    public abstract void Open();
    
    public abstract void Close();
}