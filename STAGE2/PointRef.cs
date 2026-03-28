namespace STAGE2;

public class PointRef
{
    public int X { get; set; }
    public int Y { get; set; }
    
    public PointRef () {} //чого він пустий
    
    public string Print() {
// TODO: print coordinates
        return $" coordinates PointRef = [{this.X}, {this.Y}] ";
    }
}
