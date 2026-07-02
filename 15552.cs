using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _15552
{
    class Program
    {
        static void Main(string[] args)
        {
            int num = int.Parse(Console.ReadLine());
            string[] str;
            int[] a = new int[10000000];
            int[] b = new int[10000000];
            StringBuilder answer = new StringBuilder();
            for (int i = 0; i < num; i++)
            {
                
                str = Console.ReadLine().Split(' ');
                a[i] = int.Parse(str[0]);
                b[i] = int.Parse(str[1]);
                answer.AppendLine((a[i]+b[i]).ToString());
            }
            Console.WriteLine("{0}",answer);
        }
    }
}
