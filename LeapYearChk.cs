using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpDay2
{
    internal class LeapYearChk
    {
        static void Main(string[] args)
        {
            int year;
            Console.WriteLine("Enter the Year");
            year=Convert.ToInt32(Console.ReadLine());
            if(year%4==0 && year % 100 != 0)
            {
                Console.WriteLine("Leap Year");
            }
            else if (year % 400 == 0)
            {
                Console.WriteLine("Leap Year");
            }
            else
            {
                Console.WriteLine("Not Leap Year");
            }
        }
    }
}
