namespace writeandread.cs
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("enter text");
            string user = Console.ReadLine();
            string file = "user.txt";
            File.WriteAllText(file, user);
            string show=File.ReadAllText(file);
            Console.WriteLine(show);
        }
    }
}
