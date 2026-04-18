namespace basics.cs
{
    internal class Program
    {
        static void Main(String[] args)
        {
            string name,courseinput,courseoutput=string.Empty,output=string.Empty;
            //int age,arrvalue;
            //int[] size;
            int age;
            double avg;
            Boolean validcourse=false;
            Boolean continuecourse=false;
            do
            {
                Console.WriteLine("enter name ");
                name = Console.ReadLine();
                Console.WriteLine("enter age ");
                age = int.Parse(Console.ReadLine());
                Console.WriteLine("enter average");
                avg = double.Parse(Console.ReadLine());
                //Console.WriteLine("enter total no.of array");
                //arrvalue = int.Parse(Console.ReadLine());
                //size=new int[arrvalue];
                //Console.WriteLine(arrvalue);
                while (validcourse == false)
                {
                    Console.WriteLine("enter the course=> bsccs,bscit,bca");
                    courseinput = Console.ReadLine().ToLower();
                    switch (courseinput)
                    {
                        case "bsccs": courseoutput = (avg >= 80) ? "eligible for bsc cs" : "not eligible for bsc cs"; validcourse = true; break;
                        case "bscit": courseoutput = (avg >= 60 && avg < 80) ? "eligible for bsc it" : "not eligible for bsc it"; validcourse = true; break;
                        case "bca": courseoutput = (avg >= 40 && avg < 60) ? "eligible for bca" : "not eligible for bca"; validcourse = true; break;
                        default:
                            Console.WriteLine("select the valid course"); break;
                    }
                }
                output += courseoutput;
                if (age > 18)
                {
                    if (avg >= 80)
                    {
                        output += (" eligible for bsc cs");
                    }
                    else if (avg >= 60 && avg < 80)


                    {
                        output += (" eligible for bsc it");
                    }
                    else if (avg >= 40 && avg < 60)

                    {
                        output += (" eligible for bca");
                    }
                    else
                    {
                        output += ("not eligible");
                    }
                }
                else
                {
                    output += ("u r under age");
                }
                Console.WriteLine(output);
                Console.WriteLine("do u want to continue adding yes/no");
                continuecourse=(Console.ReadLine().ToUpper()=="YES");
                validcourse = false;
            }
            while (continuecourse==true);
        }
    }
            
}            
        
    
