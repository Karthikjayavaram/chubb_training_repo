import { ResolveFn } from '@angular/router';
import { delay } from 'rxjs/internal/operators/delay';
import { of } from 'rxjs';
import { TicketService } from './ticket-service';
import { inject } from '@angular/core';

export const ticketResolver: ResolveFn<{ tickets: any[] }> = (route, state) => {
   const tickets = inject(TicketService);
  return of({
    tickets: tickets.getTickets()
  }).pipe(delay(3000));
};
