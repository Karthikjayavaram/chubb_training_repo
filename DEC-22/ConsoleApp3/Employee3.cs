using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp3
{
    internal class Employee3
    {
        public string Name { get; set; }

        public Employee3(string name)
        {
            Name = name;

            Console.WriteLine("Employee Cosntructor" + Name);
        }

        
    }
}
