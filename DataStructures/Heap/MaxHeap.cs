namespace DataStructures.Heap
{
    public class MaxHeap<T> : BHeap<T>, IEnumerable<T>
        where T : IComparable<T>
    {
        public MaxHeap() : base()
        {
        }
        public MaxHeap(int _size) : base(_size)
        {
        }
        public MaxHeap(IEnumerable<T> collection) : base(collection)
        {
        }
        protected override void HeapifyDown()
        {
            int index = 0;
            while (HasLeftChild(index))
            {
                var largerIndex = GetLeftChildIndex(index);
                if (HasRightChild(index) &&
                    GetRightChild(index).CompareTo(GetLeftChild(index)) > 0)
                {
                    largerIndex = GetRightChildIndex(index);
                }

                if (Array[largerIndex].CompareTo(Array[index]) <= 0)
                {
                    break;
                }
                Swap(largerIndex, index);
                index = largerIndex;
            }
        }

        protected override void HeapifyUp()
        {
            var index = position - 1;
            while (!IsRoot(index) &&
                Array[index].CompareTo(GetParent(index)) > 0)
            {
                var parentIndex = GetParentIndex(index);
                Swap(parentIndex, index);
                index = parentIndex;
            }
        }
    }
}
