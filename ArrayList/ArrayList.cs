namespace ArrayListProject;

public class ArrayList<T>
{
    private T[] array;
    private int capacity;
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
            return capacity;
        }
    }

    public T this[int index]
    {
        get
        {
            if (index < 0 || index >= size)
            {
                throw new Exception("Index is out of bounds for ArrayList");
            }
            return array[index];
        }
    }

    public ArrayList()
    {
        capacity = 10;
        array = new T[capacity];
        size = 0;
    }

    public ArrayList(int startCapacity)
    {
        capacity = startCapacity;
        array = new T[capacity];
        size = 0;
    }

    private void grow()
    {
        int newCapacity = (int)(capacity * 1.5 + 1);
        T[] newArray = new T[newCapacity];

        for (int i = 0; i < size; i++)
        {
            newArray[i] = array[i];
        }

        array = newArray;
        capacity = newCapacity;
    }

    public void add(T item)
    {
        if (size == capacity)
        {
            grow();
        }

        array[size] = item;
        size++;
    }

    public void insertByIndex(int index, T item)
    {
        if (index < 0 || index >= size)
        {
            throw new Exception("Index is out of bounds for ArrayList");
        }

        if (size == capacity)
        {
            grow();
        }

        for (int i = size; i > index; i--)
        {
            array[i] = array[i - 1];
        }

        array[index] = item;
        size++;
    }

    public void deleteByIndex(int index)
    {
        if (index < 0 || index >= size)
        {
            throw new Exception("Index is out of bounds for ArrayList");
        }

        for (int i = index; i < size - 1; i++)
        {
            array[i] = array[i + 1];
        }

        size--;
        array[size] = default;
    }

    public void delete(T item)
    {
        int index = -1;

        for (int i = 0; i < size; i++)
        {
            if (array[i].Equals(item))
            {
                index = i;
                break;
            }
        }

        if (index == -1)
        {
            throw new Exception("This element does not exist in the ArrayList.");
        }

        deleteByIndex(index);
    }

    public void clear()
    {
        for (int i = 0; i < size; i++)
        {
            array[i] = default;
        }
        size = 0;
    }
}