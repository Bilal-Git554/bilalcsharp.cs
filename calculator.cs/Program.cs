namespace calculator.cs
{
    internal class Program
    {
        static void Main(string[] args)
        {
            declaration d= new declaration();
            do
            {
                Console.WriteLine("Enter a NUmber:");

                d.Num1 = int.Parse(Console.ReadLine());
                Console.WriteLine("Enter Another NUmber:");
                d.Num2 = int.Parse(Console.ReadLine());
                Console.WriteLine("Enter the Operator");
                d.ChooseOperator = Console.ReadLine();
                d.ConditionMeth();
                Console.WriteLine("do u want to do math again Y/N");
                //d.repeat = Console.ReadKey().KeyChar.ToString().ToUpper() == "Y";
                ConsoleKeyInfo keyInfo = Console.ReadKey();
                d.repeat = (keyInfo.KeyChar == 'y') || (keyInfo.KeyChar == 'Y');

            } while (d.repeat == true);
        }
    }
}
