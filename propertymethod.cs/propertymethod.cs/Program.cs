using System.Security.Cryptography.X509Certificates;
namespace propertymethod.cs
{
    internal class Program
    {
        public class info
        {
            public string name;
            public int age;
            //public void setname(string name)
            //{
            //    this.name = name;
            //}
            //public string getname()
            //{
            //    return $"{this.name}";
            //}
            //public void setage(int age) 
            //{
            //    this.age = age;
            //}
            //public int getage()
            //{
            //    return this.age;
            //}
            public string Name
            {
                set { this.name= value; }
                get { return this.name; }
            }
            public int Age
            {
                set { this.age= value; }
                get { return this.age; }
            }
            public string allvalues()
            {
                return $"Name:{this.Name} Age:{this.Age}";
            }
           
            public info() 
            {
                Console.WriteLine("This is a Constructor:");
            }
        }
        public static void Main(string[] args)
        {

            info information = new info();
            //information.setname("BILAL");
            //information.setage(19);
            //Console.WriteLine(information.getname());
            //Console.WriteLine(information.getage());
            Console.WriteLine("Enter your name:");
            information.Name = Console.ReadLine().ToUpper();
            Console.WriteLine("Enter your age:");
            information.Age=int.Parse(Console.ReadLine());
            Console.WriteLine(information.allvalues()+"\n"+"====================");


        }
    }
}