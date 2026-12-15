import { Component } from '@angular/core';
import { BehaviorSubject, Subscription } from 'rxjs';

@Component({
  imports: [],
  selector: 'app-live-score',
  styleUrl: './live-score.css',
  templateUrl: './live-score.html',
})
export class LiveScore {
    score = 0;
    subject = new BehaviorSubject<number>(0);

    user1? : Subscription ;
    user2? : Subscription ;

    subscribeUser1(){

      this.user1?.unsubscribe() ;

      this.user1 = this.subject.subscribe(score => {
         console.log('user 1',score)
      });
    }

    subscribeUser2(){

      this.user2?.unsubscribe() ;

      this.user2 = this.subject.subscribe(score => {
         console.log('user 2',score)
      });

    }

    unsubscribeUser1(){
      this.user1?.unsubscribe() ;
    }
      
    unsubscribeUser2(){
      this.user2?.unsubscribe() ;
    }

    updateScore(newScore: number){
      this.score += newScore;
      this.subject.next(this.score);
     
    }

    reseteScore(){
       this.score = 0;
       this.subject.next(0);
    
    }

    sendNotification(){
       this.subject.next(this.score);
    }

     ngOnDestroy() {
    
        this.user1?.unsubscribe();
        this.user2?.unsubscribe();
        this.subject.complete();
    
      }

  }


