using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp2
{
    internal class Rectangle
    {
     
            public double Length { get; set; }
            public double Width { get; set; }

          
            public Rectangle(double length, double width)
            {
                Length = length;
                Width = width;
            }

        
            public double CalculateArea()
            {
                return Length * Width;
            }

            public double CalculatePerimeter()
            {
                return 2 * (Length + Width);
            }

         
            public void DisplayDetails()
            {
               
                Console.WriteLine($"Length: {Length}");
                Console.WriteLine($"Width: {Width}");
                Console.WriteLine($"Area: {CalculateArea()}");
                Console.WriteLine($"Perimeter: {CalculatePerimeter()}");
            }
        
    }
}
