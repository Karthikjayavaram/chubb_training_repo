using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp3
{
    internal class Manager : Employee
    {
        public int TeamSize { get; set; } = 0;

        public void ManageTeam()
        {
            Console.WriteLine($"{Name} manages {TeamSize} employees");
        }
    }
}
