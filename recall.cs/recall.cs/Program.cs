namespace recall.cs
{
    internal class Program
    {
        public class student
        {
            public string name;
            public int age;
            public int id;
        }
        static void Main(string[] args)
        {
            Dictionary<int, List<student>> dt = new Dictionary<int, List<student>>();
            Console.WriteLine("how many students u want to enter");
            int num = int.Parse(Console.ReadLine());
            for (int i = 1; i <= num; i++)
            {
                List<student> ls = new List<student>();
                student s = new student();
                Console.WriteLine("name");
                s.name = Console.ReadLine();
                Console.WriteLine("age");
                s.age = int.Parse(Console.ReadLine());
                Console.WriteLine("id");
                s.id = int.Parse(Console.ReadLine());
                ls.Add(s);
                dt.Add(i, ls);
            }
            foreach (var (Key, Value) in dt)
            {
                Console.WriteLine(Key);
                foreach (student m in Value)
                {
                    Console.WriteLine(m.name);
                    Console.WriteLine(m.id);
                    Console.WriteLine(m.age);
                }
            }
        }
    }
}
