using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Versioning;
using System.Text;
using System.Threading.Tasks;

namespace DataStructures.LinkedList.SinglyLinkedList
{
    public class SinglyLinkedList<T> : IEnumerable<T>
    {
        public SinglyLinkedList()
        {
            
        }
        public SinglyLinkedList(IEnumerable<T> collection)
        {
            foreach (var item in collection)
            {
                this.AddLast(item);
            }
        }
        public SinglyLinkedListNode<T> Head { get; set; }
        private bool isHeadNull => Head == null ? true : false;
        public void AddFirst(T value)
        {
            var newNode = new SinglyLinkedListNode<T>(value);
            newNode.Next = Head;
            Head = newNode;
        }
        public void AddLast(T value)
        {
            var newNode = new SinglyLinkedListNode<T>(value);

            if (Head == null)
            {
                Head = newNode;
                return; // Koşul gerçekleştiğinde metottan çıkıyoruz, böylece aşağıdaki kod çalıştırılmaz.
            }
         
            var current = Head;
            while (current.Next != null)
            {
                current = current.Next;
            }
            current.Next = newNode;
        }
        public void AddAfter(SinglyLinkedListNode<T> node , T value)
        {
            var newNode = new SinglyLinkedListNode<T>(value);
            if (node == null)
            {
                throw new ArgumentNullException(nameof(node), "The reference node cannot be null.");
            }

            if (isHeadNull)
            {
                AddFirst(value);
                return;
            }

            
            var current = Head;
            while (current != null)
            {
                if (current.Equals(node))
                {
                    newNode.Next = current.Next;
                    current.Next = newNode;
                    return;
                }
                current = current.Next;
            }
            throw new ArgumentException("The reference node is not found in the list.");
        }
        public void AddAfter(SinglyLinkedListNode<T> refNode, SinglyLinkedListNode<T> newNode)
        {
            if (isHeadNull)
            {
                throw new InvalidOperationException("The list is empty. Cannot add after a reference node.");
            }

            if (refNode == null)
            {
                throw new Exception("Reference node not found in the list");
            }
            
            var current = Head;

            while (current == null)
            {
                if (current.Equals(refNode))
                {
                    newNode.Next = current.Next;
                    current.Next = newNode;
                    return;
                }
                current = current.Next;
            }
        }
        public void AddBefore(SinglyLinkedListNode<T> refNode, T value)
        {
            var newNode = new SinglyLinkedListNode<T>(value);

            if (isHeadNull)
            {
                throw new InvalidOperationException("The list is empty. Cannot add before a reference node.");
            }

            if (refNode == null)
            {
                throw new Exception("Reference node not found in the list");
            }            

            if (refNode == Head)
            {
                newNode.Next = Head;
                Head = newNode;
                return;
            }
            
            var current = Head;
            
            while (current != null)
            {
                if (current.Next.Equals(refNode))
                {
                    current.Next = newNode;
                    newNode.Next = refNode;
                    return;
                }
                current = current.Next;
            }

        }
        public void AddBefore(SinglyLinkedListNode<T> refNode, SinglyLinkedListNode<T> newNode)
        {
            if (isHeadNull)
            {
                throw new InvalidOperationException("The list is empty. Cannot add before a reference node.");
            }

            if (refNode == null)
            {
                throw new Exception("Reference node not found in the list");
            }

            if (refNode == Head)
            {
                newNode.Next = Head;
                Head = newNode;
                return;
            }

            var current = Head;

            while (current != null)
            {
                if (current.Next.Equals(refNode))
                {
                    newNode.Next = refNode;
                    current.Next = newNode;
                    return;
                }
                current = current.Next;
            }



        }
        public IEnumerator<T> GetEnumerator()
        {
            return new SinglyLinkedListEnumerator<T>(Head);
        }
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
        public T RemoveFirst()
        {
            if (isHeadNull)
            {
                throw new InvalidOperationException("The list is empty. Cannot remove the first element.");
            }
            
            var FirstValue = Head.Value;
            Head = Head.Next;
            return FirstValue;
        }
        public T RemoveLast()
        {
            var current = Head;
            SinglyLinkedListNode<T> prev = null;
            while (current.Next != null)
            {
                prev = current;
                current = current.Next;
            }
            prev.Next = null;
            return current.Value;
        }
        public void Remove(T value)
        {


            if (isHeadNull)
            {
                throw new Exception("List empty");
            }

            if (value == null)
            {
                throw new ArgumentNullException();
            } 

            var current = Head;
            SinglyLinkedListNode<T> prev = null;

            do
            {
                if (current.Value.Equals(value))
                {
                    //Son eleman mı ?
                    if (current.Next == null)
                    {
                        //Head
                        if (prev == null)
                        {
                            Head = null;
                            return;
                        }
                        //Son eleman
                        else
                        {
                            prev.Next = null;
                            return;
                        }
                    }
                    else
                    {
                        //Head 
                        if (prev == null)
                        {
                            Head = Head.Next;
                            return;
                        }
                        //Ara düğüm
                        else
                        {
                            prev.Next = current.Next;
                            return;
                        }
                    }
                }
                prev = current;
                current = current.Next;
            }
            while (current !=null);

            throw new ArgumentException("The value could not be found in the list!");

        }
        
    }
}
