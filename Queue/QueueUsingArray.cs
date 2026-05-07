using System;
using DsaCode.Interfaces;

 /*
    ========================================
    Problem: Implement Queue using Array

    Concept:
    - Queue follows FIFO (First In First Out)

    Operations:
    - Enqueue → add element at rear
    - Dequeue → remove element from front
    - Peek → view front element

    Approach:
    - Use array with front and rear pointers
    - Increment rear for enqueue
    - Increment front for dequeue

    Time Complexity:
    - Enqueue: O(1)
    - Dequeue: O(1)

    Space Complexity: O(n)

    Use Cases:
    - BFS (Graphs, Trees)
    - Task scheduling
    - Sliding window problems

    ========================================
    */

namespace DsaCode.Queue
{
    public class QueueUsingArray : IProblem
    {
        private int[] arr;
        private int front, rear, size, capacity;

        public QueueUsingArray(int capacity = 5)
        {
            this.capacity = capacity;
            arr = new int[capacity];
            front = 0;
            rear = -1;
            size = 0;
        }

        public void Run()
        {
            Enqueue(10);
            Enqueue(20);
            Enqueue(30);

            Console.WriteLine("Front Element: " + Peek());

            Console.WriteLine("Dequeued: " + Dequeue());
            Console.WriteLine("Dequeued: " + Dequeue());
            Console.WriteLine("Front Element: "+ Peek());
        }

        public void Enqueue(int x)
        {
            if(size == capacity)
            {
                Console.WriteLine("Queue Overflow");
                return;
            }

            rear++;
            arr[rear] = x;
            size++;
        }

        public int Dequeue()
        {
            if(size == 0)
            {
                Console.WriteLine("Oueue underflow");
                return -1;
            }

            int val = arr[front];
            front++;
            size--;
            return val;
        }

        public int Peek()
        {
            if(size == 0)
            {
                Console.WriteLine("Queue is empty");
                return -1;
            }

            return arr[front];
        }
    }
}