using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace DataStructures.Array
{
    public class Array<T> : IEnumerable<T>, ICloneable
    {
        private T[] InnerList;
        public int Count { get; private set; }
        public int Capacity => InnerList.Length;

        public Array()
        {
            InnerList = new T[2];
            Count = 0;
        }

        public Array(params T[] initial)
        {
            InnerList = new T[initial.Length];
            Count = 0;
            foreach (var item in initial)
            {
                Add(item);
            }
            if (InnerList.Length == Count)
                DoubleArray();
        }


        public Array(IEnumerable<T> collection)
        {
            InnerList = new T[collection.ToArray().Length];
            Count = 0;
            foreach (var item in collection)
            {
                Add(item);
            }
        }

        public void Add(T item)
        {
            if (InnerList.Length == Count)
                DoubleArray();
            InnerList[Count] = item;
            Count++;
        }

        public void AddRange(IEnumerable<T> collection)
        {
            foreach (var item in collection)
            {
                if (InnerList.Length == Count)
                    DoubleArray();
                Add(item);
            }
        }

        public void DoubleArray()
        {
            var temp = new T[InnerList.Length * 2];
            /*
            for (int i = 0; i < InnerList.Length; i++)
            {
                temp[i] = InnerList[i];
            }
            */
            System.Array.Copy(InnerList, temp, InnerList.Length);
            InnerList = temp;
        }

        public T Remove()
        {
            if (Count == 0)
                throw new Exception("There is no more item to be removed from the array.");

            if (InnerList.Length / 4 == Count)
            {
                HalfArray();
            }

            var temp = InnerList[Count-1];
            Count--;
            return temp;
        }

        public bool Remove(T item)
        {
            if (Count == 0)
                throw new Exception("There is no more item to be removed from the array.");

            var index = -1;
            for (int i = 0; i < Count; i++)
            {
                if (InnerList[i].Equals(item))
                {
                    index = i;
                    break;
                }
            }
            if (index == -1)
            {
                Console.WriteLine("Item bulunamadı");
                return false;
            }
            for (int i = index; i < Count-1; i++)
            {
                InnerList[i] = InnerList[i + 1];
            }
            InnerList[Count - 1] = default(T);
            Count--;

            if (InnerList.Length / 4 == Count)
            {
                HalfArray();
            }
            return true;
        }

        private void HalfArray()
        {
            if (InnerList.Length > 2)
            {
                var temp = new T[InnerList.Length / 2];
                System.Array.Copy(InnerList, temp, InnerList.Length/4);
                InnerList = temp;
            }
        }

        public object Clone()
        {
            //return this.MemberwiseClone();    //Sığ kopyalama -> İlgili nesnenin tüm özellikleri klonlanan nesneye geçer 
            var arr = new Array<T>();     //Derin kopyalama -> sıfırdan yapılır
            foreach (var item in this)
            {
                arr.Add(item);
            }
            return arr;
        }

        public void Insert(T item, int index)
        {
            if (InnerList.Length == Count)
            {
                DoubleArray();
            }
            Add(item);
            for (int i = Count-1; i >index; i--)
            {
                InnerList[i] = InnerList[i-1];
            }

            InnerList[index] = item; 
            
        }

        public void IndexOf(T item)
        {
            var index = -1;
            for (int i = 0; i < Count; i++)
            {
                if (InnerList[i].Equals(item))
                {
                    index = i;
                    Console.WriteLine(index);
                    break;
                }
            }
            if (index == -1)
            {
                Console.WriteLine("Item bulunamadı.");
            }
        }

        public void Clear()
        {
            InnerList = new T[2];
            Count = 0;
        }

        public void BubbleSort()
        {
            // Dış döngü: Her turda bir eleman en sağa oturur
            for (int i = 0; i < Count - 1; i++)
            {
                // İç döngü: Yan yana olan elemanları karşılaştırır
                for (int j = 0; j < Count - 1 - i; j++)
                {
                    // Eğer soldaki eleman sağdakinden büyükse yer değiştir (Swap)
                    // Note: Generic tiplerde büyüktür (>) operatörü doğrudan çalışmaz,
                    // bu yüzden IComparable veya Comparer kullanılır ama mantık tamamen budur.
                    if (Comparer<T>.Default.Compare(InnerList[j], InnerList[j + 1]) > 0)
                    {
                        // YER DEĞİŞTİRME (SWAP) İŞLEMİ
                        T temp = InnerList[j];
                        InnerList[j] = InnerList[j + 1];
                        InnerList[j + 1] = temp;
                    }
                }
            }
        }
        public IEnumerator<T> GetEnumerator()
        {
            return InnerList.Take(Count).GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
