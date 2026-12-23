using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp4
{
    internal class Class2
    {
    }
    class Products1
    {
        public int AvailableStock { get; set; } = 20;

        public void GetStock(int stock)
        {
            if (stock <= 0)
            {
                throw new ArgumentException("Negative or Zero stock isnot valid");
            }
            else if (stock > AvailableStock)
            {
                throw new InsufficientStockException("Out of stock");
            }
            else
            {
                AvailableStock -= stock;
                Console.WriteLine("stock updated successfully");
            }
        }

        class InsufficientStockException : Exception
        {
            public InsufficientStockException(string message) : base(message)
            {

            }
        }
    }
}
