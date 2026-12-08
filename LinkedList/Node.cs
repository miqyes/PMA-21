namespace LinkedListProject;

public class Node<T>
{
    private T data;
    private Node<T> previous;
    private Node<T> next;

    public T Data
    {
        get
        {
            return data;
        }
    }

    public Node<T> Previous
    {
        get
        {
            return previous;
        }
        set
        {
            previous = value;
        }
    }

    public Node<T> Next
    {
        get
        {
            return next;
        }
        set
        {
            next = value;
        }
    }

    public Node(T data)
    {
        this.data = data;
        previous = null;
        next = null;
    }
}