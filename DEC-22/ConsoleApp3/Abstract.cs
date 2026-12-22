using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp3
{
    internal class Abstract
    {
    }

    abstract class Shape
    {
        public abstract double calculateArea();
        public abstract double  calculatePerimeter();
    }

    class Rectangle : Shape
    {
        public double Length;
        public double Width;

        public Rectangle(double length, double width)
        {
            Length = length;
            Width = width;
        }
        public override double calculateArea()
        {

            return Length * Width;
        }

        public override double calculatePerimeter()
        {
            return 2 * (Length + Width ) ;
        }
    }
}
