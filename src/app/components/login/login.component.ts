import { Component } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { CommonModule } from '@angular/common';
import { AuthService } from '../../Services/auth.service';
import { HeaderComponent } from '../header/header.component';
import { FooterComponent } from '../footer/footer.component';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    HeaderComponent,
    FooterComponent
  ],
  providers: [AuthService],
  templateUrl: './login.component.html',
  styleUrl: './login.component.css'
})
export class LoginComponent {

  loginForm: FormGroup;
  loginError = '';

  constructor(
    private fb: FormBuilder,
    private authService: AuthService,
    private router: Router
  ) {

    this.loginForm = this.fb.group({
      email: [
        '',
        [
          Validators.required,
          Validators.email
        ]
      ],
      password: [
        '',
        [
          Validators.required
        ]
      ]
    });


  }

  // Handle login action
  login() {

    this.loginError = '';
    console.log(this.loginForm.value);

    if (this.loginForm.invalid) {
      this.loginForm.markAllAsTouched();
      return;
    }
    this.authService.login(this.loginForm.value)
      .subscribe({

        next: (response: any) => {
          console.log(response);
          localStorage.setItem(
            'currentUser',
            JSON.stringify(response)
          );

          // console.log(response.role);
          localStorage.setItem(
            'userId',
            response.id.toString()
          );

          localStorage.setItem(
            'userName',
            response.name
          );

          localStorage.setItem(
            'userRole',
            response.role
          );

          if (response.role === 'Employee') {
            this.router.navigate(['/employee']);
          }
          else {
            this.router.navigate(['/manager']);
          }
        },
        error: () => {
          this.loginError = 'Invalid email or password. Please try again.';
        }
      });
  }
}