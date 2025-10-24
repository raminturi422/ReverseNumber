using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Schema;

namespace ReverseNumber
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a number");
            int num = Convert.ToInt32(Console.ReadLine());
            int r, sum = 0;
            while(num != 0)
            {
                r = num % 10;
                sum = (sum * 10) + r;
                num = num / 10;
            }
            Console.WriteLine("Reverse of number:" + sum);
        }
    }
}
