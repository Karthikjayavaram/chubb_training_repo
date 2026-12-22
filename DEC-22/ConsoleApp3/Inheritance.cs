using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp3
{
    internal class Inheritance : Employee3
    {
        public Inheritance(string name) : base(name)
        {
            Console.WriteLine("Developer Constructor");
        }
    }
}
