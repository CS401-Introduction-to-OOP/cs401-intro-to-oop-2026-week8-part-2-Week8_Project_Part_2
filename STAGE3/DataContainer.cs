using System.Collections.Generic;
using System.Diagnostics;

namespace STAGE3;

public class DataContainer<T> where T : DataItem
{
    private readonly List<T> _items = new();
    
    public void AddItem(T item) {
// TODO: add item to internal list
        this._items.Add(item);
    }
    
    public long GetTotalSize() {
// TODO: sum size of all items
        long summ = 0;
        foreach (var i in this._items) {
            summ += i.GetSize();
        }

        return summ;
    }
}