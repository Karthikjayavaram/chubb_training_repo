import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class Lms {
      totalBooks = 50;

      getAvailableBooks(): number {
          return this.totalBooks;
      }

      addBooks(count: number): number {
          if (count < 0) {
              throw new Error('Cannot add negative number of books');
          }
          return this.totalBooks += count
      }

      borrowBooks(count: number): number {
          if (count <= this.totalBooks) {
              return this.totalBooks -= count;
          } else {
              throw new Error('Not enough books available');
          }
      }
      returnBooks(count: number): number {
          return this.totalBooks += count;
      }
      isAvailable(count: number): boolean {
          return count <= this.totalBooks;
      }
     

}
