using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace listandclass.cs
{
    internal class student
    {
        public string name { set; get; }
        public string checkage;
        public string checkmark;
        public int age { set; get; }
        public double mark { set; get; }
        public string tempvar;
        public int loopsize, loopsize2;
        public bool addagain;
        public bool preview;
        public bool remove;
        public bool condition;
        public bool repeatprocess;
        public List<student> std = new List<student>();


        public void CheckName(string name)
        {
            if (string.IsNullOrEmpty(this.name))
            {
                throw new ArgumentNullException("Value Cannot Be Empty!");
            }
            if (this.name.All(char.IsDigit))
            {
                throw new Exception("Enter Alphabets Only!");
            }
        }


        public void CheckAge(string checkage)
        {
            if (string.IsNullOrEmpty(this.checkage))
            {
                throw new ArgumentNullException("Value Cannot Be Empty!");

            }
            if (this.checkage.All(char.IsLetter))
            {
                throw new Exception("Enter Age as Number Only!");
            }
        }


        public void CheckMark(string checkmark)
        {
            if (string.IsNullOrEmpty(this.checkmark))
            {
                throw new ArgumentNullException("Value Cannot Be Empty!");

            }
            if (this.checkmark.All(char.IsLetter))
            {
                throw new Exception("Enter Mark as Number Only!");

            }
        }


        public void AddMethod()
        {
            Console.WriteLine();
            Console.WriteLine("Do You Want To Add More Student Info: YES/NO");
            this.addagain = Console.ReadLine().ToUpper() == "YES";
            Console.WriteLine();
            while (this.addagain == true)
            {
                Console.WriteLine("How Many Number Of Student Do You Want To Enter:");
                this.loopsize2 = int.Parse(Console.ReadLine());
                Console.WriteLine();
                for (int i = 0; i < this.loopsize2; i++)
                {
                    student s3 = new student();
                    Console.WriteLine();
                    Console.WriteLine("1. Enter Your Name:");
                    s3.name = Console.ReadLine();
                    s3.CheckName(s3.name);
                    Console.WriteLine("2. Enter Your Age:");
                    s3.checkage = Console.ReadLine();
                    s3.CheckAge(s3.checkage);
                    s3.age = Convert.ToInt32(s3.checkage);
                    Console.WriteLine("3. Enter Your Mark:");
                    s3.checkmark = Console.ReadLine();
                    s3.CheckMark(s3.checkmark);
                    s3.mark = Convert.ToDouble(s3.checkmark);


                    std.Add(s3);

                    Console.WriteLine();
                }


                Console.WriteLine("Do You Want To Add Student Info Again: YES/NO");
                this.addagain = Console.ReadLine().ToUpper() == "YES";
            }
        }


        public void ShowValues()
        {
            Console.WriteLine();
            Console.WriteLine("Do You Want To Preview The List Before Removig: YES/NO");
            this.preview = Console.ReadLine().ToUpper() == "YES";
            while (this.preview == true)
            {
                Console.WriteLine("Current List:");
                Console.WriteLine();
                Console.WriteLine("The Student Information are:");
                Console.WriteLine();
                foreach (student member in this.std)
                {
                    Console.WriteLine("1.Name:{0}2.Age:{1}3.Mark:{2}", member.name + "\n", member.age + "\n", member.mark+"%"+ "\n");
                    Console.WriteLine();
                }


                Console.WriteLine("Do You Want To Preview The List Again Before Removig: YES/NO");
                this.preview = Console.ReadLine().ToUpper() == "YES";
            }
        }


        public void RemoveMethod()
        {
            Console.WriteLine();
            Console.WriteLine("Are You Willing To Remove The Elements: YES/NO");
            this.remove = Console.ReadLine().ToUpper() == "YES";
            while (this.remove == true)
            {

                Console.WriteLine();
                this.condition = false;
                Console.WriteLine("Enter The Name To Remove:");
                this.tempvar = Console.ReadLine();
                for (int i = 0; i < std.Count; i++)
                {
                    if (this.tempvar == this.std[i].name)
                    {
                        this.std.RemoveAt(i);
                        this.condition = true;
                        Console.WriteLine();
                        Console.WriteLine("Entered Name Is Removed.");
                        break;
                    }

                }
                if (this.condition == false)
                {
                    Console.WriteLine("Enter Name Is Not Found!");
                }


                Console.WriteLine();
                Console.WriteLine("Are You Willing To Remove The Elements Again: YES/NO");
                this.remove = Console.ReadLine().ToUpper() == "YES";
            }
        }


        public void FinalShowValue()
        {
            Console.WriteLine();
            if (this.std.Count == 0)
            {
                Console.WriteLine("The List Is Empty.");
            }
            else
            {
                Console.WriteLine("List After Updation:");
                Console.WriteLine();
                Console.WriteLine("The Student Information are:");
                Console.WriteLine();
                foreach (student member in this.std)
                {
                    Console.WriteLine("1.Name:{0}2.Age:{1}3.Mark:{2}", member.name + "\n", member.age + "\n", member.mark + "%" + "\n");
                    Console.WriteLine();
                }
            }
        }


        public static void TimeMethod()
        {
            Console.WriteLine("The Time is:" + " " + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss tt"));
        }
    }

}
