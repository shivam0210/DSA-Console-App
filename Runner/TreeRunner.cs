using DsaCode.Trees;

namespace DsaCode.Runner
{
    public class TreeRunner()
    {
        public void Run()
        {
            Console.WriteLine("Select Tree Problem: ");
            Console.WriteLine("1. Binary Tree Traversal");

            int choice = int.Parse(Console.ReadLine());

            switch( choice)
            {
                case 1: new BinaryTreeTraversal().Run();
                    break;
                default: Console.WriteLine("Invalid Choice");
                    break;
            }

        }
    }    
}