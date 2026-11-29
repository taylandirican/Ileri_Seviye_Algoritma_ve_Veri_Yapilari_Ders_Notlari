using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataStructures.Tree.Binary_Tree
{
    public class Binary_Tree<T> where T: IComparable
    {
        public Node<T> Root { get; set; }
        public List<Node<T>> list { get; private set; }
        public Binary_Tree()
        {
            list = new List<Node<T>>();
        }
        public void ClearList()
        {
            list.Clear();
        }
        public List<Node<T>> InOrderRecursive(Node<T> root)
        {
            if (root!=null)
            {
                InOrderRecursive(root.Left);
                list.Add(root);
                InOrderRecursive(root.Right);
            }
            return list;
        }
        public List<Node<T>> InOrderNonRecursive(Node<T> root)
        {
            var list = new List<Node<T>>();
            var stack = new DataStructures.Stack.Stack<Node<T>>();
            Node<T> currentNode = root;
            bool done = false;
            while (!done)
            {
                if (currentNode != null)
                {
                    stack.Push(currentNode);
                    currentNode = currentNode.Left;
                }
                else
                {
                    if (stack.Count ==0)
                    {
                        done = true;
                    }
                    else
                    {
                        currentNode = stack.Pop();
                        list.Add(currentNode);
                        currentNode = currentNode.Right;
                    }
                }
            }
            return list;
        }
        public List<Node<T>> PreOrderRecursive(Node<T> root)
        {
            if (root != null) 
            {
                list.Add(root);
                PreOrderRecursive(root.Left);
                PreOrderRecursive(root.Right);
            }
            return list;
        }
        public List<Node<T>> PreOrderNonRecursive(Node<T> root)
        {
            var list = new List<Node<T>>();
            var stack = new DataStructures.Stack.Stack<Node<T>>();
            
            if (root == null)
                throw new Exception("This tree is empty");

            stack.Push(root);
            while (stack.Count != 0)
            {
                var temp = stack.Pop();
                list.Add(temp);
                if (temp.Right != null)
                    stack.Push(temp.Right);
                if (temp.Left != null)
                    stack.Push(temp.Left);
            }
            return list;
        }
        public List<Node<T>> PostOrderRecursive(Node<T> root)
        {
            if (root!=null)
            {
                PostOrderRecursive(root.Left);
                PostOrderRecursive(root.Right);
                list.Add(root);
            }
            return list;
        }
        public List<Node<T>> PostOrderNonRecursive(Node<T> root)
        {
            var list = new List<Node<T>>();
            if (root == null)
                throw new Exception("Empty");

            var stack = new DataStructures.Stack.Stack<Node<T>>();
            Node<T> temp = root;
            Node<T> lastVisited = null;
            while (temp != null || stack.Count != 0)
            {
                while (temp != null)
                {
                    stack.Push(temp);
                    temp = temp.Left;
                }
                var topNode = stack.Peek();

                if (topNode.Right != null && lastVisited != topNode.Right)
                {
                    temp = topNode.Right;
                }
                else
                {
                    var node = stack.Pop();
                    list.Add(node);
                    lastVisited = node;
                }
            }
            return list;


        }
        public List<Node<T>> LevelOrderNonRecursive(Node<T> root)
        {
            List<Node<T>> list = new List<Node<T>>();
            var queue = new DataStructures.Queue.Queue<Node<T>>();
            var temp = root;
            queue.EnQueue(temp);
            while (queue.Count!=0)
            {
                temp = queue.DeQueue();
                list.Add(temp);
                if (temp.Left != null )
                    queue.EnQueue(temp.Left);
                if (temp.Right != null )
                    queue.EnQueue(temp.Right);
            }
            return list;
        }
        public static int MaxDepth(Node<T> root)
        {
            if (root == null)
                return 0;

            int leftDepth = MaxDepth(root.Left);
            int rightDepth = MaxDepth(root.Right);

            return (leftDepth>rightDepth) ? leftDepth+1 : rightDepth+1;

        }
        public Node<T> DeepestNode(Node<T> root)
        {
            Node<T> temp = null;
            if (root == null) throw new Exception("Empty tree!");

            var q = new DataStructures
                .Queue
                .Queue<Node<T>>();

            q.EnQueue(root);
            while (q.Count>0)
            {
                temp = q.DeQueue();
                if (temp.Left != null) q.EnQueue(temp.Left);
                if (temp.Right != null) q.EnQueue(temp.Right);
            }
            return temp;

        }
        public Node<T> DeepestNode()
        {
            var list = LevelOrderNonRecursive(Root);
            return list[list.Count - 1];
        }
        public static int NumberOfLeafs(Node<T> root)
        {
            int count = 0;
            if (root == null) return count;

            var q = new Queue.Queue<Node<T>>();
            q.EnQueue(root);
            while (q.Count>0)
            {
                var temp = q.DeQueue();
                if (temp.Left == null && temp.Right == null)
                    count++;
                if (temp.Left != null)
                    q.EnQueue(temp.Left);
                if (temp.Right != null)
                    q.EnQueue(temp.Right);
            }
            return count;


        }
        public static int NumberOfLeafsWithFunc(Node<T> root)
        {
            return new Binary_Tree<T>()
                .LevelOrderNonRecursive(root)
                .Where(x => x.Left == null && x.Right == null)
                .ToList()
                .Count;
        }
        public static int NumberOfFullNodes(Node<T> root) =>
            new Binary_Tree<T>().LevelOrderNonRecursive(root)
            .Where(node => node.Left != null && node.Right != null)
            .ToList()
            .Count;
        public static int NumberOfHalfNodes(Node<T> root) =>
            new Binary_Tree<T>().LevelOrderNonRecursive(root)
            .Where(node => (node.Left != null && node.Right == null) || (node.Left == null && node.Right != null))
            .ToList()
            .Count;
        public void PrintPaths(Node<T> root)
        {
            var path = new T[256];
            PrintPaths(root, path, 0);
        }
        private void PrintPaths(Node<T> root, T[] path, int pathLen)
        {
            if (root == null)
                return;
            path[pathLen] = root.Value;
            pathLen++;

            if (root.Left == null && root.Right==null)
            {
                PrintArray(path, pathLen);
            }
            else
            {
                PrintPaths(root.Left, path, pathLen);
                PrintPaths(root.Right, path, pathLen);

            }
        }
        private void PrintArray(T[] path, int len)
        {
            for (int i = 0; i < len; i++)
                Console.Write($"{path[i]} ");
            Console.WriteLine();
        }
    }
}
