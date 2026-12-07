namespace LinkedList;

class MyList<T>
{
    private int size;
    private Node<T>? head;
    private Node<T>? tail;

    private Node<T> getNode(int index)
    {
        if (index < 0 || index >= size)
        {
            throw new Exception("Index out of range");
        }

        Node<T> currentNode;
        if (index < size / 2)
        {
            currentNode = head!;
            for (int i = 0; i < index; i++)
            {
                currentNode = currentNode.Next!;
            }
        }
        else
        {
            currentNode = tail!;
            for (int i = size - 1; i > index; i--)
            {
                currentNode = currentNode.Prev!;
            }
        }

        return currentNode;
    }

    private void removeNode(Node<T> nodeToRemove)
    {
        if (nodeToRemove.Prev != null)
        {
            nodeToRemove.Prev.Next = nodeToRemove.Next;
        }
        else
        {
            head = nodeToRemove.Next;
        }

        if (nodeToRemove.Next != null)
        {
            nodeToRemove.Next.Prev = nodeToRemove.Prev;
        }
        else
        {
            tail = nodeToRemove.Prev;
        }

        size--;
    }

    public T getValue(int index)
    {
        return getNode(index).Value;
    }

    public int getSize()
    {
        return size;
    }

    public void addElement(T element)
    {
        Node<T> newNode = new Node<T>(element);
        if (tail == null)
        {
            head = newNode;
            tail = newNode;
        }
        else
        {
            tail.Next = newNode;
            newNode.Prev = tail;
            tail = newNode;
        }
        size++;
    }

    public void deleteByElement(T element)
    {
        Node<T>? currentNode = head;
        while (currentNode != null)
        {
            if (Equals(currentNode.Value, element))
            {
                removeNode(currentNode);
                return;
            }
            currentNode = currentNode.Next;
        }

        throw new Exception("Element not found");
    }

    public void deleteByIndex(int index)
    {
        removeNode(getNode(index));
    }

    public void insertElement(int index, T element)
    {
        if (index < 0 || index > size)
        {
            throw new Exception("Index out of range");
        }

        if (index == size)
        {
            addElement(element);
            return;
        }

        Node<T> nextNode = getNode(index);
        Node<T> newNode = new Node<T>(element);
        newNode.Next = nextNode;
        newNode.Prev = nextNode.Prev;

        if (nextNode.Prev != null)
        {
            nextNode.Prev.Next = newNode;
        }
        else
        {
            head = newNode;
        }

        nextNode.Prev = newNode;
        size++;
    }

    public override string ToString()
    {
        string result = "(";
        Node<T>? currentNode = head;
        while (currentNode != null)
        {
            result += currentNode.Value;
            if (currentNode.Next != null)
            {
                result += ") - (";
            }
            currentNode = currentNode.Next;
        }

        return result + ") ";
    }

    public void clear()
    {
        head = null;
        tail = null;
        size = 0;
    }
}
