import { Component, inject } from '@angular/core';
import { ApiService } from '../../services/api.service';
import { Router } from '@angular/router';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-auth',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './auth.component.html',
  styleUrl: './auth.component.css'
})
export class AuthComponent {
  api = inject(ApiService);
  router = inject(Router);

  isLogin = true;
  form = { name: '', email: '', password: '' };
  error: string | null = null;
  loading = false;

  toggle() {
    this.isLogin = !this.isLogin;
    this.error = null;
  }

  submit() {
    this.loading = true;
    this.error = null;
    if (this.isLogin) {
      this.api.login({ email: this.form.email, password: this.form.password }).subscribe({
        next: () => { this.router.navigate(['/']); this.loading = false; },
        error: (err) => { this.error = err.error?.message || "Login failed"; this.loading = false; }
      });
    } else {
      this.api.register(this.form).subscribe({
        next: () => { this.isLogin = true; this.loading = false; },
        error: (err) => { this.error = err.error?.message || "Registration failed"; this.loading = false; }
      });
    }
  }
}
