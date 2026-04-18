namespace abstractmethod.cs
{
    abstract class apartment
    {
        public string fruit;
        public int price;
        public abstract void setfruit(string f);
        public abstract void setprice(int p);
        public abstract string getfruit();
        public abstract int getprice();
        public void showmethod()
        {
            Console.WriteLine("this is concrete method from abstract class");
        }
    }
    class house : apartment
    {
        public override void setfruit(string f)
        {
            this.fruit = f;
        }
        public override string getfruit()
        {
            return this.fruit;
        }
        public override void setprice(int p)
        {
            this.price = p;
        }
        public override int getprice()
        {
            return this.price;
        }
        public void display()
        {
            Console.WriteLine("fruit name is" + this.fruit);
            Console.WriteLine("price of the fruit is" + this.price);
        }
    }


    internal class Program
    {
        static void Main(string[] args)
        {
            apartment h = new house ();//why because interface and abstarct is a run time process its see the instance new house();
                                       //thats why methods are called from apratment reference...
                                       //compile time checks syntax are correct 
                                       //run time checks the logic...
            h.setfruit("blackberry");
            h.setprice(100);
            Console.WriteLine(h.getfruit());
            Console.WriteLine(h.getprice());
            house a = (house)h;//error because it is wrong for compile time(syntax) and it is right for run time...
            h.showmethod();
            a.display();
        }
    }
}
