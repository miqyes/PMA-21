namespace LinkedListProject;

public class LinkedList<T>
{
    private Node<T> head;
    private Node<T> tail;
    private int size;

    public int Size
    {
        get
        {
            return size;
        }
    }

    public int Capacity
    {
        get
        {
            return size;
        }
    }

    public T this[int index]
    {
        get
        {
            if (index < 0 || index >= size)
            {
                throw new Exception("Index is out of bounds for LinkedList");
            }
            return getNode(index).Data;
        }
    }

    public LinkedList()
    {
        head = null;
        tail = null;
        size = 0;
    }

    // проходимо від голови до потрібного вузла
    private Node<T> getNode(int index)
    {
        Node<T> current = head;
        for (int i = 0; i < index; i++)
        {
            current = current.Next;
        }
        return current;
    }

    // "вирізаємо" вузол, з'єднуючи його сусідів між собою
    private void removeNode(Node<T> node)
    {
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

    public void add(T item)
    {
        Node<T> node = new Node<T>(item);

        if (size == 0)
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
            throw new Exception("Index is out of bounds for LinkedList");
        }

        if (index == size)
        {
            add(item);
            return;
        }

        Node<T> node = new Node<T>(item);

        if (index == 0)
        {
            node.Next = head;
            head.Previous = node;
            head = node;
        }
        else
        {
            Node<T> current = getNode(index);
            Node<T> before = current.Previous;

            before.Next = node;
            node.Previous = before;
            node.Next = current;
            current.Previous = node;
        }

        size++;
    }

    public void deleteByIndex(int index)
    {
        if (index < 0 || index >= size)
        {
            throw new Exception("Index is out of bounds for LinkedList");
        }

        removeNode(getNode(index));
    }

    public void delete(T item)
    {
        Node<T> current = head;

        while (current != null)
        {
            if (current.Data.Equals(item))
            {
                removeNode(current);
                return;
            }
            current = current.Next;
        }

        throw new Exception("This element does not exist in the LinkedList");
    }

    public void clear()
    {
        head = null;
        tail = null;
        size = 0;
    }
}