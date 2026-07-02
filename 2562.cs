using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2562
{
    class Program
    {
        static void Main(string[] args)
        {
            
            int[] arr = new int[9];
            for (int i = 0; i < 9; i++)
            {
                arr[i] = int.Parse(Console.ReadLine());
            
            
            }
            int max = arr[0];
            
            for (int i = 0; i < 9; i++)
            {
                if (arr[i] > max)
                    max = arr[i];
            
            
            
            }
            //Console.WriteLine();
            for (int i = 0; i < 9; i++)
            {
                if (arr[i] == max)
                {
                    Console.WriteLine(max);
                    Console.WriteLine(i+1);
                }

            }
        }
    }
}
