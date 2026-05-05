import { Injectable } from '@angular/core';
import { Router } from '@angular/router';
import { AuthService } from './auth.service';
import { take } from 'rxjs/operators';

@Injectable({
  providedIn: 'root'
})
export class AuthRedirectGuard {
  constructor(
    private authService: AuthService,
    private router: Router
  ) {}

  async canActivate(): Promise<boolean> {
    // Get current authentication status
    const isAuthenticated = await this.authService.isAuthenticated$
      .pipe(take(1))
      .toPromise();

    if (isAuthenticated) {
      // If authenticated, redirect to projects
      await this.router.navigate(['/projects']);
    } else {
      // If not authenticated, redirect to login
      await this.router.navigate(['/login']);
    }

    return false; // Always block access to empty route (we redirect instead)
  }
}

