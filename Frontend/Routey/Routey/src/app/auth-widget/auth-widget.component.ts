import { Component } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { HttpClient } from '@angular/common/http';
import { ReactiveFormsModule } from '@angular/forms'; 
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
  isLoginMode = true;

  isLoggedIn = false;
  loggedInUser = '';
  isAuthOpen: boolean = false;



  constructor(private fb: FormBuilder, private http: HttpClient, private authService: AuthenticatedButtonsService) {
    this.authForm = this.fb.group({
      email: ['', [Validators.required, Validators.email]],
      userName: [''], 
      passwordHash: ['', [Validators.required, Validators.minLength(6)]] 
    });
  }

  toggleMode() {
    this.isLoginMode = !this.isLoginMode;
  }

  onSubmit() {
    if (this.authForm.invalid) return;

    const userData = this.authForm.value;

    if (this.isLoginMode) {
      const loginPayload = {
        email: userData.email,
        password: userData.passwordHash 
      };

      this.http.post(`${environment.backendUrl}UserHandler/Login`, loginPayload)
        .subscribe({
          next: (response: any) => {
            localStorage.setItem('jwt_token', response.token);

            this.isLoggedIn = true;
            this.loggedInUser = response.userName;
            this.authForm.reset();
            
            console.log("Logged in as: " + response.email);
            this.authService.setLoginStatus(true, response.id); 
          },
          error: (err) => {
            if (err.status === 401) {
              alert('Hibás email vagy jelszó.');
            } else {
              alert('Hiba a bejelentkezés során: ' + err.message);
            }
            console.error(err);
          }
        });
        
    } else {
      this.http.post(`${environment.backendUrl}UserHandler/CreateUser`, userData, { responseType: 'text' })
        .subscribe({
          next: (response) => {
            alert('Sikeres regisztráció! Most már bejelentkezhetsz.');
            this.toggleMode();
          },
          error: (err) => alert('Hiba: ' + err.message)
        });
    }
  }

  toggleAuth() {
    this.isAuthOpen = !this.isAuthOpen;
  }

  logout() {
    localStorage.removeItem('jwt_token');

    this.isLoggedIn = false;
    this.loggedInUser = '';
    this.isLoginMode = true;
    this.authService.setLoginStatus(false, null);
  }
}