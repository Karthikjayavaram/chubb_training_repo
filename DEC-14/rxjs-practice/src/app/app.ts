import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { RxjsDemo } from './rxjs-demo/rxjs-demo';
import { Temp } from './temp/temp';
import { Counter } from './counter/counter';
import { CountDown } from './count-down/count-down';
import { TaskRxjs } from './task-rxjs/task-rxjs';

@Component({
  imports: [RouterOutlet,RxjsDemo,Temp,Counter,CountDown,TaskRxjs],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  protected readonly title = signal('rxjs-practice');
}
