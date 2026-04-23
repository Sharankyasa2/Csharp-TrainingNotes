using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpDay2
{
    internal class Calculator
    {
        static void Main(string[] args)
        {
            double num1, num2, op;
            Console.WriteLine("Enter 1st Number");
            num1 = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Enter 2nd Number");
            num2 = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Choose the operation number:");
            Console.WriteLine("1.Add 2.Substraction 3.Multiplication 4.Division");
            op= Convert.ToInt32(Console.ReadLine());

            switch (op)
            {
                case 1:
                    Console.WriteLine(num1 + "+" + num2 + "=" + (num1 + num2));
                    break;

                case 2:
                    Console.WriteLine(num1 + "-" + num2 + "=" + (num1 - num2));
                    break;

                case 3:
                    Console.WriteLine(num1 + "*" + num2 + "=" + (num1 * num2));
                    break;

                case 4:
                    Console.WriteLine(num1 + "/" + num2 + "=" + (num1 / num2));
                    break;

                default:
                    Console.WriteLine("Enter Correct Operation Number");
                    break;
            }
        }
    }
}
