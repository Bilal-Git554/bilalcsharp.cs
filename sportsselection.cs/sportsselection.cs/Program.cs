using System.Runtime.Intrinsics.X86;

namespace sportsselection.cs
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string name, selecting, strholding = string.Empty;
            int age, experience;
            Boolean check = false;
            Boolean checkfinal = false;
            do
            {
                Console.WriteLine("enter u r name");
                name = Console.ReadLine();
                Console.WriteLine("enter u r age");
                age = int.Parse(Console.ReadLine());
                Console.WriteLine("enter u r experience in combat sports");
                experience = int.Parse(Console.ReadLine());
                while (check == false)
                {
                    Console.WriteLine("enter u r sports=> BOXING,MMA,MUAY THAI");
                    selecting = (Console.ReadLine().ToUpper());
                    switch (selecting)
                    {
                        case "MUAY THAI": strholding = (experience >= 10 && experience > 5) ? "u r selected for muay thai" : "u r not selected for muay thai"; check = true; break;
                        case "MMA": strholding = (experience >= 5 && experience > 3) ? "u r selected for mma" : "u r not selected for mma"; check = true; break;
                        case "BOXING": strholding = (experience >= 3) ? "u r selected for boxing" : "u r not selected for boxing"; check = true; break;
                        default:
                            Console.WriteLine("selectet the given sport"); break;
                    }
                }
                Console.WriteLine(strholding);
                if (experience >= 10 && experience > 5)
                {
                    Console.WriteLine("u r selected for muay thai");
                }
                else
                {
                    if (experience >= 5 && experience > 3)
                    {
                        Console.WriteLine("u r selected for mma");
                    }
                    else
                    {
                        if (experience >= 3)
                        {
                            Console.WriteLine("u r selected for boxing");
                        }
                        else
                        {
                            Console.WriteLine("mf gain the experience");
                        }
                    }
                }
                Console.WriteLine("=========================================================================================");
                Console.WriteLine("do u want to add participant" + "YES" + "NO");
                checkfinal = (Console.ReadLine().ToUpper() == "YES");
                check = false;
            }
            while (checkfinal==true);

        }
    }
}
