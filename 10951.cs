using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _10951
{
    class Program
    {

        static void Main(string[] args)
        {
            string[] input;
            int[] result = new int[100];
            int A, B;
            int index = 0;

            while (true)
            {
                string line = Console.ReadLine();

                
                if (string.IsNullOrEmpty(line))
                    break;

                input = line.Split(' ');

                if (input.Length >= 2)
                {
                    A = int.Parse(input[0]);
                    B = int.Parse(input[1]);
                    result[index] = A + B;
                    index++;
                }
                else
               {
                    Console.WriteLine("Invalid input format. Please enter two integers separated by a space.");
               }
            }

            for (int i = 0; i < index; i++)
            {
                Console.WriteLine(result[i]);
            }
        }
    }
}
