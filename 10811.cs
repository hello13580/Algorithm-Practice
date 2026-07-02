using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _10811
{
    class Program
    {
        static void Main(string[] args)
        {
            int n; //바구니 개수
            int m; //바구니 뒤집는 세트 횟수
            int i, j;//뒤집을 바구니 범위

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
                int index = j-1;
                int index2 = 0;
                int[] temp = new int[j - i + 1];
                for (int c = 0; c < j - i + 1; c++)
                {
                    temp[c] = basket[index];
                    index--;


                
                
                }
                for (int z = i - 1; z < j; z++)
                {
                    basket[z] = temp[index2];
                    index2++;
                
                }





            }

            for (int v = 0; v < n; v++)
            {
                Console.Write("{0} ", basket[v]);


            }
        }
    }
}
