using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using DsaCode.Interfaces;
/*
========================================
Problem: Graph Traversal (BFS + DFS)

Concept:
- Graph represented using Adjacency List
- BFS uses Queue (level-wise traversal)
- DFS uses Recursion (depth-first)

Approach:
- BFS:
    1. Start from source node
    2. Use queue + visited set
    3. Process neighbors level by level

- DFS:
    1. Use recursion
    2. Visit node → explore all neighbors
    3. Use visited set to avoid cycles

Time Complexity:
- BFS: O(V + E)
- DFS: O(V + E)

Space Complexity:
- O(V)

Use Cases:
- BFS → shortest path (unweighted)
- DFS → cycle detection, connectivity

========================================
*/

namespace DsaCode.Graphs
{
    /// <summary>
    /// Adjacency List Representation
    /// BFS -> Queue based
    /// DFS -> Recursion based
    /// </summary>
    public class GraphTraversal : IProblem
    {
        public void Run()
        {
            var graph = new Dictionary<int, List<int>>()
            {
                {1, new List<int>{2,3}},
                {2, new List<int>{1,4}},
                {3, new List<int>{1,5}},
                {4, new List<int>{2}},
                {5, new List<int>{3}}
            };

            Console.WriteLine("BFS Traversal: ");
            BFS(graph, 1);

            Console.WriteLine("\n DFS Traversal: ");
            var visited = new HashSet<int>();
            DFS(graph, 1, visited);  

        }

        // DFS: explores as deep as possible using recursion
        private void DFS(Dictionary<int, List<int>> graph, int node, HashSet<int> visited)
        {
            if(visited.Contains(node)) return;

            Console.Write(node + " ");
            visited.Add(node);
            
            foreach(var neighbor in graph[node])
            {
                DFS(graph, neighbor, visited);
            }
        }

        // BFS: explores nodes level by level using queue
        private void BFS(Dictionary<int, List<int>> graph, int start)
        {
            var queue = new Queue<int>();
            var visited = new HashSet<int>();

            queue.Enqueue(start);
            visited.Add(start);

            while(queue.Count > 0)
            {
                int node = queue.Dequeue();
                Console.Write(node + " ");

                foreach(var neighbor in graph[node])
                {
                    if (!visited.Contains(neighbor))
                    {
                        visited.Add(neighbor);
                        queue.Enqueue(neighbor);
                    }
                }
            }
        }


    }
    
}