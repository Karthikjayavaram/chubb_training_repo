
import { Component, signal } from '@angular/core';
import { Subscription, interval, timer, of } from 'rxjs';
import { map, filter , take } from 'rxjs/operators';

@Component({
  selector: 'app-count-down',
  imports: [],
  styleUrl: './count-down.css',
  templateUrl: './count-down.html',
})
export class CountDown {

  // counter = signal(10);

  

  // subscription?: Subscription;

  // startCounter() {

  //   // Prevent multiple subscriptions
  //   this.subscription?.unsubscribe();

  //   this.subscription = interval(1000).subscribe(() => {

  //     if (this.counter() > 0) {

  //       this.counter.update(value => value - 1);

  //     } else {

  //       this.stopCounter();

  //     }

  //   });

  // }

  // stopCounter() {

  //   this.subscription?.unsubscribe();
  //   this.subscription = undefined;

  //   console.log('Timer stopped');

  // }

  

  // resetCounter() {

  //   this.stopCounter();

  //   this.counter.set(10);

  // }

  // ngOnDestroy() {

  //   this.stopCounter();

  // }

  
  subscription?: Subscription;



//   startObservable() {

  

//     this.stopObservable();

//     console.log('Started');

//     this.subscription = timer(3000, 1000).subscribe({

//       next: value => console.log('Timer fired:', value), // incremented by 1 every second after the initial delay of 3 seconds

//       error: err => console.log('Error:', err),

//       complete: () => console.log('Completed')

//     });

//   // console.log('Started');

//   // timer(5000).subscribe({

//   //   next: value => console.log('Timer fired:', value),

//   //   complete: () => console.log('Completed')

//   // });

// }


//  startObservable() {

//     let observable = of(100, 200, 300, 400);

//     observable.pipe( // attach operators to the observable using pipe

//       map(price => price + price * 0.18)

//     ).subscribe(value => {

//       console.log(value);

//     });
//   }


// startObservable() {
     
//   let observable = of(10,15,20,25);

//   observable.pipe(
//        filter(value => value % 2 === 0)
//   ).subscribe(
//       value => {
//         console.log(value);
//       }
//   )
// }

// take operator example
// startObservable(){
//     interval(1000).pipe(
//          take(5)
//     ).subscribe(
//       value => console.log(value)
//     );  
// }


startObservable(){
    interval(1000).pipe(
      map(value => value * 10),
      filter(value => value > 20),
         take(5)
    ).subscribe({
       next :  value => console.log(value),
       error: err => console.log('Error:', err),
       complete: () => console.log('Completed')
    });
  }
      

  stopObservable() {
    this.subscription?.unsubscribe();
    // console.log('Stopped');
  }

}


