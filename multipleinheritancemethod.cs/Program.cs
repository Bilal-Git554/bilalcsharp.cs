namespace multipleinheritancemethod.cs
{
    class grandfather
    {
        public string gname;
        public grandfather()
        {
            Console.WriteLine("grandfather constructor");
        }
        public void grandfathername(string name)
        {
            this.gname = name;
        }
        public string returngname()
        {
            return this.gname;
        }
    }
    class parent : grandfather
    {
        public string pname;
        public parent()
        {
            Console.WriteLine("parent constructor");
        }
        public void parentname(string name)
        {
            this.pname = name;
        }
        public string returnpname()
        {
            return this.pname;
        }
    }
    class child : parent
    {
        public string cname;
        public child()
        {
            Console.WriteLine("child constructor");
        }
        public void childname(string name)
        {
            this.cname = name;
        }
        public string returncname()
        {
            return this.cname;
        }
        public static string returntime()
        {
            return DateTime.Now.ToString();
        }
    }



    internal class Program
    {
        static void Main(string[] args)
        {
            child childs = new child();
            Console.WriteLine("====================================");
            Console.WriteLine("enter grandfather name:");
            childs.grandfathername(Console.ReadLine());
            Console.WriteLine("====================================");
            Console.WriteLine("enter parent name:");
            childs.parentname(Console.ReadLine());
            Console.WriteLine("====================================");
            Console.WriteLine("enter child name:");
            childs.childname(Console.ReadLine());
            Console.WriteLine("====================================");


            Console.WriteLine("Grand Father Name is:" + childs.returngname());
            Console.WriteLine("Father Name is:" + childs.returnpname());
            Console.WriteLine("Child Name is:" + childs.returncname());
            Console.WriteLine(child.returntime());


        }
    }
}
