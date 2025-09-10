using System;
using System.Collections.Generic;
using System.Text;

namespace AtSD_Lab_4
{
    class Vertex
    {
        public int value;
        public Vertex next;
        public int weight;
        public Vertex(int value)
        {
            this.value = value;
        }
        public Vertex(int value, int weight)
        {
            this.value = value;
            this.weight = weight;
        }
        public void AddNeighbour(int value, int weight)
        {
            if (Search(value))
                return;
            if (next != null)
            {
                if (next.value > value)
                {
                    Vertex temp = next;
                    next = new Vertex(value, weight);
                    next.next = temp;
                }
                else
                    next.AddNeighbour(value, weight);
            }   
            else
                next = new Vertex(value, weight);
        }
        public bool Search(int vertex)
        {
            Vertex current = this;
            while(current != null)
            {
                if (current.value == vertex)
                    return true;
                current = current.next;
            }
            return false;
        }
        public void Print()
        {
            Console.Write(this.value + " ");
            Vertex current = this.next;
            while (current != null)
            {
                Console.Write($"{current.value}({current.weight}) ");
                current = current.next;
            }
        }
    }
}
