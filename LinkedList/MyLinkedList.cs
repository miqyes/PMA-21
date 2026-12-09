using System;
using System.Text;

public class MyLinkedList
{
    private Node head;
    private Node tail;
    private int size;

    public int Count
    {
        get { return size; }
    }
    
    public void Add(int value)
    {
        Node node = new Node(value);
        if (head == null)
        {
            head = node;
            tail = node;
        }
        else
        {
            tail.Next = node;
            node.Prev = tail;
            tail = node;
        }
        size++;
    }

    public void Insert(int index, int value)
    {
        if (index < 0 || index > size)
        {
            throw new ArgumentOutOfRangeException(nameof(index));
        }
        if (index == size)
        {
            Add(value);
            return;
        }

        Node node = new Node(value);
        if (index == 0)
        {
            node.Next = head;
            head.Prev = node;
            head = node;
        }
        else
        {
            Node current = GetNode(index);
            node.Prev = current.Prev;
            node.Next = current;
            current.Prev.Next = node;
            current.Prev = node;
        }
        size++;
    }

    public int Get(int index)
    {
        CheckIndex(index);
        return GetNode(index).Value;
    }

    public int RemoveAt(int index)
    {
        CheckIndex(index);
        Node current = GetNode(index);

        if (current.Prev == null)
        {
            head = current.Next;
        }
        else
        {
            current.Prev.Next = current.Next;
        }

        if (current.Next == null)
        {
            tail = current.Prev;
        }
        else
        {
            current.Next.Prev = current.Prev;
        }

        size--;
        return current.Value;
    }

    public void Clear()
    {
        head = null;
        tail = null;
        size = 0;
    }

    private Node GetNode(int index)
    {
        Node current;
        if (index < size / 2)
        {
            current = head;
            for (int i = 0; i < index; i++)
            {
                current = current.Next;
            }
        }
        else
        {
            current = tail;
            for (int i = size - 1; i > index; i--)
            {
                current = current.Prev;
            }
        }
        return current;
    }

    private void CheckIndex(int index)
    {
        if (index < 0 || index >= size)
        {
            throw new ArgumentOutOfRangeException(nameof(index));
        }
    }

    public override string ToString()
    {
        StringBuilder sb = new StringBuilder("[");
        Node current = head;
        while (current != null)
        {
            sb.Append(current.Value);
            if (current.Next != null)
            {
                sb.Append(", ");
            }
            current = current.Next;
        }
        sb.Append("]");
        return sb.ToString();
    }
}