import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { NotificationSystem } from './notification-system/notification-system';
import { BehaviorSubject } from 'rxjs';
import { Behaviour } from './behaviour/behaviour';
import { ShoppingCart } from './shopping-cart/shopping-cart';

@Component({
  imports: [RouterOutlet, NotificationSystem,Behaviour,ShoppingCart],
  selector: 'app-root',
  styleUrls: ['./app.css'],
  templateUrl: './app.html',
})
export class App {
  protected readonly title = signal('observable');
}
