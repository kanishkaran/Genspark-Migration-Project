import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { AuthService } from '../../services/auth/auth.service';
import { Router } from '@angular/router';
import { RegisterUser } from '../../models/auth.model';

@Component({
  selector: 'app-auth',
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './auth.html',
  styleUrls: ['./auth.css']
})
export class Auth {
  isLogin = true;
  loginForm: FormGroup;
  registerForm: FormGroup;

  constructor(private authService: AuthService,
    private router: Router
  ) {
    this.loginForm = new FormGroup({
      userName: new FormControl('', [Validators.required, Validators.email]),
      password: new FormControl('', [Validators.required, Validators.minLength(6)]),
    });

    this.registerForm = new FormGroup({
      userName: new FormControl('', [Validators.required, Validators.email]),
      role: new FormControl('', Validators.required),
      secretKey: new FormControl(),
      password: new FormControl('', [Validators.required, Validators.minLength(6)]),
      confirmPassword: new FormControl('', Validators.required)
    });
  }

  onLoginSubmit() {
    if (this.loginForm.valid) {
      console.log(this.loginForm.value)

      this.authService.login(this.loginForm.value).subscribe({
        next: () => {
          this.router.navigate(['home'])
        },
        error: (err) => {
          alert(err.message)
        }
      })
    }
  }

  onRegisterSubmit() {
    if (this.registerForm.get('password')?.value !== this.registerForm.get('confirmPassword')?.value) {
      alert("Passwords do not match");
    }
    else if (this.registerForm.valid) {
      const {userName, password, role, secretKey} = this.registerForm.value;
      const payload: RegisterUser = {
        userName: userName,
        password: password,
        role: role,
        isAdmin: role == "admin",
        adminSecret: secretKey
      }
      console.log(payload);
      this.authService.register(payload).subscribe({
        next: () => {
          this.isLogin = !this.isLogin
          alert('User Registered Successfully');
        },
        error: (err) => {
          alert(err.message)
        }
      })
    }
  }
}