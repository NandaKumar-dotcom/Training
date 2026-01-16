using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Training
{
    internal class Prime
    {
        public static void Main(string[] args)
        {
            int num1;
            int check = 0;
            Console.WriteLine("Enter a Number");
            num1=Convert.ToInt32(Console.ReadLine());
            for(int i = 2; i <= num1 / 2; i++)
            {
                if (num1 % i == 0)
                {
                    check=1;
                }
            }
            if (check == 1)
            {
                Console.WriteLine("Number is NOT Prime");
            }
            else
            {
                Console.WriteLine("Number is Prime");
            }
        
        }
    }
}
