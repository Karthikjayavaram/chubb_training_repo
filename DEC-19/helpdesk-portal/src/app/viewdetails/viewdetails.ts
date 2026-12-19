import { Component, inject } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { TicketService } from '../ticket-service';
import { Auth } from '../auth';


@Component({
  imports: [RouterLink],
  selector: 'app-viewdetails',
  styleUrl: './viewdetails.css',
  templateUrl: './viewdetails.html',
})
export class Viewdetails {
   
    route = inject(ActivatedRoute);
    ticketId = this.route.snapshot.paramMap.get('id');
    ticketService = inject(TicketService);
    ticket = this.ticketService.getTicketById(Number(this.ticketId));

    auth = inject(Auth);

    isAdmin = this.auth.role() === 'admin';

   changeStatus() {
  console.log('Before update:', this.ticketService.getTickets());

  if (this.isAdmin && this.ticket) {
    this.ticketService.updateTicketStatus(this.ticket.id, 'resolved');

    console.log('After update:', this.ticketService.getTickets());
  }
}
}
