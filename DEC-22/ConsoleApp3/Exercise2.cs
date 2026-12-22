using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp3
{
    internal class Exercise2
    {
    }
    public class Inventory
    {
        public int ItemId;
        public string ItemName = "";

        private int _availableQuantity;

       
        public Inventory(int id, string name, int quantity)
        {
            ItemId = id;
            ItemName = name;

            if (quantity > 0)
            {
                _availableQuantity = quantity;
            }
            else
            {
                Console.WriteLine("Invalid initial quantity");
            }
        }

        public int AvailableQuantity
        {
            get { return _availableQuantity; }
        }

       
        public void AddStock(int quantity)
        {
            if (quantity > 0)
            {
                _availableQuantity += quantity;
            }
            else
            {
                Console.WriteLine("Provide valid quantity");
            }
        }

        
        public void RemoveStock(int quantity)
        {
            if (quantity <= 0)
            {
                Console.WriteLine("Provide valid quantity");
            }
            else if (quantity > _availableQuantity)
            {
                Console.WriteLine("Insufficient stock");
            }
            else
            {
                _availableQuantity -= quantity;
            }
        }

        public void DisplayStock()
        {
            Console.WriteLine("Item ID: " + ItemId);
            Console.WriteLine("Item Name: " + ItemName);
            Console.WriteLine("Available Quantity: " + AvailableQuantity);
        }
    }

}
