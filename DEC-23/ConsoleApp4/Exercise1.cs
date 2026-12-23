using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp4
{
    internal class Exercise1
    {
    }

    class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";

        public float Price { get; set; }

        public int Quantity { get; set; } 

        public Product(int id,string name,float price,int quantity)
        {
            Id = id;
            Name = name;
            Price = price;
            Quantity = quantity;
        }


    }
}
