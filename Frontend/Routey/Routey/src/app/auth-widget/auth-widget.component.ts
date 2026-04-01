import { Component } from '@angular/core';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';
import { AuthenticatedButtonsService } from '../Services/authenticated-buttons.service';
import { environment } from '../environment';

@Component({
  selector: 'app-auth-widget',
  standalone: true,
  imports: [ReactiveFormsModule],
  templateUrl: './auth-widget.component.html',
  styleUrls: ['./auth-widget.component.css']
})
export class AuthWidgetComponent {
  authForm: FormGroup;
  prefForm: FormGroup; // EZ HIÁNYZOTT: A beállítások formja
  
  isLoginMode = true;
  isLoggedIn = false;
  loggedInUser = '';
  currentUserId: string | null = null;
  isAuthOpen: boolean = false;

  constructor(private fb: FormBuilder, private http: HttpClient, private authService: AuthenticatedButtonsService) {
    this.authForm = this.fb.group({
      email: ['', [Validators.required, Validators.email]],
      userName: [''], 
      passwordHash: ['', [Validators.required, Validators.minLength(6)]] 
    });

    // EZ HIÁNYZOTT: A beállítások formjának inicializálása alapértékekkel
    this.prefForm = this.fb.group({
      maxWalkDistance: [1000],
      walkSpeed: [1.33],
      maxTransfers: [3],
      wheelChair: [false]
    });
  }

  toggleMode() {
    this.isLoginMode = !this.isLoginMode;
  }

  onSubmit() {
    if (this.authForm.invalid) return;

    const userData = this.authForm.value;

    if (this.isLoginMode) {
      const loginPayload = { email: userData.email, password: userData.passwordHash };

      this.http.post(`${environment.backendUrl}UserHandler/Login`, loginPayload)
        .subscribe({
          next: (response: any) => {
            localStorage.setItem('jwt_token', response.token);
            this.isLoggedIn = true;
            this.loggedInUser = response.userName;
            this.currentUserId = response.id; 
            
            this.prefForm.patchValue({
              maxWalkDistance: response.maxWalkDistance ?? 1000,
              walkSpeed: response.walkSpeed ?? 1.33,
              maxTransfers: response.maxTransfers ?? 3,
              wheelChair: response.wheelChair ?? false
            });
            const currentPrefs = this.prefForm.value;
            this.authService.setUserPreferences(currentPrefs);
            this.authForm.reset();
            this.authService.setLoginStatus(true, response.id); 
          },
          error: (err) => {
            if (err.status === 401) alert('Hibás email vagy jelszó.');
            else alert('Hiba a bejelentkezés során: ' + err.message);
          }
        });
    } else {
      this.http.post(`${environment.backendUrl}UserHandler/CreateUser`, userData, { responseType: 'text' })
        .subscribe({
          next: () => {
            alert('Sikeres regisztráció! Most már bejelentkezhetsz.');
            this.toggleMode();
          },
          error: (err) => alert('Hiba: ' + err.message)
        });
    }
  }

  savePreferences() {
    if (!this.currentUserId) return;
    const prefs = this.prefForm.value;

    this.http.put(`${environment.backendUrl}UserHandler/${this.currentUserId}/preferences`, prefs)
      .subscribe({
        next: () => {
          alert('Személyes beállítások sikeresen mentve!');
          this.authService.setUserPreferences(prefs); 
        },
        error: (err) => alert('Hiba történt a mentés során!')
      });
  }

  toggleAuth() {
    this.isAuthOpen = !this.isAuthOpen;
  }

  logout() {
    localStorage.removeItem('jwt_token');
    this.isLoggedIn = false;
    this.loggedInUser = '';
    this.currentUserId = null;
    this.isLoginMode = true;
    this.authService.setLoginStatus(false, null);
    this.authService.setUserPreferences(null);
  }
}