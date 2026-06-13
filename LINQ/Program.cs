using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQ
{
    internal class program
    {
        static void Main(string[] args)
        {
            int[] numbers = { 1, 2, 3, 4, 5, 6 };
            var evennumbers = from n in numbers where n % 2 == 0 select n;
            foreach (var n in evennumbers)
            {
                Console.WriteLine("Even Numbers are:" + n);
            }
        }
    }
}