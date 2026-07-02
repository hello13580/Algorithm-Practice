using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _11720
{
    class Program
    {
        static void Main(string[] args)
        {
            int N = int.Parse(Console.ReadLine());
            string s = Console.ReadLine();
            
            int sum = 0;
           
            for (int i = 0; i < N; i++)
            {
                sum += int.Parse(s[i].ToString());
                //int temp = (int)char.GetNumericValue(s[i]);
                //sum += temp;
                
            }

            Console.WriteLine(sum);
        }
    }
}
