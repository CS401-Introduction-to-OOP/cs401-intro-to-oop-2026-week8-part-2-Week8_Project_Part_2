namespace Week8_2_Ostapova;

public abstract class Resource
{
    protected string _Name;
    protected bool _IsOpen;

    public Resource(string name) {
        this._IsOpen = false;
        this._Name = name;
    }
    
    
    public abstract void Open();
    public abstract void Close();

}