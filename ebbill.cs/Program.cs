namespace ebbill.cs
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string cw;
            cw = ("This is EB-Bill Caclculator:" + "\n");
            cw += ("1). 1-100 Units Free" + "\n");
            cw += ("2). 100-200 Units 5Rs. Per Unit" + "\n");
            cw += ("3). Above 200-300 Units 7Rs. Per Unit" + "\n");
            cw += ("4). Above 300-600 Units 10Rs. Per Unit" + "\n");
            cw += ("5). Greater Than 1000 Units 15Rs. Per Unit" + "\n");
            Console.Write(cw + "\n");
            do
            {
                try
                {
                    int a = 5, b = 7, c = 10, d = 15;
                    Console.WriteLine("==================================");
                    Console.WriteLine("Enter Current Month Unit:");
                    string inpt = Console.ReadLine();
                    if (string.IsNullOrEmpty(inpt))
                    {
                        throw new ArgumentNullException("FIELDS CANNOT BE EMPTY!");
                    }
                    int crt = Convert.ToInt32(inpt);
                    Console.WriteLine("Enter Previous Month Unit:");
                    string inpt2 = Console.ReadLine();
                    if (string.IsNullOrEmpty(inpt2))
                    {
                        throw new ArgumentNullException("FIELDS CANNOT BE EMPTY!");
                    }
                    int prev = Convert.ToInt32(inpt2);
                    if (crt < prev || crt <= 0)
                    {
                        throw new Exception("UNITS CANNOT BE NEGATIVE Or Zero.");
                    }
                    if (prev > crt || prev <= 0)
                    {
                        throw new Exception("UNITS CANNOT BE NEGATIVE Or Zero.");
                    }
                    int totalunit = crt - prev;
                        Console.WriteLine("Your Payable Units Are:" + " " + totalunit);
                        if (totalunit >= 1 && totalunit <= 100)
                        {
                            Console.WriteLine("No Need To Pay!");
                        }
                        else if (totalunit > 100 && totalunit <= 200)
                        {
                            Console.WriteLine("You Need To Pay The Amount Of: " + "Rs." + (totalunit * a));
                        }
                        else if (totalunit > 200 && totalunit <= 300)
                        {
                            Console.WriteLine("You Need To Pay The Amount Of: " + "Rs." + (totalunit * b));

                        }
                        else if (totalunit > 300 && totalunit <= 600)
                        {
                            Console.WriteLine("You Need To Pay The Amount Of: " + "Rs." + (totalunit * c));

                        }
                        else if (totalunit > 600 && totalunit > 1000)
                        {
                            Console.WriteLine("You Need To Pay The Amount Of: " + "Rs." + (totalunit * d));
                        }
                    }
                
                catch (FormatException)
                {
                    Console.WriteLine("Enter Units As Number Only!");
                }
                Console.WriteLine("Do You Want To Check For Another House? Y/N ");
                 
            }

            while (Console.ReadKey(true).KeyChar.ToString().ToUpper() == "Y");




        }
    }
}
