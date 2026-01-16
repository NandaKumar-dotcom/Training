using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Training
{
    internal class Encapsulation
    {
        private string name;
        private int employeeid;
        private double salary;

        public Encapsulation(string name, int employeeid, double salary)
        {
            Name = name;
            Employeeid = employeeid;
            Salary = salary;
        }

        public string Name
        {
            get { return name; }
            set { name = value; }
        }
        public int Employeeid
        {
            get { return employeeid; }
            set { employeeid = value; }
        }
        public double Salary
        {
            get { return salary; }
            set {
                if (value > 0)
                    salary = value;
                else
                    Console.WriteLine("Invalid Salary");
                
                    }
        }

        public void Display()
        {
            Console.WriteLine("Name : " +Name);
            Console.WriteLine("Employee_ID : "+Employeeid);
            Console.WriteLine("Salary : " +Salary);

        }
    }
}