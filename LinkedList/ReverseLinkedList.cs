using DsaCode.Interfaces;

namespace DsaCode.LinkedList
{

    // How does Reversal Work in Linked List.
    // 1. We iterate through the list once.
    // 2. Reverse the pointer direction using three pointers.
    // 3. Maintain previous node to reconnect links.
    // 4. Time Complexity: O(n), space: O(1)
    public class ReverseLinkedList : IProblem
    {
        public class ListNode
        {
            public int val;
            public ListNode? next;

            public ListNode(int val)
            {
                this.val = val;
                this.next = null;
            }

        }


        public void Run()
        {
            // Console.WriteLine("Running Reverse Linked List");
            ListNode head = new ListNode(1);
            head.next = new ListNode(2);
            head.next.next = new ListNode(3);
            head.next.next.next = new ListNode(4);
            head.next.next.next.next = new ListNode(5);

            Console.WriteLine("Original List");
            PrintList(head);
            
            head = Reverse(head);

            Console.WriteLine("Reversed List");
            PrintList(head);

        }

        //Time Complexity: O(n)
        //Space Complexity: O(1)
        public ListNode Reverse(ListNode head)
        {
            ListNode prev = null;
            ListNode curr = head;

            while(curr != null)
            {
                ListNode next = curr.next; // store next
                curr.next = prev;   //reverse link, next node pointing to previous node
                prev = curr;    // move the provious node to the current node
                curr = next;    //now move the current node to next node, and repeat the process until last null node is reached
            }

            return prev;
        }

        private void PrintList(ListNode head)
        {
            ListNode curr = head;
            while(curr != null)
            {
                Console.Write(curr.val + " -> ");
                curr = curr.next;
            }
            Console.WriteLine("null");
        }
    }
}