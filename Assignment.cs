using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpDay2
{
    internal class Assignment
    {
        static void Main(string[] args)
        {
            //1.Accept n array elements and print sum of all elements in array
/*            Console.WriteLine("Enter no of elements in array");
            int n = Convert.ToInt32(Console.ReadLine());
            int[] arr= new int[n];
            Console.WriteLine("Enter "+n+" array elements one by one:");
            for(int i = 0; i < n; i++)
            {
                arr[i]= Convert.ToInt32(Console.ReadLine());
            }
            int sum = 0;
            for(int i = 0;i < n; i++)
            {
                sum+= arr[i];
            }
            Console.WriteLine("sum="+sum);

            //2.print max element
            int max = arr[0];
            for (int i = 0; i < n; i++)
            {
                if( arr[i] > max)
                {
                    max= arr[i];
                }
            }
            Console.WriteLine("max:"+max);

            //3.copy elements ito another array
            //in C# array copy means reference is copied in other same type array variable
            int[] arr_copy = arr;

            //4.search and display a given element with index in array
            int item;
            int ind = -1;
            Console.WriteLine("Enter the element to find:");
            item= Convert.ToInt32(Console.ReadLine());
            
            for(int i = 0; i < n; i++)
            {
                if (arr[i] == item)
                {
                    ind = i;
                    break;
                }
            }
            if(ind != -1)
            {
                Console.WriteLine("Number founder at index "+ind);
            }
            else
            {
                Console.WriteLine("Number not found in Array");
            }

            //5.two d array initialize and print
            int[,] twoDArray = new int[2, 3];
            Console.WriteLine("enter 2-D array elements");
            for (int i = 0; i < twoDArray.GetLength(0); i++)
            {
                for (int j = 0; j < twoDArray.GetLength(1); j++)
                {
                    twoDArray[i, j] = Convert.ToInt32(Console.ReadLine());
                }

            }

            for (int i = 0; i < twoDArray.GetLength(0); i++)
            {
                for (int j = 0; j < twoDArray.GetLength(1); j++)
                {
                    Console.Write(twoDArray[i,j]+" ");
                }
                Console.WriteLine();
            }

            //6.matrix additon
            int[,] matrix1= { { 2, 4 }, { 3, 5 }, { 6, 7 } };
            int[,] matrix2 = { { 5, 6 }, { 7, 4 }, { 6, 8 } };
            int[,] matrix_add = new int[2, 3];
            for (int i = 0; i < matrix1.GetLength(0); i++)
            {
                for (int j = 0; j < matrix1.GetLength(1); j++)
                {
                    matrix_add[i, j] = matrix1[i, j] + matrix2[i, j];
                }
            }
            for (int i = 0; i < matrix_add.GetLength(0); i++)
            {
                for (int j = 0; j < matrix_add.GetLength(1); j++)
                {
                    Console.Write(matrix_add+" ");
                }
                Console.WriteLine();
            }

            //7.matrix multiplication
            int[,] mat1 = { { 5, 6, 7 }, { 4, 6, 8 } };
            int[,] mat2 = { { 2, 4 }, { 3, 5 }, { 6, 7 } };
            int[,] mat_pro = new int[2, 2];
            for(int i=0; i<mat1.GetLength(0); i++ )
            {
                for(int j=0; j < mat2.GetLength(0); j++)
                {
                    for(int k=0; k<mat1.GetLength(1); k++)
                    {
                        mat_pro[i, j] += mat1[i, k] * mat2[k, j];
                    }
                }
            }
            for (int i = 0; i < mat1.GetLength(0); i++)
            {
                for (int j = 0; j < mat2.GetLength(1); j++)
                {
                    Console.Write(mat_pro[i,j]);
                }
                Console.WriteLine();
            }

            //8.transpose of the matrix
            int[,] matrix = { { 5, 6, 7 }, { 4, 6, 8 } };
            int[,] tmatrix=new int[matrix.GetLength(0),matrix.getLength(1)];
            for(int i = 0; i < matrix.GetLength(0); i++)
            {
                for(int j = 0; j < matrix.GetLength(1); j++)
                {
                    tmatrix[j,i] = matrix[i,j];
                }
            }*/

            //9.ipl score board
            int[,] team1 = new int[20, 6];
            int[,] team2 = new int[20, 6];
            int team1total=0, team2total=0;
            int team1wkts=0, team2wkts=0;

            Console.WriteLine("Enter runs for team1");
            for (int j = 0; j < 20; j++)
            {
                Console.WriteLine("Enter runs for over " + (j + 1));
                for (int k = 0; k < 6; k++)
                {
                    int run = Convert.ToInt32(Console.ReadLine());
                    team1[j, k] = run;
                    if (run != 8)
                    {
                        team1total += run;
                    }
                    else
                    {
                        team1wkts++;
                    }
                    if (team1wkts == 10)
                    {
                        Console.WriteLine("team 1 all out");
                        break;
                    }
                }
                if (team1wkts == 10)
                {
                    break;
                }
            }

            Console.WriteLine("Now team2 will bat");

            Console.WriteLine("Enter runs for team2");
            for (int j = 0; j < 20; j++)
            {
                Console.WriteLine("Enter runs for over " + (j + 1));
                for (int k = 0; k < 6; k++)
                {
                    int run = Convert.ToInt32(Console.ReadLine());
                    team2[j,k] = run;
                    if (run != 8)
                    {
                        team1total += run;
                    }
                    else if (run == 8)
                    {
                        team2wkts++;
                    }
                    if(team2wkts == 10)
                    {
                        break;
                    }
                    if (team2total > team1total)
                    {
                        break;
                    }
                }
                if( team1wkts == 10)
                {
                    Console.WriteLine("team 1 All out");
                    break;
                }
                else if(team2total > team1total)
                {
                    break;
                }
            }
            if (team1total == team2total)
            {
                Console.WriteLine("Draw match");
            }
            else if(team1total < team2total)
            {
                Console.WriteLine("Team1 wins");
            }
            else if (team1total > team2total)
            {
                Console.WriteLine("Team2 wins");
            }
        }
    }
}
