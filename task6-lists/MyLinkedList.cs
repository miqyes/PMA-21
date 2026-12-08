namespace Task6Lists;

public class MyLinkedList<T>
{
    private Node<T> head;
    private Node<T> tail;
    private int count;

    public int Count
    {
        get { return count; }
    }

    public T this[int index]
    {
        get { return GetNode(index).Value; }
        set { GetNode(index).Value = value; }
    }

    public void Add(T item)
    {
        Node<T> node = new Node<T>(item);

        if (head == null)
        {
            head = node;
            tail = node;
        }
        else
        {
            tail.Next = node;
            node.Previous = tail;
            tail = node;
        }

        count++;
    }

    public void Insert(int index, T item)
    {
        if (index < 0 || index > count)
            throw new ArgumentOutOfRangeException(nameof(index), $"index must be from 0 to {count}");

        if (index == count)
        {
            Add(item);
            return;
        }

        Node<T> current = GetNode(index);
        Node<T> node = new Node<T>(item);

        node.Next = current;
        node.Previous = current.Previous;

        if (current.Previous == null)
            head = node;
        else
            current.Previous.Next = node;

        current.Previous = node;
        count++;
    }

    public bool Remove(T item)
    {
        Node<T> current = head;

        while (current != null)
        {
            if (Equals(current.Value, item))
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

    public void Clear()
    {
        head = null;
        tail = null;
        count = 0;
    }

    public override string ToString()
    {
        List<string> parts = new List<string>();
        Node<T> current = head;

        while (current != null)
        {
            parts.Add($"{current.Value}");
            current = current.Next;
        }

        return "[" + string.Join(" <-> ", parts) + "]";
    }

    public string ToReversedString()
    {
        List<string> parts = new List<string>();
        Node<T> current = tail;

        while (current != null)
        {
            parts.Add($"{current.Value}");
            current = current.Previous;
        }

        return "[" + string.Join(" <-> ", parts) + "]";
    }

    private void RemoveNode(Node<T> node)
    {
        if (node.Previous == null)
            head = node.Next;
        else
            node.Previous.Next = node.Next;

        if (node.Next == null)
            tail = node.Previous;
        else
            node.Next.Previous = node.Previous;

        count--;
    }

    private Node<T> GetNode(int index)
    {
        if (index < 0 || index >= count)
            throw new ArgumentOutOfRangeException(nameof(index), $"index {index} is out of range, list has {count} elements");

        Node<T> current;

        if (index < count / 2)
        {
            current = head;
            for (int i = 0; i < index; i++)
                current = current.Next;
        }
        else
        {
            current = tail;
            for (int i = count - 1; i > index; i--)
                current = current.Previous;
        }

        return current;
    }
}
