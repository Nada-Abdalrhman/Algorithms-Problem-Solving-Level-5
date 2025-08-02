namespace Algorithms___Problem_Solving_Level_5;
using DblLinkedList;
using DynamicArray;
class Program
{
    static void Main(string[] args)
    {
        //ClsBblLinkedList<int> MyBblLinkedList = new ClsBblLinkedList<int>();
        //MyBblLinkedList.InsertAtBeginning(5);
        //MyBblLinkedList.InsertAtBeginning(4);
        //MyBblLinkedList.InsertAtBeginning(3);
        //MyBblLinkedList.InsertAtBeginning(2);
        //MyBblLinkedList.InsertAtBeginning(1);
        //Console.WriteLine($"Linked List Content: ");
        //MyBblLinkedList.PrintList();
        //MyBblLinkedList.Reverse();
        //MyBblLinkedList.PrintList();
        //Console.WriteLine($"Number of items in the linked list = {MyBblLinkedList.Size()} ");
        // MyBblLinkedList.Clear();
        // Console.WriteLine($"Is Empty = {MyBblLinkedList.IsEmpty()} ");
        //Console.WriteLine($"Node Value in index 3 Using GetNode = {MyBblLinkedList.GetNode(3).Value} ");
        //Console.WriteLine($"Node Value in index 3 Using Index = {MyBblLinkedList[3].Value} ");
        //Console.WriteLine($"Node Value in index 3 Using GetItem = {MyBblLinkedList.GetItem(3)} ");
        //MyBblLinkedList.UpdateItem(3, 100);
        //Console.WriteLine($"Node Value in index 3 Using GetItem = {MyBblLinkedList.GetItem(3)} ");
        //MyBblLinkedList.PrintList();
        //MyBblLinkedList.InsertAfter(3, 200);
        //Console.WriteLine($"After Inserting 200 after 100:");
        //MyBblLinkedList.PrintList();
        //ClsBblLinkedList<int>.Node N1 = MyBblLinkedList.Find(2);
        //if (N1 != null)
        //    Console.WriteLine($"Node with value 2 is Found :-)");
        //else
        //    Console.WriteLine($"Node is not Found :-)");
        //MyBblLinkedList.InsertAfter(N1, 500);
        //Console.WriteLine($"After Inserting 500 after 2:");
        //MyBblLinkedList.PrintList();

        //MyBblLinkedList.InsertAtEnd(700);
        //Console.WriteLine($"After Inserting 700 at end:");
        //MyBblLinkedList.PrintList();

        //Console.WriteLine($"Number of items in the linked list = {MyBblLinkedList.Size()} ");

        //ClsBblLinkedList<int>.Node N2 = MyBblLinkedList.Find(4);
        //MyBblLinkedList.DeleteNode(N2);
        //Console.WriteLine($"After Deleting 4: ");
        //MyBblLinkedList.PrintList();

        //MyBblLinkedList.DeleteFirstNode();
        //Console.WriteLine($"After Deleting First Node: ");
        //MyBblLinkedList.PrintList();

        //MyBblLinkedList.DeleteLastNode();
        //Console.WriteLine($"After Deleting Last Node: ");
        //MyBblLinkedList.PrintList();
        //Console.WriteLine($"Number of items in the linked list = {MyBblLinkedList.Size()} ");
        // =========================
        ClsDynamicArray<int> MyDynamicArray = new ClsDynamicArray<int>(5);
        MyDynamicArray.SetItem(0, 10);
        MyDynamicArray.SetItem(1, 20);
        MyDynamicArray.SetItem(2, 30);
        MyDynamicArray.SetItem(3, 40);
        MyDynamicArray.SetItem(4, 50);
        MyDynamicArray.PrintList();
        MyDynamicArray.Resize(10);
        MyDynamicArray.PrintList();
        //MyDynamicArray.Resize(2);
        //MyDynamicArray.PrintList();
        //MyDynamicArray.Resize(10);
        //MyDynamicArray.PrintList();
        //Console.WriteLine($" 2 => {MyDynamicArray.GetItem(1)}");
        //MyDynamicArray.Reverse();
        //MyDynamicArray.PrintList();
        //MyDynamicArray.Clear();
        //MyDynamicArray.PrintList();
        MyDynamicArray.DeleteItemAt(2);
        MyDynamicArray.PrintList();
        MyDynamicArray.InsertAtBeginning(400);
        MyDynamicArray.PrintList();
        MyDynamicArray.InsertAfter(4, 500);
        MyDynamicArray.PrintList();
        MyDynamicArray.InsertAtEnd(800);
        MyDynamicArray.PrintList();


        Console.ReadKey();
    }
}

