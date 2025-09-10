using System;

namespace AtSD_Lab_3
{
    class List
    {
        public int[] array;
        public int length;
        public List(int s)
        {
            array = new int[s];
            length = 0;
        }
        public void Add(int n)
        {
            if (isFull())
                Extend();
            array[length] = n;
            length++;
        }
        public void Delete(int n)
        {
            for (int i = 0; i < length; i++)
            {
                if(array[i] == n)
                {
                    for (int j = i; j < length - 1; j++)
                    {
                        array[j] = array[j + 1];
                    }
                    length--;
                    array[length] = 0;
                }
            }
        }
        public void Extend()
        {
            int[] new_arr;
            if (length > 0)
                new_arr = new int[array.Length * 2];
            else
                new_arr = new int[1];
            for (int i = 0; i < length; i++)
            {
                new_arr[i] = array[i];
            }
            array = new_arr;
        }
        public bool isEmpty()
        {
            return length == 0;
        }
        public bool isFull()
        {
            return array.Length == length;
        }
        public int Size()
        {
            return length;
        }
        public void HeapSort()
        {
            for (int i = length / 2 - 1; i >= 0; i--)
                CreateHeap(length, i);
            for (int i = length - 1; i >= 0; i--)
            {
                int temp = array[0];
                array[0] = array[i];
                array[i] = temp;
                CreateHeap(i, 0);
            }
        }
        private void CreateHeap(int size, int i)
        {
            int max = i;
            int left = 2 * i + 1;
            int right = 2 * i + 2;
            if(left < size)
            {
                if (array[left] > array[max])
                    max = left;
            }
            if(right < size)
            {
                if (array[right] > array[max])
                    max = right;
            }
            if (max != i)
            {
                int temp = array[i];
                array[i] = array[max];
                array[max] = temp;
                CreateHeap(size, max);
            }
        }
        public int[] Find_k_min(int k)
        {
            if (k > length)
                k = length;
            int[] min = new int[k];
            for (int i = 0; i < length; i++)
            {
                if (i < k)
                {
                    min[i] = array[i];
                    for (int j = i; j > 0; j--)
                    {
                        if (min[j] < min[j - 1])
                        {
                            int temp = min[j];
                            min[j] = min[j - 1];
                            min[j - 1] = temp;
                        }
                    }
                }
                else
                {
                    for (int j = 0; j < k; j++)
                    {
                        if (min[j] > array[i])
                        {
                            for (int q = k - 1; q > j; q--)
                            {
                                min[q] = min[q - 1];
                            }
                            min[j] = array[i];
                            break;
                        }
                    }
                }
            }
            return min;
        }
        public void Print()
        {
            for (int i = 0; i < length; i++)
            {
                Console.Write(array[i] + " ");
            }
            Console.WriteLine();
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            List list = new List(5);

            Console.WriteLine("List is empty: " + list.isEmpty());
            Console.WriteLine("List is full: " + list.isFull());
            Console.WriteLine("List size: " + list.Size());

            list.Add(1);
            list.Add(4);
            list.Add(3);
            list.Add(6);
            list.Add(-1);
            list.Add(2);
            list.Add(5);
            list.Add(0);
            list.Delete(5);
            list.Delete(3);
            list.Delete(7);
            list.Print();
            Console.WriteLine("List is empty: " + list.isEmpty());
            Console.WriteLine("List is full: " + list.isFull());
            Console.WriteLine("List size: " + list.Size());
            
            int[] min = list.Find_k_min(4);
            Console.WriteLine("k min elements: ");
            for (int i = 0; i < min.Length; i++)
            {
                Console.Write(min[i] + " ");
            }
            Console.WriteLine();

            list.HeapSort();
            list.Print();

            Console.ReadKey();
        }
    }
}
