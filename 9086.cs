using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _9086
{
    class Program
    {
        static void Main(string[] args)
        {
            int T = int.Parse(Console.ReadLine());
            string[] str = new string[100];
            string s;
            for (int i = 0; i < T; i++)
            {
                str[i] = Console.ReadLine();
            }

            for (int k = 0; k < T; k++)
            {
                s = str[k];
                char front = s[0];
                char rear = s[s.Length - 1];

                Console.WriteLine("{0}{1}", front, rear);
            }

        }
    }
}
