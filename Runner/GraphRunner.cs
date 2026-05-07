using System;
using DsaCode.Graphs;

namespace DsaCode.Runner
{
    public class GraphRunner
    {
        public void Run(){

            Console.WriteLine("Select Graph Problem");
            Console.WriteLine("1. Graph Traversal (BFS + DFS)");

            int choice = int.Parse(Console.ReadLine());

            switch(choice)
            {
                case 1: new GraphTraversal().Run();
                    break;
                default: Console.WriteLine("Invalid choice");
                    break;
            }
        }
    }
}