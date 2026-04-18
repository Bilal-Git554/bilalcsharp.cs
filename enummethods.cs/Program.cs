using static enummethods.cs.variable;

namespace enummethods.cs
{
   public class variable
    {
         public enum numbers
        {
            one=1, two=2, three=3, four=4, five=5, six=6

        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
         numbers v = numbers.four;
         Console.WriteLine(v.ToString());
            //int num=(int) numbers.one;
            //   Console.WriteLine(num);
            numbers n = numbers.one;
            Console.WriteLine(Convert.ToInt64(n));

        }
    }
}
