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
               // if ((int.Parse(A) > 0) && (int.Parse(B) < 10))
               // {
                    result[index] = A;
                    index++;
                    result[index] = B;
                    index++;
                //}
              /* else
                {
                    result[index] = "0";
                    index++;
                    result[index] = "0";
                    index++;
                }*/





            }
            for (int j = 1; j <= T; j++)
            {
                Console.Write("Case #{0}: ", j);
                int rep = int.Parse(result[index2]) + int.Parse(result[index2 + 1]);
                Console.WriteLine("{0}", rep);
                index2 += 2;

            }
        }
    }
}
