using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataStructures.LinkedList.DoublyLinkedList
{
    public class DoublyLinkedList<T> : IEnumerable
    {
        public DoublyLinkedListNode<T> Head { get; set; }
        public DoublyLinkedListNode<T> Tail { get; set; }
        private bool isHeadNull => Head == null ? true : false;
        private bool isTailNull => Tail == null ? true : false;

        public DoublyLinkedList()
        {
            
        }
        public DoublyLinkedList(IEnumerable<T> collection)
        {
            foreach (var item in collection)
            {
                AddLast(item);
            }
        }
        public void AddFirst(T value)
        {
            var newNode = new DoublyLinkedListNode<T>(value);
            if (Head!=null)
            {
                Head.Prev = newNode;
            }

            newNode.Next = Head;
            newNode.Prev = null;
            Head = newNode;

            if (Tail == null)
            {
                Tail = Head;
            }
            
        }
        public void AddLast(T value)
        {
            if (Tail == null)
            {
                AddFirst(value);
                return;
            }

            var newNode = new DoublyLinkedListNode<T>(value);
            Tail.Next = newNode;
            newNode.Next = null;
            newNode.Prev = Tail;
            Tail = newNode;
            return;
        }
        public void AddAfter(T value, DoublyLinkedListNode<T> refNode)
        {
            var newNode = new DoublyLinkedListNode<T>(value);
            if (refNode == null)
            {
                throw new ArgumentNullException();
            }

            if (refNode==Head && refNode==Tail)
            {
                refNode.Next = newNode;
                refNode.Prev = null;

                newNode.Prev = refNode;
                newNode.Next = null;

                Head = refNode;
                Tail = newNode;
                return;

            }

            if (refNode != Tail)
            {
                newNode.Prev = refNode;
                newNode.Next = refNode.Next;

                refNode.Next.Prev = newNode;
                refNode.Next = newNode;

            }
            else
            {
                newNode.Prev = refNode;
                newNode.Next = null;

                refNode.Next = newNode;
                Tail = newNode;
            }

            if (Head == null)
            {
                AddFirst(value);
            }

            
        }
        public void AddBefore(T value, DoublyLinkedListNode<T> refNode)
        {
            throw new NotImplementedException();
        }
        private List<DoublyLinkedListNode<T>> GetAllNodes()
        {
            var list = new List<DoublyLinkedListNode<T>>();
            var current = Head;
            while (current!=null)
            {
                list.Add(current);
                current = current.Next;
            }
            return list;
        }
        public T RemoveFirst()
        {
            if (isHeadNull)
                throw new Exception("");

            var temp = Head.Value;
            if (Head == Tail)
            {
                Head = null;
                Tail = null;
            }
            else
            {
                Head = Head.Next;
                Head.Prev = null;
            }

                return temp;
        }
        public T RemoveLast()
        {
            if (isTailNull)
            {
                throw new ArgumentNullException();
            }

            if (Head == Tail)
            {
                var temp = Head.Value;
                Head = null;
                Tail = null;
                return temp;
            }
            else
            {
                var temp = Tail.Value;
                Tail.Prev.Next = null;
                Tail = Tail.Prev;
                return temp;
            }
        }
        //public void RemoveAfter(DoublyLinkedListNode<T> refNode)
        //{
        //    if (refNode == null)
        //    {
        //        throw new ArgumentNullException();
        //    }

        //    if (isHeadNull && isTailNull)
        //    {
        //        throw new ArgumentNullException();
        //    }

        //    if (Head == Tail)
        //    {

        //    }

        //    var current = Head;
        //    while (current.Next == null)
        //    {
        //        if (current.Equals(refNode.Next))
        //        {
        //            refNode.Next = current.Next;
        //            current.Next.Prev = current.Prev;
        //            current = null;
        //        }
        //        current = current.Next;
        //    }
        //}
        public void Remove(T value)
        {
            if (isHeadNull && isTailNull)
            {
                throw new ArgumentNullException();
            }

            if (Head == Tail)
            {
                if (Head.Value.Equals(value))
                {
                    RemoveFirst();
                }
                return;
            }

            var current = Head;

            while (current!=null)
            {
                if (current.Value.Equals(value))
                {
                    //current -> ilk eleman
                    if (current.Prev == null)
                    {
                        current.Next.Prev = null;
                        Head = current.Next;
                    }

                    //current -> son eleman
                    else if (current.Next == null)
                    {
                        current.Prev.Next = null;
                        Tail = current.Prev;
                    }

                    //current -> arada bir pozisyon
                    else
                    {
                        current.Prev.Next = current.Next;
                        current.Next.Prev = current.Prev;
                    }
                    break;
                    current = current.Next;
                }
            }

        }




        public IEnumerator GetEnumerator()
        {
            return GetAllNodes().GetEnumerator();
        }
    }
}
