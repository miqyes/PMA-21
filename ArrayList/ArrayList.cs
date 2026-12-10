namespace List
{
    class ArrayList
    {
        private float[] array;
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
                return array.Length ;
            }
        }

       

        public ArrayList(int capacity)
        {
            array = new float[capacity];
            size=0;
        }

        public void Resize()
        {
            if (Size < array.Length)
            {
                return;
            }

            int newCapacity = array.Length * 3 / 2 + 1;
            float[] newArray = new float[newCapacity];

            for (int i = 0; i < Size; i++)
            {
                newArray[i] = array[i];
            }

            array = newArray;

        }

        
        public float this[int index]
        {
            get
            {
                if (index < 0 || index >= Size)
                {
                    throw new ArgumentOutOfRangeException();
                }

                return array[index];
            }
        }

        

        public void Add(float value)
        {
            Resize();
            array[Size] = value;
            size++;
        }

        public void DeleteIndex (int index)
        {
            if (index < 0  || index >= Size)
            {
                throw new();
            }

            for (int i = index; i < Size - 1; i++)
            {
                array[i] = array[i + 1];
            }

            size--;
        }
        
        public void DeleteValue(float value)
        {
            for (int i = 0; i < Size; i++)
            {
                if (array[i] == value)
                {
                    DeleteIndex(i);
                    return;
                }
            }

            throw new Exception("Element not found");
        }

       

        public void Insert(int index, float value)
        {
            if (index < 0 & index > Size)
            {
                throw new();
            }

            Resize();

            for (int i = Size; i > index; i--)
            {
                array[i] = array[i - 1];
            }

            array[index] = value;
            size++;
        }
        
        public void Clear()
        {
            for (int i = 0; i < Size; i++)
            {
                array[i] = default;
            }

            size = 0;
        }
        
    }
}
