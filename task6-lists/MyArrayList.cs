namespace Task6Lists;

public class MyArrayList<T>
{
    private T[] items;
    private int count;

    public MyArrayList(int capacity)
    {
        if (capacity < 0)
            throw new ArgumentOutOfRangeException(nameof(capacity), "capacity cannot be negative");

        items = new T[capacity];
        count = 0;
    }

    public int Count
    {
        get { return count; }
    }

    public int Capacity
    {
        get { return items.Length; }
    }

    public T this[int index]
    {
        get
        {
            CheckIndex(index);
            return items[index];
        }
        set
        {
            CheckIndex(index);
            items[index] = value;
        }
    }

    public void Add(T item)
    {
        if (count == items.Length)
            Grow();

        items[count] = item;
        count++;
    }

    public void Insert(int index, T item)
    {
        if (index < 0 || index > count)
            throw new ArgumentOutOfRangeException(nameof(index), $"index must be from 0 to {count}");

        if (count == items.Length)
            Grow();

        for (int i = count; i > index; i--)
            items[i] = items[i - 1];

        items[index] = item;
        count++;
    }

    public bool Remove(T item)
    {
        int index = IndexOf(item);
        if (index == -1)
            return false;

        RemoveAt(index);
        return true;
    }

    public void RemoveAt(int index)
    {
        CheckIndex(index);

        for (int i = index; i < count - 1; i++)
            items[i] = items[i + 1];

        items[count - 1] = default;
        count--;
    }

    public int IndexOf(T item)
    {
        for (int i = 0; i < count; i++)
        {
            if (Equals(items[i], item))
                return i;
        }
        return -1;
    }

    public void Clear()
    {
        for (int i = 0; i < count; i++)
            items[i] = default;
        count = 0;
    }

    public override string ToString()
    {
        string[] parts = new string[count];
        for (int i = 0; i < count; i++)
            parts[i] = $"{items[i]}";
        return "[" + string.Join(", ", parts) + "]";
    }

    private void Grow()
    {
        int newCapacity = (int)(items.Length * 1.5) + 1;
        T[] newItems = new T[newCapacity];

        for (int i = 0; i < count; i++)
            newItems[i] = items[i];

        items = newItems;
    }

    private void CheckIndex(int index)
    {
        if (index < 0 || index >= count)
            throw new ArgumentOutOfRangeException(nameof(index), $"index {index} is out of range, list has {count} elements");
    }
}
