using System;
using System.Collections.Generic;

namespace CollectionsApp
{
    public class LinkedList<T>
    {
        private Node<T> head;
        private Node<T> tail;
        private int size;

        public int Count => size;

        public void Add(T value)
        {
            Node<T> newNode = new Node<T>(value);

            if (head == null)
                head = tail = newNode;
            else
            {
                newNode.Previous = tail;
                tail.Next = newNode;
                tail = newNode;
            }

            size++;
        }

        public void Insert(int index, T value)
        {
            if (index < 0 || index > size)
                throw new ArgumentOutOfRangeException(nameof(index));

            if (index == size) { Add(value); return; }

            if (index == 0)
            {
                Node<T> newNode = new Node<T>(value);
                newNode.Next = head;
                head.Previous = newNode;
                head = newNode;
                size++;
                return;
            }

            Node<T> current = GetNodeAt(index);
            Node<T> inserted = new Node<T>(value);

            inserted.Previous = current.Previous;
            inserted.Next = current;
            current.Previous.Next = inserted;
            current.Previous = inserted;

            size++;
        }

        public T RemoveAt(int index)
        {
            if (index < 0 || index >= size)
                throw new ArgumentOutOfRangeException(nameof(index));

            Node<T> toRemove = GetNodeAt(index);

            if (toRemove.Previous != null)
                toRemove.Previous.Next = toRemove.Next;
            else
                head = toRemove.Next;

            if (toRemove.Next != null)
                toRemove.Next.Previous = toRemove.Previous;
            else
                tail = toRemove.Previous;

            size--;
            return toRemove.Value;
        }

        public bool Remove(T value)
        {
            int index = IndexOf(value);
            if (index == -1) return false;
            RemoveAt(index);
            return true;
        }

        public int IndexOf(T value)
        {
            Node<T> current = head;
            int index = 0;

            while (current != null)
            {
                if (Equals(current.Value, value)) return index;
                current = current.Next;
                index++;
            }
            return -1;
        }

        

        public void Clear()
        {
            head = null;
            tail = null;
            size = 0;
        }

        private Node<T> GetNodeAt(int index)
        {
            Node<T> current;
            if (index < size / 2)
            {
                current = head;
                for (int i = 0; i < index; i++)
                    current = current.Next;
            }
            else
            {
                current = tail;
                for (int i = size - 1; i > index; i--)
                    current = current.Previous;
            }
            return current;
        }

        public T[] ToArray()
        {
            T[] result = new T[size];
            Node<T> current = head;
            int i = 0;
            while (current != null)
            {
                result[i++] = current.Value;
                current = current.Next;
            }
            return result;
        }

        public static T GetByIndex<T> (LinkedList<T> list , int index)
        {
            if(index <0 || index >= list.Count )
                throw new ArgumentOutOfRangeException (nameof(index));

            LinkedListNode<T> current = LinkedList.Firstl;
            for(int i= 0; i<index; i++)
            {
                current = current.Next;
            }
            return current.Value;
        }

        public override string ToString() => "[" + string.Join(", ", ToArray()) + "]";
    }
}
