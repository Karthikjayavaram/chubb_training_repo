using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp3
{
    internal class Exercise1
    {

    }



public class Patient
    {
        public int PatientId;
        public string Name = "";
        public int _age;

        public int NumberOfDays { get; set; }
        public int ChargePerDay;

        public Patient()
        {
        }

        public Patient(int patientId, string name, int age,
                       int numberofdays, int chargeperday)
        {
            PatientId = patientId;
            Name = name;
            Age = age;  
            NumberOfDays = numberofdays;
            ChargePerDay = chargeperday;
        }

        public int Age
        {
            get { return _age; }
            set
            {
                if (value >= 0 && value <= 120)
                    _age = value;
                else
                    Console.WriteLine("provide valid age");
            }
        }

        public void CalculateBill()
        {
            DisplayDetails();
            Console.WriteLine(NumberOfDays * ChargePerDay);
        }

        public void DisplayDetails()
        {
            Console.WriteLine("Patient ID: " + PatientId);
            Console.WriteLine("Name: " + Name);
            Console.WriteLine("Age: " + Age);
            Console.WriteLine("Number of Days: " + NumberOfDays);
            Console.WriteLine("Charge Per Day: " + ChargePerDay);
          
        }
    }

}
