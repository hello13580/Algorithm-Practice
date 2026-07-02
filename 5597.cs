using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _5597
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] studentArr = new int[30];
            int[] result = new int[2];
            int resultIndex = 0;
            int min, max;

            int input = 0;
            for (int i = 0; i < 30; i++)
            {
                studentArr[i] = i+1;


            }
            

            for (int i = 0; i < 28; i++)
            {
                input = int.Parse(Console.ReadLine());
                for (int j = 0; j < 30; j++)
                {
                    if (studentArr[j] == input)
                        studentArr[j] = 0;


                }

            
            }

       

            for (int i = 0; i < 30; i++)
            {

                if (studentArr[i] != 0)
                {
                    result[resultIndex] = studentArr[i];
                    resultIndex++;
                
                
                }
                


            }

            if (result[0] > result[1])
            {
                max = result[0];
                min = result[1];
            }
            else
            {
                min = result[0];
                max = result[1];

            }
            
            Console.WriteLine(min);
            Console.WriteLine(max);


        }
    }
}
