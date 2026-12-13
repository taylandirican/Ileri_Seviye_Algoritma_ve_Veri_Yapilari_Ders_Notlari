using DataStructures.Heap;
using DataStructures.LinkedList.DoublyLinkedList;
using DataStructures.LinkedList.SinglyLinkedList;
using DataStructures.Queue;
using DataStructures.Stack;
using DataStructures.Tree.Binary_Search_Tree;
using DataStructures.Tree.Binary_Tree;
using System;
using System.Collections;
using System.Runtime.CompilerServices;

namespace Apps
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //ArrayApp();
            //SinglyLinkedListApp1();
            //SinglyLinkedListApp2();
            //SinglyLinkedLİstApp3();
            //SinglyLinkedListApp4();
            //DoublyLinkedListApp1();
            //DoublyLinkedListApp2(); 
            //DoublyLinkedListApp3();
            //StackApp1();
            //QueueApp1();
            //BinaryTreeApp1();
            //BinaryTreeApp2();
            //BinaryTreeApp3();
            //BinaryTreeApp4();
            //BinaryTreeApp5();
            //BinaryTreeApp6();
            //BinaryTreeApp7();
            //BinaryHeapApp1();



            //Stack uygulaması ile in-fix ve post-fix ifadeleri hesaplayabiliriz
            // in-fix -> 3+5=8
            // post-fix -> 3 5 + = 8

            var binaryheap1 = new DataStructures
            .Heap
            .BinaryHeap<int>(DataStructures.Shared.SortDirection.Descending,
            new int[] { 54, 45, 36, 27, 29, 18, 21, 11 });
            foreach (var item in binaryheap1)
            {
                Console.Write(item+" ");
            }
            Console.WriteLine();
            var binaryheap2 = new DataStructures
            .Heap
            .BinaryHeap<int>(DataStructures.Shared.SortDirection.Ascending,
            new int[] { 54, 45, 36, 27, 29, 18, 21, 11 });
            foreach (var item in binaryheap2)
            {
                Console.Write(item + " ");
            }
            Console.ReadKey();

        }

        private static void BinaryHeapApp1()
        {
            var minheap = new DataStructures
                .Heap
                .MinHeap<int>(new int[] { 4, 1, 10, 8, 7, 5, 9, 3 });


            foreach (var item in minheap)
            {
                Console.WriteLine(item);
            }



            var maxheap = new DataStructures
                .Heap
                .MaxHeap<int>(new int[] { 54, 45, 36, 27, 29, 18, 21, 11 });

            foreach (var item in maxheap)
            {
                Console.WriteLine(item);
            }

            Console.ReadKey();
        }

        private static void BinaryTreeApp7()
        {
            var bst = new Binary_Search_Tree<int>(new int[] { 23, 16, 45, 3, 22, 37, 99 });

            foreach (var item in bst)
            {
                Console.WriteLine(item);
            }
        }

        private static void BinaryTreeApp6()
        {
            var bst = new Binary_Search_Tree<int>(new int[] { 23, 16, 45, 3, 22, 37, 99 });

            bst.Remove(bst.Root, 3);
            bst.Remove(bst.Root, 99);


            Console.WriteLine($"Number of leafs          : " +
                $"{Binary_Tree<int>.NumberOfLeafs(bst.Root)}");

            Console.WriteLine($"Number of full nodes     : " +
                $"{Binary_Tree<int>.NumberOfFullNodes(bst.Root)}");

            Console.WriteLine($"Number of half nodes     : " +
                $"{Binary_Tree<int>.NumberOfHalfNodes(bst.Root)}");

            new Binary_Tree<int>().PrintPaths(bst.Root);

            Console.ReadKey();
        }

        private static void BinaryTreeApp5()
        {
            var bst = new DataStructures.Tree.Binary_Search_Tree.Binary_Search_Tree<byte>(new byte[] { 60, 40, 70, 30, 45, 60, 80, 90 });

            var list1 = new Binary_Tree<byte>().InOrderRecursive(bst.Root);

            var bt = new Binary_Tree<char>();
            bt.Root = new Node<char>('F');
            bt.Root.Left = new Node<char>('A');
            bt.Root.Right = new Node<char>('T');
            bt.Root.Right.Left = new Node<char>('S');


            var list2 = bt.LevelOrderNonRecursive(bt.Root);


            foreach (var node in list1)
            {
                Console.Write($"{node,-3} ");
            }

            Console.WriteLine();
            Console.WriteLine($"Min     : {bst.FindMin(bst.Root)}");
            Console.WriteLine($"Max     : {bst.FindMax(bst.Root)}");
            Console.WriteLine($"Depth   : {Binary_Tree<byte>.MaxDepth(bst.Root)}");
            Console.WriteLine($"Leafs   : {Binary_Tree<byte>.NumberOfLeafs(bst.Root)}");

            foreach (var node in list2)
            {
                Console.Write($"{node,-3} ");
            }
            Console.WriteLine();
            Console.WriteLine($"Deepest Node: {bt.DeepestNode(bt.Root)}");
        }

        private static void BinaryTreeApp4()
        {
            var BST = new DataStructures.Tree.Binary_Search_Tree.Binary_Search_Tree<int>(new int[] { 60, 40, 70, 20, 45, 65, 85 });

            var bt = new Binary_Tree<int>();

            bt.InOrderRecursive(BST.Root).ForEach(node => Console.Write($"{node,-3} "));

            Console.WriteLine();
            BST.Remove(BST.Root, 20);
            BST.Remove(BST.Root, 40);
            BST.Remove(BST.Root, 60);


            bt.ClearList();
            bt.InOrderRecursive(BST.Root).ForEach(node => Console.Write($"{node,-3} "));


            Console.ReadKey();
        }

        private static void BinaryTreeApp3()
        {
            var BST = new DataStructures.Tree.Binary_Search_Tree.Binary_Search_Tree<int>(new int[] { 23, 16, 45, 3, 22, 37, 99 });

            Console.WriteLine($"Minimum value : {BST.FindMin(BST.Root)}");
            Console.WriteLine($"Maximum value : {BST.FindMax(BST.Root)}");
            Console.WriteLine($"Minimum value : {BST.FindMin(BST.Root.Right)}");
            Console.WriteLine($"Maximum value : {BST.FindMax(BST.Root.Left)}");
            var keyNode = BST.Find(BST.Root, 3);
            if (keyNode != null)
            {
                Console.WriteLine($"{keyNode.Value} - Left: {keyNode.Left} - Right {keyNode.Right}");
            }
        }

        private static void BinaryTreeApp2()
        {
            var bt = new Binary_Tree<int>();
            var BST = new DataStructures.Tree.Binary_Search_Tree.Binary_Search_Tree<int>(new int[] { 23, 16, 45, 3, 22, 37, 99 });

            bt.InOrderNonRecursive(BST.Root).ForEach(node => Console.Write(node + " "));
            Console.WriteLine();
            bt.PreOrderNonRecursive(BST.Root).ForEach(node => Console.Write(node + " "));
            Console.WriteLine();
            bt.PostOrderNonRecursive(BST.Root).ForEach(node => Console.Write(node + " "));
            Console.WriteLine();
            bt.LevelOrderNonRecursive(BST.Root).ForEach(node => Console.Write(node + " "));




            Console.ReadKey();
        }

        private static void BinaryTreeApp1()
        {
            var BST = new DataStructures.Tree.Binary_Search_Tree.Binary_Search_Tree<int>(new int[] { 23, 16, 45, 3, 22, 37, 99 });


            var bt = new Binary_Tree<int>();

            bt.InOrderRecursive(BST.Root)
                .ForEach(node => Console.Write(node + " "));

            bt.ClearList();

            Console.WriteLine();

            bt.PreOrderRecursive(BST.Root)
                .ForEach(node => Console.Write(node + " "));

            bt.ClearList();

            Console.WriteLine();

            bt.PostOrderRecursive(BST.Root).ForEach(node => Console.Write(node + " "));
        }

        private static void QueueApp1()
        {
            var numbers = new int[] { 3, 5, 8, 2, 4, 6, 1, 7 };
            var q1 = new DataStructures.Queue.Queue<int>();
            var q2 = new DataStructures.Queue.Queue<int>(DataStructures.Queue.QueueType.LinkedList);

            foreach (var item in numbers)
            {
                Console.WriteLine(item);
                q1.EnQueue(item);
                q2.EnQueue(item);
            }
            Console.WriteLine($"q1 count : {q1.Count}");
            Console.WriteLine($"q2 count : {q2.Count}");
            Console.WriteLine($"q1 peek : {q1.Peek()}");
            Console.WriteLine($"q2 peek : {q2.Peek()}");
            Console.WriteLine($"q1 {q1.DeQueue()} has been removed");
            Console.WriteLine($"q2 {q2.DeQueue()} has been removed");
            Console.ReadKey();
        }

        private static void StackApp1()
        {
            var charset = new char[] { 'a', 'b', 'c', 'd', 'e' };
            var stack1 = new DataStructures.Stack.Stack<char>();
            var stack2 = new DataStructures.Stack.Stack<char>(StackType.LinkedList);

            foreach (var c in charset)
            {
                Console.WriteLine(c);
                stack1.Push(c);
                stack2.Push(c);
            }
            Console.WriteLine("\nPeek");
            Console.WriteLine($"Stack1: {stack1.Peek()}");
            Console.WriteLine($"Stack2: {stack2.Peek()}");


            Console.WriteLine("\nCount");
            Console.WriteLine($"Stack1: {stack1.Count}");
            Console.WriteLine($"Stack2: {stack2.Count}");

            Console.WriteLine("\nPop");
            Console.WriteLine($"Stack1: {stack1.Pop()}");
            Console.WriteLine($"Stack2: {stack2.Pop()}");

            Console.ReadKey();
        }

        private static void DoublyLinkedListApp3()
        {
            var list = new DoublyLinkedList<int>(new int[] { 23, 44, 55, 62 });
            list.Remove(55);

            foreach (var item in list)
            {
                Console.WriteLine(item);
            }
        }

        private static void DoublyLinkedListApp2()
        {
            var list = new DoublyLinkedList<char>(new List<char>() { 'x', 'b', 't', 'w' });


            Console.WriteLine(list.RemoveFirst() + " kaldırıldı");
            Console.WriteLine(list.RemoveLast() + " kaldırıldı");


            foreach (var item in list)
            {
                Console.WriteLine(item);
            }
        }

        private static void DoublyLinkedListApp1()
        {
            var list = new DoublyLinkedList<int>();
            list.AddFirst(12);
            list.AddFirst(1);
            list.AddFirst(2);
            list.AddLast(23);
            list.AddLast(122);
            list.AddLast(231);
            //2 1 12 23 122 231

            list.AddAfter(0, list.Head.Next);
            //2 1 0 12 23 122 231

            foreach (var item in list)
            {
                Console.WriteLine(item);
            }


            Console.ReadKey();
        }

        private static void ArrayApp()
        {
            //Array
            char[] arrChar = new char[3] { 'b', 't', 'k' };     //sabit boyutlu olduğu için add, delete gibi metotlar kullanılmaz

            //var arrInt = Array.CreateInstance(typeof(int), 5);                                                
            //arrInt.SetValue(10, 0); // arrInt[0] = 10                                               
            //arrInt.GetValue(0); // 10                                                


            //ArrayList
            //var arrObj = new ArrayList();   //Dinamik olduğu için add, delete vs. yapılabilir
            //arrObj.Add(10);
            //arrObj.Add('b');    //tip güvenliği yoktur,'b' -> boxing -> object type, Performans kaybı
            //var c = ((int)arrObj[0] + 20);



            //Array.cs / List<T>
            //var arr = new DataStructures
            //    .Array
            //    .Array<int>();

            //arr.Add(23);
            //arr.Add(10);
            //arr.Add(44);  // Kapasite iki elemanlı olduğu için üçüncü ekleme yapılmaz
            //arr.Add(14);
            //arr.Add(17);


            //foreach (var item in arr)
            //{
            //    Console.WriteLine(item);
            //}

            //Console.WriteLine("-----");

            //arr.Where(x => x % 2 == 0)
            //    .ToList()
            //    .ForEach(x => Console.WriteLine(x));

            //Console.WriteLine($"{arr.Count} / {arr.Capacity}");
            //Console.ReadKey();

            //var ar = new DataStructures.Array.Array<int>(12, 23, 4, 5, 6);

            //foreach (var item in ar)
            //{
            //    Console.WriteLine(item);
            //}


            //var p1 = new DataStructures.Array.Array<int>(1, 2, 3, 4);
            //var p2 = new int[] { 8, 9, 10, 11 };
            //var p3 = new List<int>(){ 5, 10, 15, 20, 25 };
            //var p4 = new ArrayList() { 12, 13, 14};



            //var a = new DataStructures.Array.Array<int>(p4);    //ArrayList verileri object türündedir ama bizim yapımız int türünde eleman alır
            //foreach (var item in a)
            //{
            //    Console.WriteLine(item);

            //var b = new DataStructures.Array.Array<int>();

            //for (int i = 0; i < 8; i++)
            //{
            //    b.Add(i + 1);
            //    Console.WriteLine($"{i+1} has been added to the array.");
            //    Console.WriteLine($"{b.Count}/{b.Capacity}");
            //}

            //Console.WriteLine("-------");

            //for (int i = 8 - 1; i >= 0; i--)
            //{
            //    Console.WriteLine($"{b.Remove()} has been removed from the array.");
            //    Console.WriteLine($"{b.Count}/{b.Capacity}");

            //}


            //var ba = new DataStructures.Array.Array<int>(11, 13, 7, 1, 3, 9);
            //var cba = ba.Clone() as DataStructures.Array.Array<int>;


            //foreach (var item in ba)
            //{
            //    Console.WriteLine($"{item,-3}");
            //}

            //Console.WriteLine("-----");

            //foreach (var item in cba)    //klonladığımız yapı aynı yapılara sahip olmaz object olarak gelir
            //{
            //    Console.WriteLine($"{item,-3}");


            //ba.Remove(3);
            //foreach (var item in ba)
            //{
            //    Console.WriteLine(item);
            //}
            //Console.WriteLine($"{ba.Count}/{ba.Capacity}");

            //ba.Insert(15, 6);
            //foreach (var item in ba)
            //{
            //    Console.WriteLine(item);
            //}
            //Console.WriteLine($"{ba.Count}/{ba.Capacity}");



            //ba.IndexOf(5);

            //ba.Clear();
            //foreach (var item in ba)
            //{
            //    Console.WriteLine(item);
            //}




            //var ex = new DataStructures.Array.Array<int>()
            //{
            //    7,87,9,2,13,5,7
            //};



            //ex.BubbleSort();
            //foreach (var item in ex)
            //{
            //    Console.WriteLine(item); ;
            //}
        }

        private static void SinglyLinkedListApp4()
        {
            var rnd = new Random();
            var initial = Enumerable.Range(1, 5).OrderBy(x => rnd.Next()).ToList();
            var list = new SinglyLinkedList<int>(initial);
            foreach (var item in list)
            {
                Console.WriteLine(item);
            }

            list.RemoveFirst();
            list.RemoveFirst();
            list.RemoveLast();
            list.RemoveLast();


            foreach (var item in list)
            {
                Console.Write(item + " ");
            }
        }

        private static void SinglyLinkedLİstApp3()
        {
            //Language Integrated Query - LINQ -> asıl amacı veri kaynakları üzerinde sorgulama yapmaktır.
            //LINQ, C# diline entegre edilmiş bir sorgulama dilidir ve
            //veri kaynaklarına yönelik sorguların daha okunabilir ve anlaşılır bir şekilde yazılmasını sağlar.
            //LINQ, koleksiyonlar, diziler, veritabanları ve XML gibi farklı veri kaynaklarına uygulanabilir.


            var rnd = new Random();
            var initial = Enumerable.Range(1, 10).OrderBy(x => rnd.Next()).ToList(); // 1den başlayan ve 10 sayıdan oluşan bir liste oluşturur ve karıştırır
            var linkedlist = new SinglyLinkedList<int>(initial);

            var q = from item in linkedlist
                    where item % 2 == 1
                    select item;    //LINQ sorgusu ile linkedlist içerisindeki tek sayıları seçer

            //foreach (var item in q)
            //{
            //    Console.WriteLine(item);
            //}

            linkedlist.Where(x => x > 5).ToList().ForEach(x => Console.Write(x + " "));
        }

        private static void SinglyLinkedListApp2()
        {
            var arr = new char[] { 'a', 'b', 'c' };
            var arrlist = new ArrayList(arr);
            var list = new List<char>(arr);

            var clinkedlist = new LinkedList<char>(list);

            list.AddRange(new char[] { 'd', 'e', 'f' });

            var linkedlist = new SinglyLinkedList<char>(list);


            foreach (var item in linkedlist)
            {
                Console.Write(item);
            }
        }

        private static void SinglyLinkedListApp1()
        {
            var linkedlist = new SinglyLinkedList<int>();
            linkedlist.AddFirst(1);
            linkedlist.AddFirst(2);
            linkedlist.AddFirst(3);
            //3 -> 2 -> 1

            linkedlist.AddLast(4);
            linkedlist.AddLast(5);
            linkedlist.AddLast(6);

            // 3 -> 2 -> 1 -> 4 -> 5 -> 6 O(n)




            linkedlist.AddAfter(linkedlist.Head.Next, 32);
            // 3 -> 2 -> 32 -> 1 -> 4 -> 5 -> 6 O(n)




            foreach (var item in linkedlist)
            {
                Console.WriteLine(item);
            }


            Console.ReadKey();
        }
    }
}
