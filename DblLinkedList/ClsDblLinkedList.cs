namespace DblLinkedList;

public class ClsBblLinkedList<T>
{
    protected int _Size = 0;
    public class Node
    {
        public T Value { get; set; }
        public Node Next { get; set; }
        public Node Previous { get; set; }
    }
    public Node Head = null;
    public void InsertAtBeginning(T value)
    {
        Node newNode = new Node { Value = value, Next = Head, Previous = null};
        if (Head != null)
            Head.Previous = newNode;
        Head = newNode;
        _Size++;
    }
    public void PrintList()
    {
        Node current = Head;
        while (current != null)
        {
            Console.Write($"{current.Value} ");
            current = current.Next;
        }
        Console.Write($"\n");
    }
    public Node Find(T value)
    {
        Node current = Head;
        while(current != null)
        {
            if(current.Value.Equals(value))
                return current;
            current = current.Next;
        }
        return null;
    }
    public void InsertAfter(Node current, T value)
    {
        if (current == null)
            return;
        Node newNode = new Node { Value = value, Next = current.Next, Previous = current};
        if (current.Next != null)
            newNode.Next.Previous = newNode;
        current.Next = newNode;
        _Size++;
    }
    public void InsertAtEnd(T value)
    {
        Node newNode = new Node { Value = value, Next = null};
        if(Head == null)
        {
            newNode.Previous = null;
            Head = newNode;
            _Size++;
            return;
        }
        Node current = Head;
        while (current.Next != null)
        {
            current = current.Next;
        }
        current.Next = newNode;
        newNode.Previous = current;
        _Size++;
    }
    public void DeleteNode(Node NodeToDelete)
    {
        if (Head == null || NodeToDelete == null)
            return;
        if (NodeToDelete.Previous != null)
            NodeToDelete.Previous.Next = NodeToDelete.Next;
        else
            Head = NodeToDelete.Next;
        if (NodeToDelete.Next != null)
            NodeToDelete.Next.Previous = NodeToDelete.Previous;
        _Size--;
    }
    public void DeleteFirstNode()
    {
        if (Head == null)
            return;
        Head = Head.Next;
        if (Head != null)
            Head.Previous = null;
        _Size--;
    }
    public void DeleteLastNode()
    {
        if (Head == null)
            return;
        if(Head.Next == null)
        {
            Head = null;
            _Size--;
            return;
        }
        Node current = Head;
        while (current.Next.Next != null)
        {
            current = current.Next;
        }
        current.Next = null;
        _Size--;
    }
    public int Size()
    {
        return _Size;
    }
    public bool IsEmpty()
    {
        return _Size == 0;
    }
    public void Clear()
    {
        while(_Size > 0)
        {
            DeleteFirstNode();
        }
    }
    public void Reverse()
    {
        Node current = Head;
        Node temp = null;

        while (current != null)
        {
            temp = current.Previous;
            current.Previous = current.Next;
            current.Next = temp;
            current = current.Previous;
        }

        if (temp != null)
            Head = temp.Previous;
    }
    public Node GetNode(int index)
    {
        int counter = 0;
        if (index > _Size - 1 || index < 0)
            return null;

        Node current = Head;
        while(current != null && current.Next != null)
        {
            if (counter == index)
                break;

            current = current.Next;
            counter++;
        }

        return current;
    }
    public Node this[int index]
    {
        get
        {
            return GetNode(index);
        }
    }
    public T? GetItem(int index)
    {
        Node itemNode = GetNode(index);
        if (itemNode == null)
            return default(T);
        else
            return itemNode.Value;
    }
    public bool UpdateItem(int index, T value)
    {
        Node node = GetNode(index);
        if (node != null)
        {
            node.Value = value;
            return true;
        }
        else
            return false;
    }
    public bool InsertAfter(int index, T value)
    {
        Node node = GetNode(index);
        if (node != null)
        {
            InsertAfter(node, value);
            return true;
        }
        else
            return false;
    }
}