using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp3
{
    internal class Exercise4
    {
    }
    


class Vehicle
    {
        public string VehicleNumber;
        public string Brand;
        public string Model;

        public Vehicle(string vehicleNumber, string brand, string model)
        {
            VehicleNumber = vehicleNumber;
            Brand = brand;
            Model = model;
        }

        public virtual void Start()
        {
            Console.WriteLine("Vehicle started");
        }
    }

    class Car : Vehicle
    {
        public int NumberOfDoors;

        public Car(string vehicleNumber, string brand, string model, int numberOfDoors)
            : base(vehicleNumber, brand, model)
        {
            NumberOfDoors = numberOfDoors;
        }

        public override void Start()
        {
            Console.WriteLine("Car engine started");
        }
    }

    class Bike : Vehicle
    {
        public int EngineCapacity;

        public Bike(string vehicleNumber, string brand, string model, int engineCapacity)
            : base(vehicleNumber, brand, model)
        {
            EngineCapacity = engineCapacity;
        }

        public override void Start()
        {
            Console.WriteLine("Bike engine started");
        }
    }

    class Bus : Vehicle
    {
        public int SeatingCapacity;

        public Bus(string vehicleNumber, string brand, string model, int seatingCapacity)
            : base(vehicleNumber, brand, model)
        {
            SeatingCapacity = seatingCapacity;
        }

        public override void Start()
        {
            Console.WriteLine("Bus engine started");
        }
    }

}
