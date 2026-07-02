using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _10807
{
    class Program
    {
        static void Main(string[] args)
        {
            int totalNum;
            int v;
            string[] str;
            int[] arr = new int[100];
            int totalV= 0;

            totalNum = int.Parse(Console.ReadLine());
            str = Console.ReadLine().Split(' ');
            v = int.Parse(Console.ReadLine());

            for (int i = 0; i < totalNum; i++)
                arr[i] = int.Parse(str[i]);

            for (int i = 0; i < totalNum; i++)
            {
                if (arr[i] == v)
                    totalV++;

            
            
            }
            Console.WriteLine(totalV);

         }
    }
}
