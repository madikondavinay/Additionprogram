using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Additionprogram
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                int a, b, sum;
                Console.WriteLine("Enter a number");
                a = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("Enter a number:");
                b = Convert.ToInt32(Console.ReadLine());
                sum = a + b;
                Console.WriteLine("sum of two numbers is:" + sum);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception occured" + ex.Message);

            }
        }
    }
}













