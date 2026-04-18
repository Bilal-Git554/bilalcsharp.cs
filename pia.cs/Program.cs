namespace pia.cs
{
    interface a
    {
         string Name { get; set; }
        void methodA();
        void methodinterface();
       void NameOf()
        {
            Console.WriteLine("class a method");
            Console.WriteLine($"The Name of the Person is +{this.Name}");
        }
    }
    class b : a
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public void AgeOf()
        {
            Console.WriteLine("class b method");
            Console.WriteLine($"The Age of the Person is +{this.Age}");
        }
        public void methodB()
        {
            Console.WriteLine("this is method B");
        }
        public void methodinterface()
        {
            Console.WriteLine("this is interface method called by derived class");
        }
        public void methodA()
        {
            Console.WriteLine("this is method A");
        }


    }
    internal class Program
    {
        static void Main(string[] args)
        {
            b obj = new b();
            Console.WriteLine("enter u name");
            obj.Name = Console.ReadLine();
            ((a)obj).NameOf();
            obj.methodinterface();
            obj.methodA();
            Console.WriteLine("enter the age");
            obj.Age=int.Parse(Console.ReadLine());
            obj.AgeOf();
            obj.methodB();


        }
    }
}
