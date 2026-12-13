using DataStructures.Shared;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataStructures.Heap
{
    public class BinaryHeap<T> : IEnumerable<T>
        where T : IComparable<T>
    {
        public T[] Array { get; private set; }
        private int position;
        public int Count { get; private set; }
        private readonly IComparer<T> comparer;
        private readonly bool isMax;
        public BinaryHeap()
        {
            Count = 0;
            Array = new T[128];
            position = 0;
        }
        public BinaryHeap(int size)
        {
            Count = 0;
            Array = new T[size];
            position = 0;
        }
        public BinaryHeap(IEnumerable<T> collections)
        {
            Count = 0;
            Array = new T[collections.ToArray().Length];
            position = 0;
            foreach (var item in collections)
            {
                Add(item);
            }
        }
        public BinaryHeap(SortDirection sortDirection = SortDirection.Ascending)
            : this(sortDirection, null, null)
        {
            
        }
        public BinaryHeap(SortDirection sortDirection, IEnumerable<T> initial)
    : this(sortDirection, initial, null)
        {

        }
        public BinaryHeap(SortDirection sortDirection, IComparer<T> comparer)
    : this(sortDirection, null, comparer)
        {

        }
        public BinaryHeap(SortDirection sortDirection,
            IEnumerable<T> initial,
            IComparer<T> comparer)
        {
            position = 0;
            Count = 0;
            this.isMax = sortDirection == SortDirection.Descending;
            if (comparer != null)
            {
                this.comparer = new CustomComparer<T>(sortDirection, comparer);
            }
            else
            {
                this.comparer = new CustomComparer<T>(sortDirection, Comparer<T>.Default);
            }

            if (initial != null)
            {
                var items = initial as T[] ?? initial.ToArray();
                Array = new T[items.Count()];
                foreach (var item in items)
                    Add(item);
                
            }
            else
            {
                Array = new T[128];
            }
        }
        private int GetLeftChildIndex(int index) => 2 * index + 1;
        private int GetRightChildIndex(int index) => 2 * index + 2;
        private int GetParentIndex(int index) => (index - 1) / 2;
        private bool HasLeftChild(int index) => GetLeftChildIndex(index) < position;
        private bool HasRightChild(int index) => GetRightChildIndex(index) < position;
        private bool IsRoot(int index) => index == 0;
        private T GetLeftChild(int index) => Array[GetLeftChildIndex(index)];
        private T GetRightChild(int index) => Array[GetRightChildIndex(index)];
        private T GetParent(int index) => Array[GetParentIndex(index)];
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
            if (position == Array.Length)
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
        protected void HeapifyUp() 
        {
            var index = position - 1;
            while (!IsRoot(index) &&
                comparer.Compare(Array[index], GetParent(index)) < 0)
            //Array[index].CompareTo(GetParent(index)) < 0)
            {
                var parentIndex = GetParentIndex(index);
                Swap(parentIndex, index);
                index = parentIndex;
            }
        }
        protected void HeapifyDown()
        {
            int index = 0;
            while (HasLeftChild(index))
            {
                var smallerIndex = GetLeftChildIndex(index);
                if (HasRightChild(index) &&
                    comparer.Compare(GetRightChild(index), GetLeftChild(index)) < 0)
                    //GetRightChild(index).CompareTo(GetLeftChild(index)) < 0)
                {
                    smallerIndex = GetRightChildIndex(index);
                }

                if (comparer.Compare(Array[smallerIndex], Array[index]) >= 0)
                //Array[smallerIndex].CompareTo(Array[index]) >= 0)
                {
                    break;
                }
                Swap(smallerIndex, index);
                index = smallerIndex;
            }
        }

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
