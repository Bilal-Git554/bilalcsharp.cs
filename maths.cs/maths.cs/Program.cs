namespace maths.cs
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Console.WriteLine("enter number 1:");
            //int a=int.Parse(Console.ReadLine());
            //Console.WriteLine("enter number 2:");
            //int b=int.Parse(Console.ReadLine());
            //int c=Math.Max(a,b);
            //Console.WriteLine("the biggest number is:"+" "+c);
            Console.WriteLine("===========================================");
            //Console.WriteLine("enter number 1:");
            //int a = int.Parse(Console.ReadLine());
            //Console.WriteLine("enter number 2:");
            //int b = int.Parse(Console.ReadLine());
            //int c = Math.Min(a, b);
            //Console.WriteLine("the smallest number is:" + " " + c);
            Console.WriteLine("===========================================");

            //Console.WriteLine("enter number 1:");
            //int a = int.Parse(Console.ReadLine());
            //double b = Math.Sqrt(a);
            //Console.WriteLine("the square root is:" + " " + b);
            Console.WriteLine("===========================================");

            //Console.WriteLine("enter a negative number:");
            //int a = int.Parse(Console.ReadLine());
            //double b = Math.Abs(a);
            //Console.WriteLine("the positive number is:" + " " + b);
            Console.WriteLine("===========================================");

            //Console.WriteLine("enter number 1:");
            //double a = double.Parse(Console.ReadLine());
            //double b = Math.Round(a);
            //Console.WriteLine("the round off number is:" + " " + b);
            Console.WriteLine("===========================================");

            Random random = new Random();
            //double a=random.NextDouble();
            //Console.WriteLine(a);
            //int b=random.Next(1,1001);
            //double c = (double)b;
            double c = (double)random.Next(1, 101);
            Console.WriteLine(c);
            Console.WriteLine("===========================================");

        }
    }
}
