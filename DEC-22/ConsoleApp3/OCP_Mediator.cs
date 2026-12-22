using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp3
{
    internal class OCP_Mediator
    {
    }

    class Runnable
    {
        public void generate(IReport obj)
        {
            obj.Generate();
        }
    }
}
