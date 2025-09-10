using System;

namespace AtSD_Lab_4
{
    class Program
    {
        static void Main(string[] args)
        {
            //GraphWeigted graph = new GraphWeigted(1);
            //graph.AddVertex(2);
            //graph.AddVertex(3);
            //graph.AddVertex(4);
            //graph.AddVertex(5);
            //graph.AddVertex(6);

            //graph.AddEdge(1, 2, 7);
            //graph.AddEdge(1, 3, 9);
            //graph.AddEdge(1, 6, 14);

            //graph.AddEdge(2, 3, 10);
            //graph.AddEdge(2, 4, 15);

            //graph.AddEdge(3, 4, 11);
            //graph.AddEdge(3, 6, 2);

            //graph.AddEdge(4, 5, 6);

            //graph.AddEdge(5, 6, 9);

            GraphWeigted graph = new GraphWeigted(1);
            graph.AddVertex(4);
            graph.AddVertex(5);
            graph.AddVertex(2);
            graph.AddVertex(3);

            graph.AddEdge(1, 2, 10);
            graph.AddEdge(1, 5, 200);
            graph.AddEdge(1, 3, 100);

            graph.AddEdge(2, 3, 16);
            graph.AddEdge(2, 4, 50);
            graph.AddEdge(2, 5, 8);

            graph.AddEdge(3, 4, 3);

            graph.AddEdge(4, 5, 6);

            Console.WriteLine("Graph:");
            graph.Print();
            Console.WriteLine();

            graph.Dijkstra(1);

            graph.Kruskal();

            Console.ReadKey();
        }
    }
}
