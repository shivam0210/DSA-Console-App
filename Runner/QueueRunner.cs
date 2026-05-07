using System;
using DsaCode.Queue;

namespace DsaCode.Runner
{
    public class QueueRunner
    {
        public void Run()
        {
            Console.WriteLine("Select Queue Problem: ");
            Console.WriteLine("1. Queue using Array");

            int choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1: new QueueUsingArray().Run();
                    break;
                default: Console.WriteLine("Invalid Choice");
                    break;
            }
        }
    }    
}