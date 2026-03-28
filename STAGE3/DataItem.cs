namespace STAGE3;

public class DataItem
{
    public string Id { get; set; } = string.Empty;
    public byte[] Payload { get; set; } = Array.Empty<byte>();
    
    
    public long GetSize() {
// TODO: return payload size
        long LONG = this.Payload.Length;
        return LONG;
    }
}