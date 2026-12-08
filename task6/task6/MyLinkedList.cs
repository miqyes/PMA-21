using System.Text;
namespace task6;

public class MyLinkedList
{
    private Node? _head;
    private Node? _tail;

    public int Count { get; private set; }

    public void Add(int value)
    {
        Node newNode = new Node(value);

        if (_head == null)
        {
            _head = newNode;
            _tail = newNode;
        }
        else
        {
            _tail!.Next = newNode;
            newNode.Previous = _tail;
            _tail = newNode;
        }

        Count++;
    }

    private Node GetNode(int index)
    {
        if (index < 0 || index >= Count)
            throw new ArgumentOutOfRangeException(nameof(index));

        Node current = _head!;

        for (int i = 0; i < index; i++)
        {
            current = current.Next!;
        }

        return current;
    }

    public void Insert(int index, int value)
    {
        if (index < 0 || index > Count)
            throw new ArgumentOutOfRangeException(nameof(index));

        if (index == Count)
        {
            Add(value);
            return;
        }

        Node current = GetNode(index);
        Node newNode = new Node(value);

        newNode.Next = current;
        newNode.Previous = current.Previous;

        if (current.Previous == null)
            _head = newNode;
        else
            current.Previous.Next = newNode;

        current.Previous = newNode;

        Count++;
    }

    public bool Remove(int value)
    {
        Node? current = _head;

        while (current != null)
        {
            if (current.Value == value)
            {
                RemoveNode(current);
                return true;
            }

            current = current.Next;
        }

        return false;
    }

    public void RemoveAt(int index)
    {
        RemoveNode(GetNode(index));
    }

    private void RemoveNode(Node node)
    {
        if (node.Previous == null)
            _head = node.Next;
        else
            node.Previous.Next = node.Next;

        if (node.Next == null)
            _tail = node.Previous;
        else
            node.Next.Previous = node.Previous;

        Count--;
    }

    public void Clear()
    {
        _head = null;
        _tail = null;
        Count = 0;
    }

    public override string ToString()
    {
        StringBuilder text = new StringBuilder();
        Node? current = _head;

        while (current != null)
        {
            text.Append(current.Value);

            if (current.Next != null)
                text.Append(" ");

            current = current.Next;
        }

        return text.ToString();
    }
}