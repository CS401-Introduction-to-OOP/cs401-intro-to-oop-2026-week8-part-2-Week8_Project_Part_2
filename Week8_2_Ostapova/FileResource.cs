namespace Week8_2_Ostapova;

public class FileResource : Resource, IDisposable
{
    public FileResource(string name) : base(name) {
    }
    
    public override void Open() {
// TODO: implement
        this._IsOpen = true;
    }
    
    public override void Close() {
// TODO: implement
        this._IsOpen = false;
    }
    
    public void Dispose() {
// TODO: call Close() and print diagnostic message
        Close();
        Console.WriteLine($"resourse {this._Name} was disposed");
    }
}