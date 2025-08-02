using MyQueue;
namespace MyStack;

public class ClsMyStack<T> : ClsMyQueue<T>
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