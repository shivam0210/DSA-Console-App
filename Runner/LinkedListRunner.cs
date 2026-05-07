using System;
using DsaCode.LinkedList;

namespace DsaCode.Runner
{
    public class LinkedListRunner
    {
        public void Run()
        {
            Console.WriteLine("Select LinkedList Problem");
            Console.WriteLine("1. Reverse Linked List");

            int choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1: new ReverseLinkedList().Run();
                    break;
                
                default: Console.WriteLine("Invalid Choice");
                    break;
            }
        }
    }
}