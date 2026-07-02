using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2439
{
    class Program
    {
        static void Main(string[] args)
        {
            int Snum;
           
            Snum = int.Parse(Console.ReadLine());
            for (int i = 1; i <= Snum; i++)
            {

                for (int j = 0; j < Snum-i; j++)
                {
                    Console.Write(" ");
                }
                for (int n = 0; n < i; n++)
                {
                    Console.Write("*");
                }

                Console.WriteLine();


            }
        }
    }
}
