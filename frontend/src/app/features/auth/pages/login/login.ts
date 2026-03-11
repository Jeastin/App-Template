import { Component } from '@angular/core';
// import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { AuthService } from '../../../../core/services/Authentication/auth.service';
import { TokenService } from '../../../../core/services/Authentication/token.service';
import { Router } from '@angular/router';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule
  ],
  templateUrl: './login.html',
  styleUrls: ['./login.scss']
})
export class LoginComponent {
  username = '';
  password = '';
  error = '';

  constructor(
    private authService: AuthService,
    private tokenService: TokenService,
    private router: Router
  ) {
  }

  login(): void {
    this.authService.login(this.username, this.password)
      .subscribe({
        next: res => {
          this.tokenService.saveToken(res.token);
          this.router.navigate(['/orders']);
        },
        error: () => this.error = 'Invalid credentials'
      });
  }
}
