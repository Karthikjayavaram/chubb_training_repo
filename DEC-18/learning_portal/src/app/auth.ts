import { Injectable, signal } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class Auth {

  isLoggedIn = signal(false);
  name = signal('karthik');
  email = signal('karthik@example.com');
  phone = signal('123-456-7890');
  address = signal('123 Main St, City, Country');

  login(username: string, password: string): boolean {

    if (username === this.name() && password === '1234') {

      this.isLoggedIn.set(true);

      return true;
    }

    return false;
  }

  logout() {
    this.isLoggedIn.set(false);
  }

}