using System.Threading.Channels;

namespace classpprogram.cs
{
    partial class student
    {
        string name;
        int age;
        int birthyear;
        //public void setname(string name)
        //{
        //    this.name = name;
        //}
        //public string getname()
        //{
        //    return this.name;
        //}
        //public void setage(int age) 
        //{
        //    this.age= age;
        //}
        //public int getage()
        //{
        //    return this.age;
        //}
        //public void setbirth(int birthyear)
        //{
        //    this.birthyear = birthyear;
        //}
        //public int getbirth()
        //{
        //    return this.birthyear;
        //}


        //public string Name
        //{
        //    set { this.name = value; }
        //    get { return this.name; }
        //}
        //public int Age
        //{
        //    set { this.age = value; }
        //    get { return this.age; }
        //}
        //public int Birthyear
        //{
        //    set { this.birthyear = value; }
        //    get { return this.birthyear; }
        //}
        //Console.WriteLine("more simplified==================");
        //    public string Name 
        //{
        //    set{};get { };
        //}
        //public student() { }

    }
    partial class student
    {
        public student(string na, int ag, int birth)
        {
            this.name = na;
            this.age = ag;
            this.birthyear = birth;


        }
        public string getvalue()
        {
            //string s = string.Format("name {0} age{1}");
            //return s;========>>>>>>>one method
            return $"name {this.name} age {this.age} dob{this.birthyear}";
        }
    }


    //class prof
    //{
    //    string profname;
    //    int profage;
    //    public void assign(string pn,int pa)
    //    {
    //        this.profname = pn;
    //        this.profage = pa;
    //    }
    //    public string returnvalue()
    //    {
    //        return $"name {this.profname} age {this.profage}";
    //    }
    //    static prof()
    //    {
    //        Console.WriteLine("this is static constructor");

    //    }
    //    public static string currenttime() //static can be called using class name itself...
    //    {
    //        return DateTime.Now.Year.ToString();
    //    }
    //}

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("enter name;");
            string tempname=Console.ReadLine();
            Console.WriteLine("enter age");
            int tempage=int.Parse(Console.ReadLine());
            Console.WriteLine("enter birth year");
            int tempbirth=int.Parse(Console.ReadLine());
            student s=new student(tempname,tempage,tempbirth);
            Console.WriteLine(s.getvalue()); 
            Console.WriteLine("constructor method==========================");
            //student std = new student();
            //Console.WriteLine("enter name");
            //std.Name = Console.ReadLine();
            //Console.WriteLine("enter age");
            //std.Age=int.Parse(Console.ReadLine());
            //Console.WriteLine("enter birthyear");
            //std.Birthyear=int.Parse(Console.ReadLine());
            //Console.WriteLine(std.Name);
            //Console.WriteLine(std.Age);
            //Console.WriteLine(std.Birthyear);
            //Console.WriteLine("property method=================================");
            //student std2 = new student();
            //Console.WriteLine("enter name");
            //std2.setname(Console.ReadLine());
            //Console.WriteLine("enter age");
            //std2.setage(int.Parse(Console.ReadLine()));
            //Console.WriteLine("enter birthyear");
            //std2.setbirth(int.Parse(Console.ReadLine()));
            //Console.WriteLine(std2.getname());
            //Console.WriteLine(std2.getage());
            //Console.WriteLine(std2.getbirth());
            //Console.WriteLine("seperate assign method=======================================");
            //prof pr = new prof();
            //pr.assign("abbas", 40);
            //Console.WriteLine(pr.returnvalue());
            //Console.WriteLine(prof.currenttime());

        }
    }
}
