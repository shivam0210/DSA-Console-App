using System;
using DsaCode.Stack;

namespace DsaCode.Runner
{
    public class StackRunner
    {
        
        public void Run()
        {
            Console.WriteLine("Select Stack Problem");
            Console.WriteLine("1. Valid Parentheses");

            int choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1: new ValidParentheses().Run();
                    break;
                default: Console.WriteLine("Invalid Choice");
                    break;
            }
        }
    }
}