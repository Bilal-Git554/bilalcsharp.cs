namespace hierachicalinheritance.cs
{
    class grandfather
    {
        string gname;
        int age1;
        public string Name
        {
            set { this.gname = value; }
            get { return this.gname; }
        }
        public void age(int a1)
        {
            this.age1 = a1;
        }
        public int return1()
        {
            return this.age1;
        }
        
    }
    class father : grandfather
    {
        string fname;
        int age2;
        public string Name1
        {
            set { this.fname = value; }
            get { return this.fname; }
        }
        public void age(int a2)
        {
            this.age2 = a2;
        }
        public int return2()
        {
            return this.age2;
        }
        
    }
    class child : grandfather
    {
        string cname;
        int age3;
        public string Name2
        {
            set { this.cname = value; }
            get { return this.cname; }
        }
        public void age(int a3)
        {
            this.age3 = a3;
        }
        public int return3()
        {
            return this.age3;
        }
        
    }


    internal class Program
    {
        static void Main(string[] args)
        {
            father f = new father();
            Console.WriteLine("enter grandfather name:");
            f.Name = (Console.ReadLine());
            Console.WriteLine("enter grandfather age:");
            f.age(int.Parse(Console.ReadLine()));
            Console.WriteLine("enter father name:");
            f.Name1 = (Console.ReadLine());
            Console.WriteLine("enter father age:");
            f.age(int.Parse(Console.ReadLine()));
            Console.WriteLine("======================================");

            child c = new child();
            Console.WriteLine("enter child name:");
            c.Name2 = (Console.ReadLine());
            Console.WriteLine("enter child age:");
            c.age(int.Parse(Console.ReadLine()));


            Console.WriteLine(f.Name);
            Console.WriteLine(f.Name1);
            Console.WriteLine(c.Name2);
            Console.WriteLine(f.return1());
            Console.WriteLine(f.return2());
            Console.WriteLine(c.return3());


        }
    }
}
