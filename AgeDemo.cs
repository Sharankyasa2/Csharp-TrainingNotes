using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpDay2
{
    internal class AgeDemo
    {
        static void Main(string[] args)
        {
            int yob,mob,dob,age;
            Console.Write("Enter your Birth Year:");
            yob=Convert.ToInt16(Console.ReadLine());

            Console.Write("Enter your Birth month:");
            mob = Convert.ToInt16(Console.ReadLine());

            Console.Write("Enter your Birth date:");
            dob = Convert.ToInt16(Console.ReadLine());

            age =DateTime.Now.Year-yob;

            if(mob<= DateTime.Now.Month && dob < DateTime.Now.Day)
            {
                 Console.WriteLine("You are " + (age-1) + " years old");
            }
            else
            {
                if (age == 0)
                {
                    Console.WriteLine("You are born recently");
                }
                else
                {
                    Console.WriteLine("You are " + age + " years old");
                }
            }

            if (age < 18)
            {
                Console.WriteLine("You are a minor & not Eligible to vote");
            }
            else
            {
                Console.WriteLine("You are a major & Eligible to vote");
            }

            if (age >= 0 && age < 4)
            {
                Console.WriteLine("You are an Infant");
            }
            else if (age >= 4 && age < 13)
            {
                Console.WriteLine("You are a Child");
            }
            else if (age >= 13 && age < 20)
            {
                Console.WriteLine("You are a Teenager");
            }
            else if(age>= 20 && age < 36)
            {
                Console.WriteLine("You are an Adult");
            }
            else if( age >=36 && age < 59)
            {
                Console.WriteLine("You are Middle Aged");
            }
            else
            {
                Console.WriteLine("You are Old");
            }
        }
    }
}
