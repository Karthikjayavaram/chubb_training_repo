using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp4
{
    internal class Exercise3
    {

    }

    public class Ticket
    {
        public int TicketId { get; set; }
        public string Description { get; set; }
        public string Status { get; set; }

        public Ticket(int ticketId, string description, string status)
        {
            TicketId = ticketId;
            Description = description;
            Status = status;
        }
    }
}
