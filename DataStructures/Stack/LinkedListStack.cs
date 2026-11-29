using DataStructures.LinkedList.SinglyLinkedList;

namespace DataStructures.Stack
{
    internal class LinkedListStack<T> : IStack<T>
    {
        private readonly SinglyLinkedList<T> linkedlist = new SinglyLinkedList<T>();
        public int Count  { get; private set; }
        public T Peek()
        {
            if (Count == 0)
            {
                throw new Exception("Stack is empty!");
            }

            var temp = linkedlist.Head.Value;
            return temp;
        }

        public T Pop()
        {
            if (Count ==0)
            {
                throw new Exception("Stack is empty!");
            }

            var temp = linkedlist.RemoveFirst();
            Count--;
            return temp;
        }

        public void Push(T value)
        {
            if (value == null)
            {
                throw new ArgumentNullException();
            }

            linkedlist.AddFirst(value);
            Count++;
        }
    }
}