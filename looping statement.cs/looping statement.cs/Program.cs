using System.Drawing;

namespace looping_statement.cs
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //    int userinput;
            //    int[] size;
            //    Console.WriteLine("enter array size");
            //    userinput = int.Parse(Console.ReadLine());
            //    size = new int[userinput];
            //    for (int i = 0; i < size.Length; i++)
            //    {
            //        size[i] = int.Parse(Console.ReadLine());
            //    }
            //    //for (int i = 0; i < size.Length; i++)
            //    //{
            //    //    Console.WriteLine(size[i]);
            //    //}
            //    foreach(int s in  size) 
            //    {
            //           Console.WriteLine(size);

            //    }
            int a = 2;
            int b=2;
            for (int i = 0; i < 2; i++) 
            {
                Console.WriteLine("outer loop");
                
                for (int j = 0; j < 2; j++)
                {
                    Console.WriteLine("inner loop");
                }
            }
        }
    }
}
