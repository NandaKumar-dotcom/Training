using System;

namespace Training
{
    internal class Factorial
    {
        public void Fact()
        {
            int a;
            int fact = 1;
            Console.WriteLine("Enter a number");
            a=Convert.ToInt32(Console.ReadLine());
            for(int i = 1; i <= a; i++)
            {
                fact = fact * i;
            }
            Console.WriteLine(fact);
        }

        public static void Main(string[] args)
        {
            Factorial f = new Factorial();
            f.Fact();
            
        }
    }
}
