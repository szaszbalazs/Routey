import { Component } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { HttpClient } from '@angular/common/http';
import { ReactiveFormsModule } from '@angular/forms'; 

@Component({
  selector: 'app-auth-widget',
  standalone: true,
  imports: [ReactiveFormsModule], // CommonModule törölve
  templateUrl: './auth-widget.component.html',
  styleUrls: ['./auth-widget.component.css']
})
export class AuthWidgetComponent {
  authForm: FormGroup;
  isLoginMode = true;

  isLoggedIn = false;
  loggedInEmail = '';

  constructor(private fb: FormBuilder, private http: HttpClient) {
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

      this.http.post('https://localhost:44362/api/Routey/Login', loginPayload)
        .subscribe({
          next: (response: any) => {
            this.isLoggedIn = true;
            this.loggedInEmail = response.email;
            this.authForm.reset();
            alert('Login successful!');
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
      this.http.post('https://localhost:44362/api/Routey/CreateUser', userData, { responseType: 'text' })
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
  }
}