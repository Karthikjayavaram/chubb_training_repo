using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp3
{
    internal class Composition
    {
    }

    class Engine
    {
        public void start()
        {
            Console.WriteLine("Engine Started");
        }
    }

    class Cars
    {
        private Engine engine = new Engine();

        public void startCar()
        {
            engine.start();
            Console.WriteLine("Car Started");
        }
    }
}
