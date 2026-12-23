using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp4
{
    internal class Exercise2
    {
    }

    public class Employee
    {
        public int Id;
        public string Name = "";

        public string Designation = "";

        public Employee(int id,string name,string designation)
        {
            Id = id;
            Name = name;
            Designation = designation;
        }


    }
}
