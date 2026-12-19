import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class TicketService {
     tickets = [
        {
            id : 101 ,
            issue : 'Sample issue',
            department : 'it',
            priority : 'high',
            status : 'open'
        },
        {
            id : 102 ,
            issue : 'Another issue',
            department : 'hr',
            priority : 'medium',
            status : 'resolved'
        },
        {
            id : 103 ,
            issue : 'Third issue',
            department : 'finance',
            priority : 'low',
            status : 'open'
        },
        {
            id : 104 ,
            issue : 'Fourth issue',
            department : 'it',
            priority : 'high',
            status : 'open'
        },
        {
            id : 105 ,
            issue : 'Fifth issue',
            department : 'marketing',
            priority : 'medium',
            status : 'open'
        },
        {
            id : 106 ,
            issue : 'Sixth issue',
            department : 'sales',
            priority : 'low',
            status : 'resolved'
        }
     ];
     updateTicketStatus(id: number, status: string) {
  const ticket = this.tickets.find(t => t.id === id);

  if (ticket) {
    ticket.status = status;
  }
}
     getTickets() {
         return this.tickets;
     }

     getPriorityTickets(priority: string) {
         return this.tickets.filter(ticket => ticket.priority === priority);
     }

     getTicketById(id: number) {
         return this.tickets.find(ticket => ticket.id === id);
     }
}
