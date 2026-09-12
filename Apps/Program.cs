using DataStructures.LinkedList.DoublyLinkedList;
using DataStructures.LinkedList.SinglyLinkedList;
using System.Collections;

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
