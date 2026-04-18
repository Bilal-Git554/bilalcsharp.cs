using System.Diagnostics.Metrics;
using System.Drawing;
using System.Numerics;

namespace arraymethods.cs
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //string[] candy = new string[] {"eclairs,dairy milk,five start"};
            //foreach(string s in candy) 
            //{
            //    Console.WriteLine(s);
            //}
            Console.WriteLine("================");

            //string[] name = new string[4]
            //{
            //    "bilal","megaruf","mithun","akash"
            //};

            Console.WriteLine("====================");
            //Console.WriteLine("enter the array size");
            //int n=int.Parse(Console.ReadLine());
            //int[] arr = new int[n];
            //Console.WriteLine("enter the array elements ");
            //for (int i = 0;i<n; i++) 
            //{
            //    arr[i]=int.Parse(Console.ReadLine());
            //}
            //foreach(int i in arr)
            //{
            //    Console.WriteLine(i);
            //}
            Console.WriteLine("===============");

            //Console.WriteLine("enter the fruit size:");
            //int sizeOfthefruit=int.Parse(Console.ReadLine());
            //string[] fruits;
            //fruits= new string[sizeOfthefruit];
            //Console.WriteLine("enter the fruits name:");
            //for (int i = 0; i < fruits.Length; i++)
            //{
            //    Console.WriteLine("[{0}]",i);
            //    fruits[i] = Console.ReadLine();
            //}
            //Console.WriteLine("before sorting:");
            //foreach (string fruit in fruits) 
            //{
            //    Console.WriteLine(fruit);
            //}
            //Array.Sort(fruits);
            //Console.WriteLine("after sorted:");
            //foreach (string fruit in fruits)
            //{
            //    Console.WriteLine(fruit);
            //}
            Console.WriteLine("===============");
            //int[,] num = { { 1, 2, 3, 4 }, { 5, 6, 7, 8 } };
            //num[0, 2] = 8;
            //Console.WriteLine(num[0, 2]);
            Console.WriteLine("===================");

            //Console.WriteLine("enter the array size of a");
            //int a = int.Parse(Console.ReadLine());
            //Console.WriteLine("enter the array size of b");
            //int b = int.Parse(Console.ReadLine());
            //int[,] c = new int[a, b];
            //Console.WriteLine("enter the elements");
            //for (int i = 0; i < a; i++)
            //{
            //    for (int j = 0; j < b; j++)
            //    {
            //        Console.WriteLine("[{0}],[{1}]", i, j);
            //        c[i, j] = int.Parse(Console.ReadLine());
            //    }
            //}
            //foreach (int d in c)
            //{
            //    Console.WriteLine(d);
            //}

            Console.WriteLine("enter array size");
            int n = int.Parse(Console.ReadLine());
            string[] arr1 = new string[n];
            Console.WriteLine("enter elements");
            for (int i = 0; i < n; i++)
            {
                arr1[i] = Console.ReadLine();
            }
            Console.WriteLine("array 1 elements");
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine(arr1[i]);
            }

            Console.WriteLine("enter array size");
            int n2 = int.Parse(Console.ReadLine());
            string[] arr2 = new string[n2];
            Console.WriteLine("enter elements");
            for (int i = 0; i < n2; i++)
            {
                arr2[i] = Console.ReadLine();
            }
            Console.WriteLine("array 2 elements");
            for (int i = 0; i < n2; i++)
            {
                Console.WriteLine(arr2[i]);
            }
            bool similar = false;
            for (int i = 0; i < arr1.Length; i++)
            {
                for (int j = 0; j < arr2.Length; j++)
                {
                    if (arr1[i] == arr2[j])
                    {
                        Console.WriteLine("similar array");
                        Console.WriteLine(arr1[i]);
                        similar = true;
                    }
                }
            }
            if (similar != true)
            {
                Console.WriteLine("nothing is matched!");
            }

            string[] arr = { "Bilal", "Bilal", "Megaruf", "Bilal", "Megaruf", "Megaruf Bilal" };
            int count = 1;
            Dictionary<string, int> obj = new Dictionary<string, int>();
            for (int i = 0; i < arr.Length; i++)
            {
                string s = arr[i];
                if (obj.ContainsKey(s))
                {
                    obj[s]++;
                }
                else
                {
                    obj.Add(s, count);
                }
            }
            foreach (var (key, value) in obj)
            {
                Console.WriteLine("Name : " + key);
                Console.WriteLine("No.of.Repetitions : " + value);
            }

        }
    }
}
