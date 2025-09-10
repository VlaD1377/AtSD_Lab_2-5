using System;
using System.Collections.Generic;
using System.Text;

namespace AtSD_Lab_5
{
    class Graph
    {
        public int[,] matrix;
        public Graph(int n)
        {
            matrix = new int[n, n];
            var rand = new Random();
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    if (j > i)
                        matrix[i, j] = rand.Next(2);
                    else if (j < i)
                        matrix[i, j] = matrix[j, i];
                }
            }
        }
        public void Print()
        {
            int n = matrix.GetUpperBound(0) + 1;
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                    Console.Write(matrix[i, j] + " ");
                Console.WriteLine();
            }
        }
        public void Paint()
        {
            int n = matrix.GetUpperBound(0) + 1;
            int?[] vertices_colors = new int?[n];
            for(int i = 0; i < n; i++)
            {
                bool[] colors = new bool[n];
                for (int j = 0; j < n; j++)
                {
                    if(matrix[i, j] == 1 && vertices_colors[j] != null)
                    {
                        colors[Int32.Parse(vertices_colors[j].ToString())] = true;
                    }
                }
                for (int j = 0; j < colors.Length; j++)
                {
                    if (!colors[j])
                    {
                        vertices_colors[i] = j;
                        break;
                    }
                }
            }
            for (int i = 0; i < vertices_colors.Length; i++)
            {
                Console.WriteLine($"Vertex {i} - color {vertices_colors[i]}");
            }
        }
    }
}
