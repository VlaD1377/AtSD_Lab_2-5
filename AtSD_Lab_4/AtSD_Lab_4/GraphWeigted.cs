using System;
using System.Collections.Generic;
using System.Text;

namespace AtSD_Lab_4
{
    class GraphWeigted
    {
        public Vertex[] vertices;
        public GraphWeigted(int value)
        {
            vertices = new Vertex[1];
            vertices[0] = new Vertex(value);
        }
        public void AddVertex(int value)
        {
            if (GetIndex(value) != -1)
                return;
            Vertex[] new_array = new Vertex[vertices.Length + 1];
            for (int i = 0; i < vertices.Length; i++)
            {
                new_array[i] = vertices[i];
            }
            new_array[new_array.Length - 1] = new Vertex(value);
            for (int i = 0; i < new_array.Length - 1; i++)
            {
                for (int j = i + 1; j < new_array.Length; j++)
                {
                    if (new_array[i].value > new_array[j].value)
                    {
                        Vertex temp = new_array[i];
                        new_array[i] = new_array[j];
                        new_array[j] = temp;
                    }
                }
            }
            vertices = new_array;
        }
        public void AddEdge(int vertex_1, int vertex_2, int weight)
        {
            if (GetIndex(vertex_1) == -1 || GetIndex(vertex_2) == -1)
                return;
            foreach(Vertex v in vertices)
            {
                if(v.value == vertex_1)
                {
                    v.AddNeighbour(vertex_2, weight);
                    break;
                }
            }
            foreach (Vertex v in vertices)
            {
                if (v.value == vertex_2)
                {
                    v.AddNeighbour(vertex_1, weight);
                    break;
                }
            }
        }
        public int GetIndex(int vertex)
        {
            for (int i = 0; i < vertices.Length; i++)
            {
                if (vertices[i].value == vertex)
                    return i;
            }
            return -1;
        }
        public void Dijkstra(int vertex)
        {
            int index = GetIndex(vertex);
            if (index == -1)
                return;
            bool[] visited = new bool[vertices.Length];

            int?[] weights = new int?[vertices.Length];
            weights[index] = 0;

            int?[][] paths = new int?[vertices.Length][];
            paths[0] = new int?[1];
            paths[0][0] = vertex;
            for (int i = 1; i < paths.Length; i++)
                paths[i] = new int?[0];

            while(index != -1)
            {
                Vertex current = vertices[index].next;
                while (current != null)
                {
                    int current_index = GetIndex(current.value);
                    if (!visited[current_index])
                    {
                        if (weights[current_index] == null || weights[current_index] > current.weight + weights[index])
                        {
                            weights[current_index] = current.weight + weights[index];

                            int?[] new_array = new int?[paths[index].Length + 1];
                            Array.Copy(paths[index], new_array, paths[index].Length);
                            new_array[new_array.Length - 1] = current.value;
                            paths[current_index] = new_array;
                        }
                    }
                    current = current.next;
                }
                visited[index] = true;

                int new_index = -1;
                for(int j = 0; j < vertices.Length; j++)
                {
                    if (!visited[j])
                    {
                        if (new_index == -1 || weights[j] < weights[new_index])
                            new_index = j;
                    }
                }
                index = new_index;
            }

            Console.WriteLine("Dijkstra’s algorithm:");
            
            Console.WriteLine("Minimum distance to each vertex:");
            for (int i = 0; i < vertices.Length; i++)
            {
                int? weight = weights[i];
                if (weight == null)
                    Console.Write($"{vertices[i].value}(Infinite) ");
                else
                    Console.Write($"{vertices[i].value}({weights[i]}) ");
            }
            Console.WriteLine();

            Console.WriteLine("Shortest paths to each vertex:");
            for (int i = 0; i < paths.Length; i++)
            {
                Console.Write(vertices[i].value + " - ");
                if (paths[i].Length == 0)
                    Console.Write("No path");
                else
                {
                    for (int j = 0; j < paths[i].Length; j++)
                        Console.Write(paths[i][j] + " ");
                }
                Console.WriteLine();
            }
            Console.WriteLine();
        }
        public void Kruskal()
        {
            int[][] edges = new int[0][];
            int[][] STs = new int[0][];

            foreach (Vertex v in vertices)
            {
                Vertex current = v.next;
                while (current != null)
                {
                    bool find = false;
                    for (int i = 0; i < edges.Length; i++)
                    {
                        if(edges[i][0] == current.value && edges[i][1] == v.value)
                        {
                            find = true;
                            break;
                        }
                    }
                    if (!find)
                    {
                        int[][] new_array = new int[edges.Length + 1][];
                        Array.Copy(edges, new_array, edges.Length);
                        int[] temp = new int[3];
                        temp[0] = v.value;
                        temp[1] = current.value;
                        temp[2] = current.weight;
                        new_array[new_array.Length - 1] = temp;

                        for (int i = 1; i < new_array.Length; i++)
                        {
                            temp = new_array[i];
                            int j = i - 1;

                            while (j >= 0 && new_array[j][2] > temp[2])
                            {
                                new_array[j + 1] = new_array[j];
                                j--;
                            }
                            new_array[j + 1] = temp;
                        }
                        edges = new_array;
                    }
                    current = current.next;
                }
            }

            if (edges.Length == 0)
            {
                Console.WriteLine("Kruskal’s algorithm:");
                if (vertices.Length == 1)
                    Console.WriteLine(vertices[0].value);
                else
                    Console.WriteLine("Impossible to build MST");
                return;
            }

            GraphWeigted MST = new GraphWeigted(edges[0][0]);
            foreach (int[] edge in edges)
            {
                int[] find = new int[2];
                find[0] = -1;
                find[1] = -1;
                for (int i = 0; i < STs.Length; i++)
                {
                    for (int j = 0; j < STs[i].Length; j++)
                    {
                        if (STs[i][j] == edge[0])
                            find[0] = i;
                        else if (STs[i][j] == edge[1])
                            find[1] = i;
                    }
                }
                if (find[0] == find[1])
                {
                    if(find[0] == -1)
                    {
                        int[][] new_array = new int[STs.Length + 1][];
                        Array.Copy(STs, new_array, STs.Length);
                        new_array[new_array.Length - 1] = new int[2];
                        new_array[new_array.Length - 1][0] = edge[0];
                        new_array[new_array.Length - 1][1] = edge[1];
                        STs = new_array;

                        MST.AddVertex(edge[0]);
                        MST.AddVertex(edge[1]);
                        MST.AddEdge(edge[0], edge[1], edge[2]);
                    }
                }
                else if(find[0] != -1 && find[1] != -1)
                {
                    int[] new_sub_array = new int[STs[find[0]].Length + STs[find[1]].Length];
                    Array.Copy(STs[find[0]], new_sub_array, STs[find[0]].Length);
                    Array.Copy(STs[find[1]], 0, new_sub_array, STs[find[0]].Length, STs[find[1]].Length);

                    int[][] new_array = new int[STs.Length - 1][];
                    for (int i = 0, j = 0; i < STs.Length; i++)
                    {
                        if (i != find[0] && i != find[1])
                        {
                            new_array[j] = STs[i];
                            j++;
                        }
                    }
                    new_array[new_array.Length - 1] = new_sub_array;
                    STs = new_array;

                    MST.AddEdge(edge[0], edge[1], edge[2]);
                }
                else
                {
                    int index = find[0];
                    int old_vertex = edge[0];
                    int new_vertex = edge[1];
                    if (find[0] == -1)
                    {
                        index = find[1];
                        old_vertex = edge[1];
                        new_vertex = edge[0];
                    }

                    int[] new_array = new int[STs[index].Length + 1];
                    Array.Copy(STs[index], new_array, STs[index].Length);
                    new_array[new_array.Length - 1] = new_vertex;
                    STs[index] = new_array;

                    MST.AddVertex(new_vertex);
                    MST.AddEdge(old_vertex, new_vertex, edge[2]);
                }
                if (STs[0].Length == vertices.Length)
                    break;
            }

            Console.WriteLine("Kruskal’s algorithm:");

            if (STs[0].Length < vertices.Length)
            {
                Console.WriteLine("Impossible to build MST");
                return;
            }
            else
            {
                Console.WriteLine("MST:");
                MST.Print();
            }

            int?[,] matrix = new int?[vertices.Length, vertices.Length];
            foreach (Vertex v in MST.vertices)
            {
                Vertex current = v.next;
                while (current != null)
                {
                    matrix[v.value - 1, current.value - 1] = current.weight;
                    current = current.next;
                }
            }

            Console.WriteLine("Adjacency matrix:");
            for (int i = 0; i < vertices.Length; i++)
            {
                for (int j = 0; j < vertices.Length; j++)
                {
                    if (matrix[i, j] == null)
                        Console.Write("I ");
                    else
                        Console.Write(matrix[i, j] + " ");
                }
                Console.WriteLine();
            }
        }
        public void Print()
        {
            foreach (Vertex v in vertices)
            {
                v.Print();
                Console.WriteLine();
            }
        }
    }
}
