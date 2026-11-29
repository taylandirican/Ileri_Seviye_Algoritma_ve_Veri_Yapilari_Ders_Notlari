using DataStructures.Tree.Binary_Tree;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataStructures.Tree.Binary_Search_Tree
{
    public class Binary_Search_Tree<T> : IEnumerable<T>
        where T: IComparable
    {
        public Node<T> Root { get; set; }
        public Binary_Search_Tree()
        {
            
        }
        public Binary_Search_Tree(IEnumerable<T> collection)
        {
            foreach (var item in collection)
            {
                Add(item);
            }
            
        }
        public IEnumerator<T> GetEnumerator()
        {
            return new Binary_Search_TreeEnumerator<T>(Root);
        }
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
        public void Add(T value)
        {
            if (value == null)
                throw new ArgumentNullException();
            var newNode = new Node<T>(value);
            if (Root==null)
            {
                Root = newNode;
                return;
            }
            var current = Root;
            Node<T> parent;
            while (true)
            {
                //Sol
                parent = current;
                if (value.CompareTo(current.Value)<0)
                {
                    current = current.Left;
                    if (current==null)
                    {
                        parent.Left = newNode;
                        break;
                    }
                }
                //Sağ
                else
                {
                    current = current.Right;
                    if (current==null)
                    {
                        parent.Right = newNode;
                        break;
                    }



                }
            }

        }
        public Node<T> FindMin(Node<T> root)
        {
            Node<T> node = root;
            while (node.Left!=null)
                node = node.Left;
            return node;
        }
        public Node<T> FindMax(Node<T> root)
        {
            Node<T> node = root;
            while (node.Right != null)
                node = node.Right;
            return node;
        }
        public Node<T> Find(Node<T> root, T key)
        {
            var current = root;
            while (key.CompareTo(current.Value)!=0)
            {
                if (key.CompareTo(current.Value) < 0)
                    current = current.Left;
                else
                    current = current.Right;
                if (current == null)
                    return default(Node<T>);
            }
            return current;
        }
        public Node<T> Remove(Node<T> root, T key)
        {
            if (root == null)
                return root;

            // recursive move on
            if (key.CompareTo(root.Value)<0)
            {
                root.Left = Remove(root.Left, key);
            }
            else if (key.CompareTo(root.Value)>0)
            {
                root.Right = Remove(root.Right, key);
            }
            else
            {
                //remove func
                // tek cocuk veya cocuksuz
                if (root.Left == null)
                {
                    return root.Right;
                }
                else if(root.Right == null)
                {
                    return root.Left;
                }
                
                // iki cocuk
                root.Value = FindMin(root.Right).Value;
                root.Right = Remove(root.Right, root.Value);

                

            }
            return root;
        }
    }
}
