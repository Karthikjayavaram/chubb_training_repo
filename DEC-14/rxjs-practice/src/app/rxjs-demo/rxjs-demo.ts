import { Component } from '@angular/core';
import { Observable } from 'rxjs';

@Component({
  selector: 'app-rxjs-demo',
  imports: [],
  templateUrl: './rxjs-demo.html',
  styleUrl: './rxjs-demo.css'
})
export class RxjsDemo {

  startObservable() {

  console.log('Step 1: Creating Observable');

  let observable = new Observable<number>(subscriber => {

    console.log('Step 3: Observable started');

    // subscriber.next(10);
    // subscriber.next(20);
    // subscriber.next(30);
    // subscriber.next(40);
    // subscriber.complete();

    // subscriber.next(10);
    // subscriber.next(20);
    // subscriber.complete();
    // subscriber.next(30);
    // subscriber.next(40);

     setTimeout(() => {
      subscriber.next(10);
    }, 1000); 
    setTimeout(() => {
      subscriber.next(20);
    }, 2000);

    subscriber.error("Something went wrong");

    setTimeout(() => {
      subscriber.next(30);
    }, 3000);

    setTimeout(() => {
      subscriber.next(40);
      subscriber.complete();
    }, 4000);
    

  });

  // console.log('Step 2: Subscribing');

  // observable.subscribe(value => {
  //   console.log('Received:', value);
  // });

  // console.log('Step 4: Finished');

  observable.subscribe({
    next: value => {
      console.log('Received:', value);
    },

    error: err => {
      console.log('Error:', err);
    },

    complete: () => {
      console.log('Execution completed');
    }
  });

}
}