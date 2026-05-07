using System;
using DsaCode.Interfaces;

/*
========================================
Problem: Binary Tree Traversal

Concept:
- DFS traversal of binary tree

Types:
- Preorder: Root → Left → Right
- Inorder: Left → Root → Right
- Postorder: Left → Right → Root

Approach:
- Use recursion with base condition (root == null)

Time Complexity: O(n)
Space Complexity: O(h)

========================================
*/

namespace DsaCode.Trees
{
    // If Interviewer ask, about trees, tell
    // Yes I have implemented DFS traversals(pre, in , post), BFS level order and problems like height and LCA using
    // recursion and queues.
    public class BinaryTreeTraversal : IProblem
    {
        public class TreeNode
        {
            public int val;
            public TreeNode? left, right;

            public TreeNode(int val)
            {
                this.val = val;
                left = null;
                right = null;
            }
        }

        public void Run()
        {
            // Console.WriteLine("Running Binary Tree Traversal");
            /*
                   1
                  / \
                 2   3
                / \
               4   5
            */
            TreeNode root = new TreeNode(1);
            root.left = new TreeNode(2);
            root.right = new TreeNode(3);
            root.left.left = new TreeNode(4);
            root.left.right = new TreeNode(5);

            Console.WriteLine("PreOrder Traversal : ");
            PreOrder(root);

            Console.WriteLine("\nInOrder Traversal: ");
            InOrder(root);

            Console.WriteLine("\nPostOrder Traversal: ");
            PostOrder(root);

        }

        private void PreOrder(TreeNode root)
        {
            if(root == null)   return;
            Console.Write(root.val + " ");
            PreOrder(root.left);
            PreOrder(root.right);
        }

        private void InOrder(TreeNode root)
        {
            if(root == null)    return;
            InOrder(root.left);
            Console.Write(root.val + " ");
            InOrder(root.right);
        }


        private void PostOrder(TreeNode root)
        {
            if(root == null)
                return;

            PostOrder(root.left);
            PostOrder(root.right);
            Console.Write(root.val + " ");
        }

    }
}