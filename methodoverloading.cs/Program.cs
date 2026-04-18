using System.Reflection.Metadata.Ecma335;

namespace methodoverloading.cs
{
    class overloading
    {
        public int add(int a,int b)
        {
            return a + b;
        }
        public int add(int a,int b,int c) 
        {
            return a + b + c;
        }
        public double add(double a1,double b1,double c1) 
        {
            return a1+ b1 + c1;
        }

    }

    internal class Program
    {
        static void Main(string[] args)
        {
         overloading ov= new overloading();
            Console.WriteLine("enter two numbers");
            int a=int.Parse(Console.ReadLine());
            int b=int.Parse(Console.ReadLine());
            Console.WriteLine("do you want to add another number in int Yes or No");
            string d=Console.ReadLine().ToUpper();
            if(d=="YES")
            {
                Console.WriteLine("enter another int value");
                int c=int.Parse(Console.ReadLine());
                Console.WriteLine("this is three paramter value of int value");
                Console.WriteLine(ov.add(a, b, c));
            }
            else
            {
                Console.WriteLine("you choose not to enter another value of int");
            }
            Console.WriteLine("==============================");
            Console.WriteLine("this is two paramter method");
            Console.WriteLine(ov.add(a,b));
            Console.WriteLine("==============================");
            Console.WriteLine("enter three decimal or normal value");
            double a1=double.Parse(Console.ReadLine());
            double b1=double.Parse(Console.ReadLine());
            double c1=double.Parse(Console.ReadLine());
            Console.WriteLine("this is double with three paramter method");
            Console.WriteLine(ov.add(a1, b1, c1));
        }
    }
}
