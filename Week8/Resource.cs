namespace Week8;

public abstract class Resource
{
    public string Name { get; }
    public bool IsOpen { get; }
    public abstract void Open();
    public abstract void Close(); 
}