using System;
using System.Text;

public class MyArrayList
{
    private int[] data;
    private int size;

    public MyArrayList()
    {
        data = new int[10];
        size = 0;
    }

    public int Size
    {
        get { return size; }
    }

    public int Capacity
    {
        get { return data.Length; }
    }

    private void Grow()
    {
        int newCapacity = (int)(data.Length * 1.5 + 1);
        int[] newData = new int[newCapacity];
        //for (int i = 0; i < size; i++)
        //{
          //  newData[i] = data[i];
        //}
        int[] newData = 
        data = newData;
    }

    public void Add(int value)
    {
        if (size == data.Length)
        {
            Grow();
        }
        data[size] = value;
        size++;
    }

    public void Insert(int index, int value)
    {
        if (index < 0 || index > size)
        {
            throw new ArgumentOutOfRangeException(nameof(index));
        }
        if (size == data.Length)
        {
            Grow();
        }
        for (int i = size; i > index; i--)
        {
            data[i] = data[i - 1];
        }
        data[index] = value;
        size++;
    }

    public int Get(int index)
    {
        CheckIndex(index);
        return data[index];
    }

    public int RemoveAt(int index)
    {
        CheckIndex(index);
        int removed = data[index];
        for (int i = index; i < size - 1; i++)
        {
            data[i] = data[i + 1];
        }
        size--;
        return removed;
    }

    public void Clear()
    {
        data = new int[10];
        size = 0;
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
        for (int i = 0; i < size; i++)
        {
            sb.Append(data[i]);
            if (i < size - 1)
            {
                sb.Append(", ");
            }
        }
        sb.Append("]");
        return sb.ToString();
    }
}