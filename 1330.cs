using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1330
{
    class Program
    {
        static void Main(string[] args)
        {
            string[] str;
            int A, B;
            str = Console.ReadLine().Split(' ');
            A = int.Parse(str[0]);
            B = int.Parse(str[1]);
            if ((A >= -10000 && A <= 10000) && (B >= -10000 && B <= 10000))
            {
                if (A == B)
                    Console.WriteLine("==");
                else if (A > B)
                    Console.WriteLine(">");
                else if (A < B)
                    Console.WriteLine("<");


            }

        }
    }
}
