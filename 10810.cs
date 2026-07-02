using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _10810
{
    class Program
    {
        static void Main(string[] args)
        {
            int n; //바구니 개수
            int m; //공 넣는 세트 횟수
            int i, j;//공 넣는 범위
            int k; //넣는 공의 숫자
            string[] input;


            input = Console.ReadLine().Split(' ');
            n = int.Parse(input[0]);
            m = int.Parse(input[1]);

            int[] basket = new int[n];

            for (int s = 0; s < m; s++)
            {
                string[] input2 = Console.ReadLine().Split(' ');
                i = int.Parse(input2[0]);
                j = int.Parse(input2[1]);
                k = int.Parse(input2[2]);

                for (int u = i - 1; u < j; u++)
                {
                    basket[u] = k;
                }
            }

            for (int d = 0; d < n; d++)
            {
                Console.Write("{0} ", basket[d]);
            
            
            }
            
        }
    }
}
