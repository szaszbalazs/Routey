import { Injectable } from '@angular/core';
import { BehaviorSubject } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class AuthenticatedButtonsService {
  private loggedInSource = new BehaviorSubject<boolean>(false);
  private userIdSource = new BehaviorSubject<string | null>(null);
  
  private userPreferencesSource = new BehaviorSubject<any>(null);
  
  isLoggedIn$ = this.loggedInSource.asObservable();
  userId$ = this.userIdSource.asObservable();
  userPreferences$ = this.userPreferencesSource.asObservable();

  constructor() { }

  setLoginStatus(status: boolean, userId: string | null = null) {
    this.loggedInSource.next(status);
    this.userIdSource.next(userId);
    
    if (!status) {
      this.userPreferencesSource.next(null);
    }
  }

  setUserPreferences(prefs: any) {
    this.userPreferencesSource.next(prefs);
  }

  getUserPreferences() {
    return this.userPreferencesSource.getValue();
  }
}