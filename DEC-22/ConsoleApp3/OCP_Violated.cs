using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp3
{
    internal class OCP_Violated
    {
    }
    class ReportService
    {
        public void Generate(string reportType)
        {
            if (reportType == "PDF")
            {
                Console.WriteLine("Generating PDF Content");
            }
            //for adding new functionality we need to change the code -- breaking ocp
            else if (reportType == "Excel")
            {
                Console.WriteLine("Generating Excel File");

            }
        }
    }
}
