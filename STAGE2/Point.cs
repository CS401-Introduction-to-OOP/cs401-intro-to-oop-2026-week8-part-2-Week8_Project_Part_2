namespace STAGE2;

public struct Point
{
    public int X { get; set; }
    public int Y { get; set; }

    public Point(int x, int y) {
        this.X = x;
        this.Y = y;
    }
    
    public string Print() {
// TODO: print coordinates
        return $" coordinates Point = [{this.X}, {this.Y}] ";
    }
}