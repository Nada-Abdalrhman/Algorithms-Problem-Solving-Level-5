namespace DynamicArray;

public class ClsDynamicArray<T>
{
    protected int _Size = 0;
    protected T[] _TempArray;
    public T[] OrignalArray;
    public ClsDynamicArray(int size = 0)
    {
        if (size < 0)
            size = 0;
        _Size = size;
        OrignalArray = new T[_Size];
    }
    public bool SetItem(int index, T value)
    {
        if(index >= _Size || _Size < 0)
        {
            return false;
        }
        OrignalArray[index] = value;
        return true;
    }
    public int Size()
    {
        return _Size;
    }
    public bool IsEmpty()
    {
        return _Size == 0;
    }
    public void PrintList()
    {
        for(int i = 0; i < _Size; i++)
        {
            Console.Write($"{OrignalArray[i]} ");
        }
        Console.WriteLine();
    }
    public void Resize(int newSize)
    {
        if (newSize == _Size || newSize < 0)
            return;
        _TempArray = new T[newSize];
        int copyCount = Math.Min(_Size, newSize);
        for(int i = 0; i < copyCount; i++)
        {
            _TempArray[i] = OrignalArray[i];
        }
        OrignalArray = _TempArray;
        _Size = newSize;
    }
    public T GetItem(int index)
    {
        return OrignalArray[index];
    }
    public void Reverse()
    {
        _TempArray = new T[_Size];
        int Counter = 0;
        for (int i = _Size - 1; i >= 0; i--)
        {
            _TempArray[Counter++] = OrignalArray[i];
        }
        OrignalArray = _TempArray;
    }
    public void Clear()
    {
        _Size = 0;
        _TempArray = new T[0];
        OrignalArray = _TempArray;
    }
    public bool DeleteItemAt(int index)
    {
        if (index >= _Size || index < 0)
            return false;
        _Size--;
        _TempArray = new T[_Size];
        for(int i = 0; i < index; i++)
        {
            _TempArray[i] = OrignalArray[i];
        }
        for (int i = index + 1; i < _Size + 1; i++)
        {
            _TempArray[i - 1] = OrignalArray[i];
        }
        OrignalArray = _TempArray;
        return true;
    }
    public void DeleteFirstItem()
    {
        DeleteItemAt(0);
    }
    public void DeleteLastItem()
    {
        DeleteItemAt(_Size - 1);
    }
    public int Find(T value)
    {
        for(int i = 0; i < _Size; i++)
        {
            if (OrignalArray[i].Equals(value))
            {
                return i;
            }
        }
        return -1;
    }
    public bool DeleteItem(T value)
    {
        int index = Find(value);
        if(index == -1)
        {
            return false;
        }
        DeleteItemAt(index);
        return true;
    }
    public bool InsertAt(int index, T value)
    {
        if (index > _Size || index < 0)
            return false;
        _Size++;
        _TempArray = new T[_Size];
        for (int i = 0; i < index; i++)
        {
            _TempArray[i] = OrignalArray[i];
        }
        _TempArray[index] = value;
        for (int i = index + 1; i < _Size - 1; i++)
        {
            _TempArray[i + 1] = OrignalArray[i];
        }
        OrignalArray = _TempArray;
        return true;
    }
    public void InsertAtBeginning(T value)
    {
        InsertAt(0, value);
    }
    public bool InsertBefore(int index,T value)
    {
        if (index < 1)
            return InsertAt(0, value);
        else
            return InsertAt(index - 1, value);
    }
    public bool InsertAfter(int index, T value)
    {
        if(index >= _Size)
            return InsertAt(_Size - 1, value);
        else
            return InsertAt(index + 1, value);
    }
    public void InsertAtEnd(T value)
    {
        InsertAt(_Size, value);
    }
}