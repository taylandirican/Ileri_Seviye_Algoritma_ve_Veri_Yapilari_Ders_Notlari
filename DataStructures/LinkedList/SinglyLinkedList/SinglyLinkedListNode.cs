using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataStructures.LinkedList.SinglyLinkedList
{
    public class  SinglyLinkedListNode<T>
    {
        public SinglyLinkedListNode<T> Next { get; set; }
        public T Value { get; set; }

        public SinglyLinkedListNode(T value)    //ctor -> yapılandırıcı metot
        {
            Value = value;
        }
        override public string ToString()
        {
            return $"{Value}";
        }
    }
}
