import { Injectable } from '@angular/core';
import { BehaviorSubject } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class AuthenticatedButtonsService {
  private loggedInSource = new BehaviorSubject<boolean>(false);
  
  isLoggedIn$ = this.loggedInSource.asObservable();

  constructor() { }

  setLoginStatus(status: boolean) {
    this.loggedInSource.next(status);
  }
}
