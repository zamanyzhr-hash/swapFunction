using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace function_swap
{
    class Program
    {
        public static void swap(int a, int b)
        {
            a = a + b;
            b = a - b;
            a = a - b;
            
            Console.WriteLine("number1:" +a );
            Console.WriteLine("number2:" + b);
        }
        static void Main(string[] args)
        {
            Console.WriteLine("enter number1:");
            int a = int.Parse(Console.ReadLine());
            Console.WriteLine("enter number2:");
            int b = int.Parse(Console.ReadLine());
            swap(a, b);

            Console.ReadKey();

        }
    }
}
