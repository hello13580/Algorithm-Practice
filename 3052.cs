using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _3052
{
    class Program
    {
        static void Main(string[] args)
        {
            
            int[] arr = new int[10];
            int result = 10;
            for (int i = 0; i < 10; i++)
            {
                arr[i] = int.Parse(Console.ReadLine())%42;
            
            
            }

            for (int i = 0; i < 9; i++)
            {
                int k = i+1;
                for (int j = k ; j < 10; j++)
                {
                    if (arr[i] == arr[j])
                    {
                        if (arr[j] != -1)
                        {
                            result--;
                            arr[j] = -1;
                        }
                    
                    }
                    
                            
                
                
                }


            }
            Console.WriteLine(result);

        }
    }
}
