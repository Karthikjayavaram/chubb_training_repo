import { Component } from '@angular/core';
import { Observable, Subject, Subscription } from 'rxjs';

@Component({
  selector: 'app-temp',
  imports: [],
  templateUrl: './temp.html',
  styleUrl: './temp.css'
})
export class Temp {

  subscription?: Subscription;

  // startObservable() {

  //   this.stopObservable();

  //   let observable = new Observable<number>(subscriber => {

  //     let timer = setInterval(() => {

  //       let temperature = Math.floor(Math.random() * 15) + 20;

  //       subscriber.next(temperature);

  //     }, 1000);

  //     return () => {
  //       clearInterval(timer); // SetInterval, ClearInterval, SetTimeout, ClearTimeout, SetImmediate, ClearImmediate, RequestAnimationFrame, CancelAnimationFrame
  //       console.log('Sensor stopped');
  //     };

  //   });

  //   this.subscription = observable.subscribe({

  //     next: temperature => {
  //       console.log('Temperature:', temperature);
  //     },

  //     error: err => {
  //       console.log('Error:', err);
  //     },

  //     complete: () => {
  //       console.log('Completed');
  //     }

  //   });

  // }

  startObservable() { 
      
    
    let subject = new Subject<number>();

    subject.subscribe(value => {
      console.log('Subscriber 1:', value);
    });

   

    subject.next(10);

     subject.subscribe(value => {
      console.log('Subscriber 2:', value);
    });
    
    subject.next(20);
    subject.next(30);

    subject.complete();


  }

  stopObservable() {

    this.subscription?.unsubscribe();

  }

}