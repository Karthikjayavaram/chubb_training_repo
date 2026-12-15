import { Component } from '@angular/core';
import { Subscription , filter, interval, map, of, take } from 'rxjs';

@Component({
  imports: [],
  selector: 'app-task-rxjs',
  styleUrl: './task-rxjs.css',
  templateUrl: './task-rxjs.html',
})
export class TaskRxjs {

     subscription?: Subscription;

    //  startObservable(){

    //      let observable = of(1,2,3,4,5) ;

    //      observable.pipe(
    //          map(value => value * value)
    //      ).subscribe({
    //         next :  value => console.log(value),
    //    error: err => console.log('Error:', err),
    //    complete: () => console.log('Completed')
    //      });
    //  }

    // startObservable(){
    //     let observable = of(50000, 60000, 70000,20000,10000);
    //     observable.pipe(
    //         filter(value => value >= 50000)
    //     ).subscribe({
    //         next :  value => console.log(value),
    //         error: err => console.log('Error:', err),
    //         complete: () => console.log('Completed')
    //     });
    // }

    // startObservable(){
    //     interval(1000).pipe(
    //         take(10)
    //     ).subscribe({
    //         next :  value => console.log(value),
    //         error: err => console.log('Error:', err),
    //         complete: () => console.log('Completed')
    //     });
    // }

    // startObservable(){
    //     interval(1000).pipe(
    //         map(value => (value + 1) * 5),
    //         take(10)
    //     ).subscribe({
    //         next :  value => console.log(value),
    //         error: err => console.log('Error:', err),
    //         complete: () => console.log('Completed')
    //     });
    // }

     startObservable(){
        interval(1000).pipe(
            filter(value => value % 2 !== 0),
            map(value => value * value),
            take(5)
        ).subscribe({
            next :  value => console.log(value),
            error: err => console.log('Error:', err),
            complete: () => console.log('Completed')
        });
    }
}

