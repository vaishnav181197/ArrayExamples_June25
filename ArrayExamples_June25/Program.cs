using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArrayExamples_June25
{
    class Program
    {
        static void Main(string[] args)
        {

            //int[] a = new int[5];
            //int[] b = { 1, 2, 3, 56, 109 };
            ////Console.WriteLine(b.Length);
            ////Console.WriteLine(a.Length);
            ////Console.WriteLine(b[2]);
            ////Console.WriteLine(b);
            //b[2] = 1000;
            //for(int i = 0; i <= 4; i++)
            //{
            //    Console.WriteLine(b[i]);
            //}

            //WAP for creating a numerical array with given length
            //Console.Write("Enter array length:");
            //int length = Convert.ToInt32(Console.ReadLine());
            //int[] arr = new int[length];
            //Console.WriteLine("Enter Array Elements:");
            //for(int i = 0; i < length; i++)
            //{
            //    arr[i] = Convert.ToInt32(Console.ReadLine());
            //}
            //Console.WriteLine("The Array is:");
            //int sum = 0;
            //for(int i = 0; i < length; i++)
            //{
            //    Console.WriteLine(arr[i]);
            //    sum += arr[i];
            //}
            //int ab = 109;
            ////WAP to find sum of every elements in the created array
            //Console.WriteLine("Sum of array elements:{0},{1}", sum,ab);
            ////WAP to check if a given value exist in the created array
            //Console.Write("Enter value for checking:");
            //int val = Convert.ToInt32(Console.ReadLine());
            //int flag = 0;
            //int pos = 0;
            //for(int i = 0; i < length; i++)
            //{
            //    if (arr[i] == val)
            //    {
            //        flag++;
            //        pos = i;
            //    }
            //}
            //if (flag == 0)
            //{
            //    Console.WriteLine("Given value doesnt exist in the array");
            //}
            //else
            //{
            //    Console.WriteLine("The given Value placed on {0}th index position", pos);
            //}

            //WAP to sort numerical array

            //2 11 32 15 67 108 90

            int[] arr = { 2, 108, 15, 32, 67, 90 };
            Console.WriteLine("The Array before sorting:");
            for(int i = 0; i < arr.Length; i++)
            {
                Console.WriteLine(arr[i]);
            }
            Console.WriteLine("Array After Sorting:");

            for(int i = 0; i < arr.Length; i++)
            {
                for(int j = i; j < arr.Length; j++)
                {
                    if (arr[i] > arr[j])
                    {
                        int t = arr[i];
                        arr[i] = arr[j];
                        arr[j] = t;
                    }
                }
            }

            for(int i = 0; i < arr.Length; i++)
            {
                Console.WriteLine(arr[i]);
            }


            Console.ReadKey();
        }
    }
}
