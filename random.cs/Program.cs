namespace random.cs
{
    class var
    {
        public double number;
        public double randomnum;
        public bool again;
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            var v= new var();
            Random random = new Random();
            do
            {
                Console.WriteLine("enter a number from 1-10");
                v.number = double.Parse(Console.ReadLine());
                v.randomnum = random.Next(1, 11);
                if (v.number == v.randomnum)
                {
                    Console.WriteLine("U r a Winner");
                    Console.WriteLine("the result is:" + "\n");
                    Console.WriteLine("the random number" + v.randomnum);
                    Console.WriteLine("the number u entered" + v.number);
                }
                else
                {
                    Console.WriteLine("U Lost");
                }
                Console.WriteLine("do u want to be a winner Y/N");
                v.again = Console.ReadKey().KeyChar.ToString().ToUpper() == "Y";
                Console.WriteLine("\n");
            } while (v.again == true);

        }
    }
}
