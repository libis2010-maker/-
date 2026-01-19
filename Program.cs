using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
 
namespace ConsoleApp9
{
    internal class Program
    {
        static void Pp()
        {
            int[] numbers=new int[5];
            Console.WriteLine("enter "+numbers.Length+" numbers");
            for (int i = 0; i < numbers.Length; i++)
                numbers[i] =int.Parse(Console.ReadLine());

            Console.WriteLine("the numbers are:");
            for(int i=numbers.Length-1;i>=0;i--)
                Console.Write(numbers[i]+" ");

        }
        static int[] copyarr(int[] arr)
        {
            int[] newarry = new int[arr.Length];
            for (int i = 0; i < newarry.Length; i++)
            {
                newarry[i] = arr[i];
            }
            return newarry;

        }
        static void Main(string[] args)
        {
            int[] arr1 = { 1, 2, 3 };
            int[] arr2 =copyarr(arr1); 
        }
    }
}
