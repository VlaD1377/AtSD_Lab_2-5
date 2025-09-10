using System;

namespace AtSD_Lab_5
{
    class Program
    {
        static void Main(string[] args)
        {
            Graph graph = new Graph(6);
            graph.Print();
            graph.Paint();
            Console.ReadKey();
        }
    }
}
