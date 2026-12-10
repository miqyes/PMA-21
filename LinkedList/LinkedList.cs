
namespace LinkedList;

public class LinkedList<T>
{
    private Node<T> head;
    private Node<T> tail;
    private int size;

    public int Size
    {
        get { return size; }
    }

    public T this[int index]
    {
        get
        {
            if (index < 0 || index >= size)
            {
                throw new IndexOutOfRangeException("Invalid list index.");
            }

            Node<T> temp = head;

            for (int i = 0; i < index; i++)
            {
                temp = temp.Next;
            }

            return temp.Element;
        }
    }

    public LinkedList()
    {
        head = null;
        tail = null;
        size = 0;
    }

    public void add(T item)
    {
        Node<T> node = new Node<T>(item);

        if (head == null)
        {
            head = node;
            tail = node;
        }
        else
        {
            node.Previous = tail;
            tail.Next = node;
            tail = node;
        }

        size++;
    }

    public void insertByIndex(int index, T item)
    {
        if (index < 0 || index > size)
        {
            throw new Exception("Invalid index.");
        }

        Node<T> node = new Node<T>(item);

        if (index == size)
        {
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
        }
        else if (index == 0)
        {
            node.Next = head;
            head.Previous = node;
            head = node;
        }
        else
        {
            Node<T> temp = head;

            for (int i = 0; i < index; i++)
            {
                temp = temp.Next;
            }

            Node<T> previousNode = temp.Previous;

            previousNode.Next = node;
            node.Previous = previousNode;
            node.Next = temp;
            temp.Previous = node;
        }

        size++;
    }

    public void delete(T item)
    {
        Node<T> temp = head;

        while (temp != null)
        {
            if (temp.Element.Equals(item))
            {
                if (temp.Previous != null)
                {
                    temp.Previous.Next = temp.Next;
                }
                else
                {
                    head = temp.Next;
                }

                if (temp.Next != null)
                {
                    temp.Next.Previous = temp.Previous;
                }
                else
                {
                    tail = temp.Previous;
                }

                size--;
                return;
            }

            temp = temp.Next;
        }

        throw new Exception("Element was not found.");
    }

    public void deleteByIndex(int index)
    {
        if (index < 0 || index >= size)
        {
            throw new Exception("Invalid index.");
        }

        Node<T> node = head;

        for (int i = 0; i < index; i++)
        {
            node = node.Next;
        }

        if (node.Previous != null)
        {
            node.Previous.Next = node.Next;
        }
        else
        {
            head = node.Next;
        }

        if (node.Next != null)
        {
            node.Next.Previous = node.Previous;
        }
        else
        {
            tail = node.Previous;
        }

        size--;
    }

    public void clear()
    {
        head = null;
        tail = null;
        size = 0;
    }
}
