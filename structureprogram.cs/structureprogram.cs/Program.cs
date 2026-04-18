namespace structureprogram.cs
{
    public struct professor
    {
        public string name;
        public int age;
        public double salary;
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            professor p; //for single use 
            int input;
            Console.WriteLine("enter total no.of professors u need to enter");
            input = int.Parse(Console.ReadLine());
            professor[] prof;//for arrray use 
            prof = new professor[input];
            for (int i = 0; i < prof.Length; i++)
            {
                Console.WriteLine("enter professor name");
                prof[i].name = Console.ReadLine();
                Console.WriteLine("enter professor age");
                prof[i].age = int.Parse(Console.ReadLine());
                Console.WriteLine("enter professor salary");
                prof[i].salary = double.Parse(Console.ReadLine());
                Console.WriteLine("============================================");
            }
            foreach (professor prof_ in prof)
            {
                Console.WriteLine("NAME:"+prof_.name);
                Console.WriteLine("AGE:" + prof_.age);
                Console.WriteLine("SALARY:" + prof_.salary);
                Console.WriteLine("================================");
            }
        }
    }
}
