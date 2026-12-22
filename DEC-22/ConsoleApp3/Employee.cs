using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp3
{
    internal class Employee
    {

        public int Id;
        public string Name;

        public string Department;

        public decimal Salary;

        public Employee()
        {
            
        }

        public Employee(int id, string name, string department, decimal salary)
        {
            Id = id;
            Name = name;
            Department = department;
            Salary = salary;

            Console.WriteLine("Constructor Executed");
        }

        public void DisplayDetails()
        {
            Console.WriteLine(Id);
            Console.WriteLine(Name);
            Console.WriteLine(Department);
            Console.WriteLine(Salary);
        }
    }
}
