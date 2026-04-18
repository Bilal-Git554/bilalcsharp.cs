using System;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace exceptionalhandling.cs
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("enter the number");
                string input1 = Console.ReadLine();
                if (string.IsNullOrEmpty(input1))//cannot chehck empty value in int because there is no empty value in int...so we took 
                                                 //as string and then we are parsing it...
                {
                    throw new ArgumentNullException("Number cannot be zero");
                }
                int num = int.Parse(input1);//parsing...

                Console.WriteLine("enter the number");
                string input2 = Console.ReadLine();
                if (string.IsNullOrEmpty(input2))
                {
                    throw new ArgumentNullException("Number cannot be zero");

                }
                int num2 =int.Parse(input2);

                //    if(num2==0)
                //    {
                //        throw new DivideByZeroException("enter number only") //only thorws error when num2 is zero....
                //        int num = int.Parse(Console.ReadLine());
                //        int num2 = int.Parse(Console.ReadLine());
                //    }

                Console.WriteLine(num / num2);
            }
            catch (FormatException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (ArgumentNullException)
            {
                Console.WriteLine("value cannot be zero");
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine(ex.Message);
            }


        }
    }
}
