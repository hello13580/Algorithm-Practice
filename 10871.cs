using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _10871
{
    class Program
    {
        static void Main(string[] args)
        {
            int N, X;
            
            string[] str = Console.ReadLine().Split(' ');
            N = int.Parse(str[0]);
            X = int.Parse(str[1]);


            int[] A = new int[N];
            string[] str2 = Console.ReadLine().Split(' ');
            for (int i = 0; i < N; i++)
            {

                A[i] = int.Parse(str2[i]);
                   


            }

            for (int i = 0; i<A.Length; i++)
            {
                if(A[i]<X)
                //Console.Write("{0} ",A[i]);
                Console.Write("{0} ",A[i]);

            }
            
        }
    }
}
