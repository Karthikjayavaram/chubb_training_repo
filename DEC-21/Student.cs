using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp2
{
    internal class Student
    {

        public int StudentId { get; set; }
        public string Name { get; set; }
        public int Marks1 { get; set; }
        public int Marks2 { get; set; }
        public int Marks3 { get; set; }

      
        public Student(int studentId, string name, int marks1, int marks2, int marks3)
        {
            StudentId = studentId;
            Name = name;
            Marks1 = marks1;
            Marks2 = marks2;
            Marks3 = marks3;
        }

    
        public int CalculateTotal()
        {
            return Marks1 + Marks2 + Marks3;
        }

     
        public double CalculateAverage()
        {
            return CalculateTotal() / 3.0;
        }


        public void DisplayDetails()
        {
           
            Console.WriteLine($"Student ID: {StudentId}");
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Marks 1: {Marks1}");
            Console.WriteLine($"Marks 2: {Marks2}");
            Console.WriteLine($"Marks 3: {Marks3}");
            Console.WriteLine($"Total: {CalculateTotal()}");
            Console.WriteLine($"Average: {CalculateAverage():F2}");
        }

    }
}



