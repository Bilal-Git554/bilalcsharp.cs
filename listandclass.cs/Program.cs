using System.ComponentModel.Design;
using System.Linq.Expressions;
using System.Runtime.Intrinsics.Arm;

namespace listandclass.cs
{
    internal class Program
    {
        static void Main(string[] args)
        {
            student s = new student();
            do
            {
                Console.WriteLine("THIS IS STUDENT INFORMATION DATA COLLECTOR");
                Console.WriteLine("\t");
                Console.WriteLine("Enter The Number Of Student You Want To Enter:");
                s.loopsize = int.Parse(Console.ReadLine());
                Console.WriteLine();
                for (int i = 0; i < s.loopsize; i++)
                {
                    student s2 = new student();
                    Console.WriteLine("1. Enter Your Name:");
                    s2.name = Console.ReadLine();
                    s2.CheckName(s2.name);
                    Console.WriteLine("2. Enter Your Age:");
                    s2.checkage = Console.ReadLine();
                    s2.CheckAge(s2.checkage);
                    s2.age = Convert.ToInt32(s2.checkage);
                    Console.WriteLine("3. Enter Your Mark:");
                    s2.checkmark = Console.ReadLine();
                    s2.CheckMark(s2.checkmark);
                    s2.mark = Convert.ToDouble(s2.checkmark);


                    s.std.Add(s2);
                    Console.WriteLine();
                }


                s.AddMethod();

                s.ShowValues();

                s.RemoveMethod();

                Console.WriteLine();
                Console.WriteLine("Do You Want To Repeat The Process: YES/NO");
                s.repeatprocess = Console.ReadLine().ToUpper() == "YES";


                //ConsoleKeyInfo keyInfo = Console.ReadKey();
                //s.repeatprocess = (keyInfo.KeyChar == 'Y') || (keyInfo.KeyChar == 'y');
                //=======================================================================
                //s.repeatprocess=Console.ReadKey().KeyChar.ToString().ToUpper() == "Y" ;
                //while (Console.ReadKey(true).KeyChar.ToString().ToUpper()=="Y");

                Console.WriteLine("=============================================");

            }
            while (s.repeatprocess == true);

            s.FinalShowValue();

            student.TimeMethod();
        }
    }
}
