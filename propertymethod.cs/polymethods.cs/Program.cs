namespace polymethods.cs
{
    class a
    {
        string name;
        int age;
        public virtual  void method(string na, int ag)
        {
            this.name = na;
            this.age = ag;
        }
        public  virtual string returnvalues()
        {
            return $"{this.name} {this.age}";
        }
        public  virtual void show()
        {
            Console.WriteLine("this is class a method:");
        }
    }
    class b : a
    {
        string name;
        int age;
        public  override void method(string na, int ag)
        {
            this.name = na;
            this.age = ag;
        }
        public  override string returnvalues()
        {
            return $"{this.name} {this.age}";

        }
        public override void show()
        {
            Console.WriteLine("this is class b method:");
        }
        public void methodB()
        {
            Console.WriteLine("this is class b method");
        }
    }
    //class a
    //{
    //    public void method()
    //    {
    //        Console.WriteLine("thsi is class a");
    //    }
    //}
    //class b : a
    //{
    //    public void method()
    //    {
    //        Console.WriteLine("thsi is class b");
    //    }
    //}



    internal class Program
    {
        static void Main(string[] args)
        {
            b obj = new b();//compiler time hurry and its all depends on REFERENCE when without vir/over
                           //and its become runtime when with vir/over...
                            //compile time checks syntax are correct 
                            //run time checks the logic...
            Console.WriteLine("enter name:");
            string nameof = Console.ReadLine();
            Console.WriteLine("enter age:");
            int ageof = int.Parse(Console.ReadLine());
            obj.method(nameof, ageof);
            Console.WriteLine(obj.returnvalues());
            obj.show();
            obj.methodB();

            //a obj = new b();
            //obj.method();
        }
    }
}