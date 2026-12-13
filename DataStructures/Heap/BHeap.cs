using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace DataStructures.Heap
{
    public abstract class BHeap<T> : IEnumerable<T> 
        where T : IComparable<T>
    {
        public T[] Array { get; private set; }
        protected int position;
        public int Count { get; private set; }
        public BHeap()
        {
            Count = 0;
            Array = new T[128];
            position = 0;
        }
        public BHeap(int size)
        {
            Count = 0;
            Array = new T[size];
            position = 0;
        }
        public BHeap(IEnumerable<T> collections)
        {
            Count = 0;
            Array = new T[collections.ToArray().Length];
            position = 0;
            foreach (var item in collections)
            {
                Add(item);
            }
        }
        protected int GetLeftChildIndex(int index) => 2 * index + 1;
        protected int GetRightChildIndex(int index) => 2 * index + 2;
        protected int GetParentIndex(int index) => (index - 1) / 2;
        protected bool HasLeftChild(int index) => GetLeftChildIndex(index) < position;
        protected bool HasRightChild(int index) => GetRightChildIndex(index) < position;
        protected bool IsRoot(int index) => index == 0;
        protected T GetLeftChild(int index) => Array[GetLeftChildIndex(index)];
        protected T GetRightChild(int index) => Array[GetRightChildIndex(index)];
        protected T GetParent(int index) => Array[GetParentIndex(index)];
        public bool IsEmpty() => position == 0;
        public T Peek()
        {
            if (IsEmpty())
                throw new Exception("Empty heap!");
            return Array[0];
        }
        public void Swap(int first, int second)
        {
            var temp = Array[first];
            Array[first] = Array[second];
            Array[second] = temp;

        }
        public void Add(T value)
        {
            if (position==Array.Length)
                throw new IndexOutOfRangeException();
            Array[position] = value;
            position++;
            Count++;
            HeapifyUp();
        }
        public T DeleteMinMax()
        { 
            if (position == 0)
                throw new IndexOutOfRangeException();
            var temp = Array[0];
            Array[0] = Array[position - 1];
            position--;
            Count--;
            HeapifyDown();
            return temp;
        }
        protected abstract void HeapifyUp();
        protected abstract void HeapifyDown();

        public IEnumerator<T> GetEnumerator()
        {
            return Array.Take(Count).GetEnumerator();
        }
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
