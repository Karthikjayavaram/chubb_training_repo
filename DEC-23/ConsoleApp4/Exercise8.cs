using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp4
{
    internal class Exercise8
    {
    }

    class TemeperatureSensor
    {
        public float Temperature { get; set; }

        public event Action TemperatureExceeded ;

        public void UpdateTemperature(float temp)
        {
            Temperature = temp;

            Console.WriteLine("Temperature: " + Temperature);

            if (Temperature > 40)
            {
                TemperatureExceeded?.Invoke();
            }

        }
    }
}
