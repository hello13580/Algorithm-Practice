using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1546
{
    class Program
    {
        static void Main(string[] args)
        {
            int num;
            num = int.Parse(Console.ReadLine());
            float[] arr = new float[num];
            float[] arr2 = new float[num];
            
            float max = 0;
            float total = 0f;
           
            string[] arr3 = Console.ReadLine().Split(' ');
            for (int i = 0; i < num; i++)
            {
                arr[i] = float.Parse(arr3[i]);
                if (arr[i] > max)
                    max = arr[i];

            }

                
            
            

            for (int i = 0; i < num; i++)
            {
                arr2[i] = arr[i] / max*100f;
                total += arr2[i];
            }
            Console.WriteLine(total / (float)num);
        }
    }
}
