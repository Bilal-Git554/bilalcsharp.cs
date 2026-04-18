namespace filereplace.cs
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("enter the text");
            string texts = Console.ReadLine();
            File.WriteAllText("recall.txt", texts);
            string read = File.ReadAllText("recall.txt");
            Console.WriteLine("enter the  mistaken the  words");
            string mistake = Console.ReadLine();
            Console.WriteLine("enter the replacing words");
            string replace = Console.ReadLine();
            string final = read.Replace(mistake, replace);
            File.WriteAllText("recall.txt", final);
            if(File.Exists("recall.txt"))
            {
                Console.WriteLine("file is exists");
            }

        }
    }
}
