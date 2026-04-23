using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpDay2
{
    internal class MarriageEligibility
    {
        static void Main(string[] args)
        {
            int age;
            string gender;
            Console.WriteLine("Enter your age:");
            age=Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter your gender:");
            gender=Console.ReadLine();

            if((age > 18 && gender.ToLower().Equals("female")) 
                || (age > 21 && gender.ToLower().Equals("male")))
            {
                Console.WriteLine("Eligible");
            }
            else
            {
                Console.WriteLine("Not Eligible");
            }
        }
    }
}
