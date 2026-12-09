using System;

namespace CollectionsApp
{
    public class ArrayList<T>
    {
        private T[] items;
        private int size;

        public ArrayList()
        {
            items = new T[10];
            size = 0;
        }

        public int Count => size;
        public int Capacity => items.Length;

        public void Add(T item)
        {
            EnsureCapacity();
            items[size++] = item;
        }

        public void Insert(int index, T item)
        {
            if (index < 0 || index > size)
                throw new ArgumentOutOfRangeException(nameof(index));

            EnsureCapacity();

            for (int i = size; i > index; i--)
                items[i] = items[i - 1];

            items[index] = item;
            size++;
        }

        public T RemoveAt(int index)
        {
            if (index < 0 || index >= size)
                throw new ArgumentOutOfRangeException(nameof(index));

            T removed = items[index];

            for (int i = index; i < size - 1; i++)
                items[i] = items[i + 1];

            items[--size] = default;
            return removed;
        }

        public bool Remove(T item)
        {
            int index = IndexOf(item);
            if (index == -1) return false;
            RemoveAt(index);
            return true;
        }

        public int IndexOf(T item)
        {
            for (int i = 0; i < size; i++)
                if (Equals(items[i], item)) return i;
            return -1;
        }

        public T this[int index]
        {
            get
            {
                if (index < 0 || index >= size)
                    throw new ArgumentOutOfRangeException(nameof(index));
                return items[index];
            }
            set
            {
                if (index < 0 || index >= size)
                    throw new ArgumentOutOfRangeException(nameof(index));
                items[index] = value;
            }
        }

        public void Clear()
        {
            Array.Clear(items, 0, size);
            size = 0;
        }

        private void EnsureCapacity()
        {
            if (size < items.Length) return;

            int newCapacity = (int)(items.Length * 1.5) + 1;
            T[] newArray = new T[newCapacity];
            Array.Copy(items, newArray, size);
            items = newArray;
        }

        public T[] ToArray()
        {
            T[] result = new T[size];
            Array.Copy(items, result, size);
            return result;
        }

        public override string ToString() => "[" + string.Join(", ", ToArray()) + "]";
    }
}
