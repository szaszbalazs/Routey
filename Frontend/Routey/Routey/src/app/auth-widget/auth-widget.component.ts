import { Component } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { HttpClient } from '@angular/common/http';
import { ReactiveFormsModule } from '@angular/forms'; // 1. Add this import
import { CommonModule } from '@angular/common'; // 2. Add this for *ngIf to work

@Component({
  selector: 'app-auth-widget',
  standalone: true,
  imports: [ReactiveFormsModule, CommonModule],
  templateUrl: './auth-widget.component.html',
  styleUrls: ['./auth-widget.component.css']
})

export class AuthWidgetComponent {
  authForm: FormGroup;
  isLoginMode = true;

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
      console.log('Logging in...', userData);
    } else {
      this.http.post('https://localhost:5001/api/User/CreateUser', userData, { responseType: 'text' })
        .subscribe({
          next: (response) => {
            alert('Registration successful!');
            this.toggleMode();
          },
          error: (err) => alert('Error: ' + err.message)
        });
    }
  }
}