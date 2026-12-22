using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp3
{
    internal class SRP_Wrong
    {
    }
    class Employee9 
    {
        //Breaking SRP 
        public void CalculateSalary()
        {
            Console.WriteLine("Calculating...");
        }

        public void SaveToDatabse()
        {
            Console.WriteLine("Saving...");
        }
        public void SendEmail()
        {
            Console.WriteLine("Sending...");
        }
    }
}
