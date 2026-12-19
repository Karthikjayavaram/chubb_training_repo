import { Component, signal, computed, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { TicketService } from '../ticket-service';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-tickets',
  standalone: true,
  imports: [FormsModule,RouterLink],
  templateUrl: './tickets.html'
})
export class Tickets {

  ticketService = inject(TicketService);

  

 
  selectedPriority = signal('all');

 
  filteredTickets = computed(() => {

    const priority = this.selectedPriority();

    if (priority === 'all') {
      return this.ticketService.tickets;
    }

    return this.ticketService.tickets.filter(
      ticket => ticket.priority === priority
    );

  });

}