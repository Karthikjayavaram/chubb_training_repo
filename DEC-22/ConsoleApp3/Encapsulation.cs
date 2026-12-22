using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp3
{
    internal class Encapsulation
    {
        private int availableBooks = 0;

        public int AvailableBooks { get { return availableBooks; } }

        public void AddBooks(int quantity)
        {
            if (quantity > 0)
            {
                availableBooks += quantity;
            }
            else
            {
                Console.WriteLine("Negative quantity cant be added");
            }
        }

        public void BorrowBooks(int quantity)
        {
            if (quantity > 0 && quantity <= availableBooks) { 
                   availableBooks-= quantity;
            }
            else
            {
                Console.WriteLine("Cant borrow books");
            }
        }


    }
}
