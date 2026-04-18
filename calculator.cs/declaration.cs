using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace calculator.cs
{
    internal class declaration
    {
        private int num1;
        public int Num1 { set; get; }
        private int num2;
        public int Num2 { set; get; }
        public string ChooseOperator;
        public bool repeat;
        public void ConditionMeth()
        {
            if (ChooseOperator == "+")
            {
                Console.WriteLine(Num1 + Num2);
            }
            else if (ChooseOperator == "-")
            {
                Console.WriteLine(Num1 - Num2);
            }
            else if (ChooseOperator == "*")
            {
                Console.WriteLine(Num1 * Num2);
            }
            else if (ChooseOperator == "/")
            {
                Console.WriteLine(Num1 / Num2);
            }
            else if (ChooseOperator == "%")
            {
                Console.WriteLine(Num1 % Num2);
            }
            else
            {
                Console.WriteLine("Enter the Operator Of +,-,/,*,%");
            }
        }
    }
}
