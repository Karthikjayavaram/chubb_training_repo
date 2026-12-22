using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp3
{
    internal class DynamicPolymorphism
    {

    }

    class  Employee4
    {
        public virtual void work()
        {
            Console.WriteLine("Employee is Working");
        }
    }

    class Developer4 : Employee4
    {
        public override void work() {
            Console.WriteLine("Developer is Working");
        }

    }
}
