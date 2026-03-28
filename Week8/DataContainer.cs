using System.Numerics;

namespace Week8;

public class DataContainer<T> where T:DataItem
{
    private readonly List<T> _items = new();
    public void AddItem(T item)
    {
_items.Add(item);
    }
    public long GetTotalSize()
    {
        long tot = 0;
        foreach (var item in _items)
        {
            tot += item.GetSize(); 
        }

        return tot; 
    }
}