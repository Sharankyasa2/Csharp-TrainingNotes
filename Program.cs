using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpDay2
{
    internal class Program
    {
        static void Main(string[] ags)
        {
            //if statement
            /*            if (condition)
                        {
                            statement
                        }*/

            //if else
            /*            int num = 6;
                        if (num % 2 == 0)
                        {
                            Console.WriteLine("Even");
                        }
                        else
                        {
                            Console.WriteLine("Odd");
                        }*/

            //if else if - if we have 3 or more choices
            /*            int marks = 82;
                        if (marks > 95)
                        {
                            Console.WriteLine("O");
                        }
                        else if (marks > 90)
                        {
                            Console.WriteLine("A+");
                        }
                        else if(marks > 80)
                        {
                            Console.WriteLine("A");
                        }
                        else if(marks > 70)
                        {
                            Console.WriteLine("B+");
                        }
                        else if (marks > 60)
                        {
                            Console.WriteLine("B");
                        }
                        else if (marks > 50)
                        {
                            Console.WriteLine("C+");
                        }
                        else if (marks >= 35)
                        {
                            Console.WriteLine("C");
                        }
                        else
                        {
                            Console.WriteLine("F");
                        }*/


            //Switch Statement
            //we cannot use continue in swith directly unless the switch is inside the loop
            //continue always applies to loops not to switch
            /*            for(int i = 0; i < 5; i++)
                        {
                            switch (i)
                            {
                                case 2:
                                Console.WriteLine("skip 2");
                                continue;

                                case 4:
                                    Console.WriteLine("skip 4");
                                    continue;

                                default: Console.Write("value :");
                                    break;
                            }
                            Console.WriteLine(i);*/

            //Nullable types in C#
            /*            In C#, nullable types allow you to assign null to value types(like int,bool,dateTime)
                        which ormally cannot hold null
                        By default:
                        int x = null;//it's error
                        to represent missing data/ Optional values we use null
                        two ways to declare nullable values:
                        1.Using ?
                        2.Using Nullable < T >
                        ex:
                        int? age = null;
                        Nullable<int> age = null;*/

            //properties and methods:
            /*            HasValue  //Returns true if value exists
                        value //Gets the catual value
                        GetValueOrDefault()  //returns the value or default(ex:0 for int)*/

            /*           int? age = null;
                       if (age.HasValue)
                       {
                           Console.WriteLine(age.Value);
                       }
                       else
                       {
                           Console.WriteLine("age is not provided");
                       }
           */

            //int n = null;//non-nullable by default |
            //string a = null;//nullable by default  | 
            //int ? n=null;? to make nullable <------

            //While Loop
            /*            while loop in C# is used to repeatedly ewxecute a block of code as long as condition is true
                        ex:
                        while (true)
                        {
                        }*/
            //used when we don't know the no of iterations

            //Reverse a num using while
            /*            int a = 49;
                        while (a != 0)
                        {
                            Console.Write(a%10);
                            a /= 10;
                        }*/

            //do while loop
            /*            similar to while loop but runs atleast once independent of the condition
             *            as condition checks at last of block
                        do { } while (true);*/
            //int i = 1;
            /*            while(i > 20)//prints nothing as condition fails in first step
                        {
                            Console.WriteLine(i);
                            i++;
                        }*/
            /*
                        do//prints 1 before checking condition
                        {
                            Console.WriteLine(i);
                            i++;
                        } while (i > 20);*/

            //Arrays :
            /* Arrays in C# are used to store multiple values of same data type in a single variable
             1.Declaration of an Array
             int[] numbers;
             2.Initialization of an Array(With Size)
             int[] numbers = new int[5];

             Types of Array
             int[,] num = new int[2, 3];//2-dimensional arrays
             int[,,] num = new int[2, 3, 4];//3-dimensional array

             initializing with values
             int[] numbers = { 10, 20, 30, 40 };

             accessing array elements -using index
             Console.WriteLine(numbers[0]);

             properties of array
             Length->total no of elements
             Array.Sort()->sorts array in ascending order
             Array.Reverse()->reverses array

             Array copy->copying reference*/

            int[] numbers = {1,3,4,5,2};

            for(int i=0; i<numbers.Length; i++)
            {
                Console.WriteLine(numbers[i]);
            }


            //Foreach
/*            used to iterate overan array or a collection of C#
            syntax: -
            foreach (string s in ags)
            {

            }*/


        }
    }
}
