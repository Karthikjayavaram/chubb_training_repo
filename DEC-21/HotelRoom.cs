using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp2
{
    internal class HotelRoom
    {
        public int RoomNumber { get; set; }
        public string RoomType { get; set; }
        public int PricePerNight { get; set; }

        public Boolean IsOccupied {  get; set; }

        public HotelRoom(int roomNumber, string roomType, int pricePerNight)
        {
            RoomNumber = roomNumber;
            RoomType = roomType;
            PricePerNight = pricePerNight;
            IsOccupied = false;
            
        }

        public void checkIn()
        {
            if (!IsOccupied)
            {
                this.IsOccupied = true;
                Console.WriteLine("Checkin Successfully");
            }
            else
            {
                Console.WriteLine("Already Occupied");
            }

            this.DisplayDetails();
        }

        public void checkOut()
        {
            if (this.IsOccupied)
            {
                this.IsOccupied = false;
                Console.WriteLine("checked out successfully");
            }
            else
            {
                Console.WriteLine("Not checked in");
            }

            
        }

        public int calculateBill(int nights)
        {
            this.DisplayDetails();
            return nights * this.PricePerNight;
       
        }

        public void DisplayDetails()
        {
            Console.WriteLine($"Room No : {this.RoomNumber}");
            Console.WriteLine($"Room Type : {this.RoomType}");
            Console.WriteLine($"Price Per Night : {this.PricePerNight}");
            Console.WriteLine($"Room Occupied : {this.IsOccupied}");

        }
    }
}
