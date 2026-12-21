using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp2
{
    internal class VehicleManagement
    {
       
      
            public string RegistrationNumber { get; set; }
            public string Brand { get; set; }
            public string Model { get; set; }
            public int Speed { get; set; }

      
            public VehicleManagement(string registrationNumber, string brand, string model)
            {
                RegistrationNumber = registrationNumber;
                Brand = brand;
                Model = model;
                Speed = 0;
            }

            public void Accelerate(int value)
            {
                if (value > 0)
                {
                    Speed += value;
                    Console.WriteLine($"Accelerated by {value} km/h.");
                }
            }

       
            public void Brake(int value)
            {
                if (value > 0)
                {
                    Speed = Math.Max(0, Speed - value);
                    Console.WriteLine($"Braked by {value} km/h.");
                }
            }

            public void DisplayDetails()
            {
                Console.WriteLine("\n--- Vehicle Details ---");
                Console.WriteLine($"Registration Number: {RegistrationNumber}");
                Console.WriteLine($"Brand: {Brand}");
                Console.WriteLine($"Model: {Model}");
                Console.WriteLine($"Current Speed: {Speed} km/h");
            
        }
    }
}
