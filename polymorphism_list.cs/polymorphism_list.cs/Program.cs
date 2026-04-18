namespace polymorphism_list.cs
{
    internal class Program
    {
        public class Parent
        {
            public virtual void a_method()
            {
                Console.WriteLine("this is parent class");
            }
            public void Parentt()
            {
                Console.WriteLine("This is Parents Special Method");
            }
            
        }
        public class Child:Parent
        {
            public override void a_method()
            {
                Console.WriteLine("this is child class");
            }
            public void Childd()
            {
                Console.WriteLine("this is child Special method");
            }
            
        }
        public class Grand_Child : Child 
        {
            public override void a_method()
            {
                Console.WriteLine("this is grandchild class");
            }
            public void Grand_Childd()
            {
                Console.WriteLine("This is Grand Child Special Method");
            }
        }
        static void Main(string[] args)
        {
            List<Parent> obj = new List<Parent>();
            obj.Add(new Child());
            obj.Add(new Grand_Child());
            foreach(Parent p in  obj) 
            {
                p.Parentt();
                p.a_method();
                Console.WriteLine(p.GetType());
                Child c = p as Child;
                Grand_Child gc = p as Grand_Child;
                if (c != null)
                {
                    c.Childd();
                }
                if (gc != null)
                {
                    gc.Grand_Childd();
                }
                
                
            }
        }
    }
}
