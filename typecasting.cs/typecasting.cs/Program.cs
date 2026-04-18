namespace typecasting.cs
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int a = 9;
            double b = a;
            Console.WriteLine(b);  //implicit small to big...

            double a1 = 9.98;
            int b1 = (int)a1;
            Console.WriteLine(b1);//explicit big to small...

        }
    }
}
