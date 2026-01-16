using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Training
{
    internal class Program
    {
        
            int a, b, c;
            void Accept(){
                Console.WriteLine("ENTER FIRST NUMBER");
                a=Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("ENTER FIRST NUMBER");
                b = Convert.ToInt32(Console.ReadLine());
            }

            void Add() {
                c=a + b;
                Console.WriteLine(c);
            }
            void Sub()
            {
                c = a - b;
                Console.WriteLine(c);
            }
        static void Main(string[] args)
        {
            Program p = new Program();
            p.Accept();
            p.Add();
            p.Sub();
        }
        
    }
}
