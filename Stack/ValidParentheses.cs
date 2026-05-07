using System;
using System.Collections.Generic;
using DsaCode.Interfaces;
 /*
    ========================================
    Problem: Valid Parentheses

    Concept:
    - Use stack to match opening and closing brackets

    Approach:
    1. Traverse string
    2. Push opening brackets onto stack
    3. For closing bracket:
        - Check if stack is empty → invalid
        - Pop and match
    4. At end, stack should be empty

    Time Complexity: O(n)
    Space Complexity: O(n)

    Use Cases:
    - Expression validation
    - Compiler parsing
    - Syntax checking

    ========================================
    */


namespace DsaCode.Stack
{
    public class ValidParentheses : IProblem
    {
        public void Run()
        {
            string s = "{[{}]}";
            Console.WriteLine("Input : "+ s);
            Console.WriteLine("Is Valid: " + IsValid(s));
        }

        public bool IsValid(string s)
        {
            var stack = new Stack<char>();

            foreach(char c in s)
            {
                if(c == '(' || c == '{' || c == '[')
                {
                    stack.Push(c);
                }
                else
                {
                    if(stack.Count == 0 ) return false;

                    char top = stack.Pop();
                    if ((c == ')' && top != '(') ||
                        (c == '}' && top != '{') ||
                        (c == ']' && top != '['))
                    {
                        return false;
                    }

                }
            }
            return stack.Count == 0;
        }

    }
}