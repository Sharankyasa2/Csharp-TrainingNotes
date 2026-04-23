using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpDay2
{
    internal class AddSalutation
    {
        static void Main(string[] args)
        {
            string name, gender;
            Console.WriteLine("Enter Your Name:");
            name = Console.ReadLine();
            Console.WriteLine("Enter your gender:");
            gender = Console.ReadLine().ToLower();

            switch (gender)
            {
                case "male":
                    Console.WriteLine("Hi Mr."+name);
                    break;

                case "female":
                    Console.WriteLine("Hi Mrs."+name);
                    break;

                default:
                    Console.WriteLine("Hi "+name);
                    break;
            }

        }
    }
}
