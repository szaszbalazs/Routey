import { Component } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { HttpClient } from '@angular/common/http';
import { ReactiveFormsModule } from '@angular/forms'; 
import { AuthenticatedButtonsService } from '../Services/authenticated-buttons.service';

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
  loggedInEmail = '';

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
        passwordHash: userData.passwordHash
      };

      this.http.post('https://localhost:44362/api/UserHandler/Login', loginPayload)
        .subscribe({
          next: (response: any) => {
            this.isLoggedIn = true;
            this.loggedInEmail = response.email;
            this.authForm.reset();
            console.log("Logged in as:" + response.email);
            this.authService.setLoginStatus(true, response.id);
          },
          error: (err) => {
            if (err.status === 401) {
              alert('Login failed: Invalid email or password.');
            } else {
              alert('Error during login: ' + err.message);
            }
            console.error(err);
          }
        });
        
    } else {
      this.http.post('https://localhost:44362/api/UserHandler/CreateUser', userData, { responseType: 'text' })
        .subscribe({
          next: (response) => {
            alert('Registration successful!');
            this.toggleMode();
          },
          error: (err) => alert('Error: ' + err.message)
        });
    }
}

  logout() {
    this.isLoggedIn = false;
    this.loggedInEmail = '';
    this.isLoginMode = true;
    this.authService.setLoginStatus(false, null);
  }
}