using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp3
{
    internal class Employee2
    {
        private decimal salary;

        public decimal Salary
        {
            get
            {
                return salary;
            }
            set
            {
                if (value >=0)
                {
                    salary = value;
                }
                else
                {
                    Console.WriteLine("Invalid Salary");
                }
            }
        }
    }
}
