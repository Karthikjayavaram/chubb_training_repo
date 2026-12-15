import { Component } from '@angular/core';
import {Subscription } from 'rxjs';
import { Subject } from 'rxjs/internal/Subject';

@Component({
  imports: [],
  selector: 'app-shopping-cart',
  styleUrl: './shopping-cart.css',
  templateUrl: './shopping-cart.html',
})
export class ShoppingCart {

    

     subject = new Subject<number>();
     count = 0;
    
      user1?: Subscription;
      user2?: Subscription;
    
      subscribeUser1() {
    
        this.user1?.unsubscribe();
    
        this.user1 = this.subject.subscribe(message => {
          console.log('User 1:', message);
         
        });
    
      }
    
      subscribeUser2() {
    
        this.user2?.unsubscribe();
    
        this.user2 = this.subject.subscribe(message => {
          console.log('User 2:', message);
     
        });
    
      }

      updatedCartUser(){
          this.count++;
          this.sendNotification();
      }

      removeCartUser(){
        if (this.count > 0) {
          this.count--;
          this.sendNotification();
        }
      }
     
    
      sendNotification() {
    
        this.subject.next(this.count);
    
      }
    
      unsubscribeUser1() {
    
        this.user1?.unsubscribe();
    
      }
    
      unsubscribeUser2() {
    
        this.user2?.unsubscribe();
    
      }
    
      ngOnDestroy() {
    
        this.user1?.unsubscribe();
        this.user2?.unsubscribe();
        this.subject.complete();
    
      }
}

