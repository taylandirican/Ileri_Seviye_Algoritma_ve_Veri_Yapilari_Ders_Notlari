
using DataStructures.Tree.Binary_Tree;
using System.Collections;

namespace DataStructures.Tree.Binary_Search_Tree
{
    internal class Binary_Search_TreeEnumerator<T> : IEnumerator<T> where T : IComparable
    {
        private List<Node<T>> list;
        private int indexer = -1;

        public Binary_Search_TreeEnumerator(Node<T> root)
        {
            list = new Binary_Tree<T>().LevelOrderNonRecursive(root);
        }
        public T Current => list[indexer].Value;

        object IEnumerator.Current => Current;

        public void Dispose()
        {
            list = null;
        }

        public bool MoveNext()
        {
            indexer++;
            return indexer < list.Count ? true : false;
        }

        public void Reset()
        {
            indexer = -1;
        }
    }
}