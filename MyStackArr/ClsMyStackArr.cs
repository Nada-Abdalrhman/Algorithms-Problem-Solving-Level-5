using MyQueueArr;
namespace MyStackArr;

public class ClsMyStackArr<T> : ClsMyQueueArr<T>
{
    public void Push(T item)
    {
        _MyList.InsertAtBeginning(item);
    }
    public T Top()
    {
        return Front();
    }
    public T Bottom()
    {
        return Back();
    }
}