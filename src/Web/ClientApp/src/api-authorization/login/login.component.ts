import { Component, ChangeDetectorRef } from '@angular/core';
import { Router, ActivatedRoute } from '@angular/router';
import { AuthService } from '../auth.service';
import { firstValueFrom } from 'rxjs';

@Component({
  standalone: false,
  selector: 'app-login',
  templateUrl: './login.component.html'
})
export class LoginComponent {
  email = '';
  password = '';
  invalid = false;
  errorMessage = '';

  constructor(
    private authService: AuthService,
    private router: Router,
    private route: ActivatedRoute,
    private cdr: ChangeDetectorRef
  ) {}

  async login() {
    this.invalid = false;
    this.errorMessage = '';
    try {
      await firstValueFrom(this.authService.login(this.email, this.password));
      const returnUrl = this.route.snapshot.queryParams['returnUrl'] || '/projects';
      await this.router.navigateByUrl(returnUrl);
    } catch (err: any) {
      this.invalid = true;
      // Try to get detailed error message from backend
      this.errorMessage = err?.error?.detail || err?.detail || 'Invalid email or password.';
      console.error('Login error:', err);
      this.cdr.detectChanges();
    }
  }
}
