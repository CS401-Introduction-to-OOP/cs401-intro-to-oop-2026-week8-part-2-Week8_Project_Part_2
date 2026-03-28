namespace Week8;

public abstract class Resource
{
    private string Name;
    private bool IsOpen;
    public abstract void Open();
    public abstract void Close();
}