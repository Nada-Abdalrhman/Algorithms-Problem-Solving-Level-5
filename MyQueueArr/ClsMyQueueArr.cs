using DynamicArray;
namespace MyQueueArr;

public class ClsMyQueueArr<T>
{
    protected ClsDynamicArray<T> _MyList = new ClsDynamicArray<T>();
    public void Push(T item)
    {
        _MyList.InsertAtEnd(item);
    }
    public void Pop()
    {
        _MyList.DeleteFirstItem();
    }
    public void Print()
    {
        _MyList.PrintList();
    }
    public int Size()
    {
        return _MyList.Size();
    }
    public bool IsEmpty()
    {
        return _MyList.IsEmpty();
    }
    public T Front()
    {
        return _MyList.GetItem(0);
    }
    public T Back()
    {
        return _MyList.GetItem(Size() - 1);
    }
    public T GetItem(int index)
    {
        return _MyList.GetItem(index);
    }
    public void Reverse()
    {
        _MyList.Reverse();
    }
    public void UpdateValue(int index, T newValue)
    {
        _MyList.SetItem(index, newValue);
    }
    public void InsertAfter(int index, T newValue)
    {
        _MyList.InsertAfter(index, newValue);
    }
    public void InsertAtFront(T value)
    {
        _MyList.InsertAtBeginning(value);
    }
    public void InsertAtBack(T value)
    {
        _MyList.InsertAtEnd(value);
    }
    public void Clear()
    {
        _MyList.Clear();
    }
}