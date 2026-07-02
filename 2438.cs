using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2438
{
    class Program
    {
        static void Main(string[] args)
        {
            int Snum;
            Snum = int.Parse(Console.ReadLine());
            for (int i = 0; i < Snum; i++)
            {
                for (int j = 0; j <= i; j++)
                {
                    Console.Write("*");
                
                }
                Console.WriteLine();

            
            }
        }
    }
}
