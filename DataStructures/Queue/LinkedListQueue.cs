using DataStructures.LinkedList.DoublyLinkedList;

namespace DataStructures.Queue
{
    internal class LinkedListQueue<T> : IQueue<T>
    {
        private readonly DoublyLinkedList<T> linkedlist = new DoublyLinkedList<T>();
        public int Count { get; private set; }
        public T DeQueue()
        {
            if (Count == 0)
            {
                throw new Exception("Queue is empty!");
            }
            var temp = linkedlist.Tail.Value;
            linkedlist.RemoveLast();
            Count--;
            return temp;
        }

        public void EnQueue(T value)
        {
            if (value == null)
            {
                throw new Exception("Value cannot be null!");
            }
            
            linkedlist.AddFirst(value);
            Count++;
        }

        public T Peek() => Count == 0
            ? throw new Exception("Empty queue")
            : linkedlist.Tail.Value;

        
    }
}