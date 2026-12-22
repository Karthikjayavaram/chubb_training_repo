using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp3
{
    internal class OCP_Accepted
    {
    }
    interface IReport
    {
        void Generate();
    }

    class Pdfreport : IReport
    {
        public void Generate()
        {
            Console.WriteLine("Generating Pdf Report");
        }
    }

    class Csvreport : IReport
    {
        public void Generate()
        {
            Console.WriteLine("Generating CSV Report");
        }
    }
}
