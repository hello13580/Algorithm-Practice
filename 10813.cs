using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _10813
{
    class Program
    {
        static void Main(string[] args)
        {
            int n; //바구니 개수
            int m; //공 바꾸는 세트 횟수
            int i, j;//서로 바꿀 바구니 위치
            
            string[] input;


            input = Console.ReadLine().Split(' ');
            n = int.Parse(input[0]);
            m = int.Parse(input[1]);

            int[] basket = new int[n];

            for (int s = 0; s < n; s++)
            {
                basket[s] = s + 1;
            }

           

            for (int k = 0; k < m; k++)
            {
                input = Console.ReadLine().Split(' ');
                i = int.Parse(input[0]);
                j = int.Parse(input[1]);
                
                    int temp = basket[i - 1];
                    basket[i - 1] = basket[j - 1];
                    basket[j - 1] = temp;


                


            }

            for (int v = 0; v < n; v++)
            {
                Console.Write("{0} ", basket[v]);
            
            
            }
        }
    }
}
