import { Component, inject, signal } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { Router, RouterLink } from '@angular/router';
import { getErrorMessage } from '../../core/api-error';
import { AuthService } from '../../core/auth.service';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [ReactiveFormsModule, RouterLink, MatButtonModule, MatFormFieldModule, MatInputModule],
  templateUrl: './register.component.html',
})
export class RegisterComponent {
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);

  // Same rules as RegisterRequest in the API. The API checks again, because this can be bypassed.
  readonly form = inject(NonNullableFormBuilder).group({
    name: ['', [Validators.required, Validators.maxLength(100), Validators.pattern(/\S/)]],
    email: ['', [Validators.required, Validators.email, Validators.maxLength(256)]],
    password: ['', [Validators.required, Validators.minLength(8), Validators.maxLength(100)]],
  });
  readonly submitting = signal(false);
  readonly error = signal('');

  submit() {
    if (this.form.invalid || this.submitting()) {
      return;
    }

    const { name, email, password } = this.form.getRawValue();
    this.submitting.set(true);
    this.error.set('');

    this.auth.register(name, email, password).subscribe({
      next: () => this.router.navigate(['/']),
      error: (error) => {
        this.error.set(getErrorMessage(error));
        this.submitting.set(false);
      },
    });
  }
}
