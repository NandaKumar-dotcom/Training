using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Training
{
    internal class Palindrome
    {
        public static void Main(string[] args)
        {
            int a = 121;
            int temp=a;
            int rev = 0;
            while (temp > 0)
            {
                int dig = temp % 10;
                rev = rev * 10 + dig;
                temp = temp / 10;
            }
            if (rev == a)
            {
                Console.WriteLine("Palindrome");
            }
            else
            {
                Console.WriteLine("Not Palindrome");
            }
        }
    }
}
