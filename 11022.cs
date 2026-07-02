using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _11021
{
    class Program
    {
        static void Main(string[] args)
        {
            int T;
            string[] input;
            string[] result = new string[1000];
            string A, B;

            int index = 0;
            int index2 = 0;
            T = int.Parse(Console.ReadLine());

            for (int i = 1; i <= T; i++)
            {
                input = Console.ReadLine().Split(' ');
                A = input[0];
                B = input[1];
                result[index] = A;
                index++;
                result[index] = B;
                index++;
               
            }
            for (int j = 1; j <= T; j++)
            {
                Console.WriteLine("Case #{0}: {1} + {2} = {3}", j, int.Parse(result[index2]), int.Parse(result[index2 + 1]), int.Parse(result[index2]) + int.Parse(result[index2 + 1]));
                index2 += 2;

            }
        }
    }
}