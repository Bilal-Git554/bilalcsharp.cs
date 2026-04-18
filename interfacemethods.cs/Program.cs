namespace interfacemethods.cs
{
    interface animals
    {
        public void method();
        void showmethod();
        void method2()
        {
            Console.WriteLine("this is concrte method from interface");
        }
    }
    class lion: animals 
    {
        public void method()
        {
            Console.WriteLine("Lion is an animal in the jungle");
        }
        public void showmethod()
        {
            Console.WriteLine("this is a method from interface");
        }
        public void castingmethod()
        {
            Console.WriteLine("this is the example of explicit casting...");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            animals l= new lion();//why because interface and abstarct is a run time process its see the instance new lion();
                                  //thats why methods are called from animals reference...
                                  //compile time checks syntax are correct 
                                  //run time checks the logic...
            l.method();           //how method2 is being called?...
                                  //first at run time it sees the instance and calling inside the lion class
                                  //and then it see method2 but it is not present inside the class then
                                  //it sees the reference animals and checks if there is method called method2 and if its with concrete method 
                                  
            l.showmethod();
            l.method2();
            lion a = (lion)l;
            a.castingmethod();
            ((lion)l).castingmethod();
        }
    }
}
