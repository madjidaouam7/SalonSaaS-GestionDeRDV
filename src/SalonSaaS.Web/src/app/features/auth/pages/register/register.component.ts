
import { Component, inject, signal } from '@angular/core';
import {
  FormBuilder,
  ReactiveFormsModule,
  Validators
} from '@angular/forms';
import { HttpErrorResponse } from '@angular/common/http';
import { Router, RouterLink } from '@angular/router';

import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './register.component.html',
  styleUrl: './register.component.scss'
})
export class RegisterComponent {
  private readonly fb = inject(FormBuilder);
  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);

  readonly isSubmitting = signal(false);
  readonly errorMessage = signal('');

  readonly registerForm = this.fb.nonNullable.group({
    firstName: ['', [Validators.required]],
    lastName: ['', [Validators.required]],
    email: ['', [Validators.required, Validators.email]],
    salonName: ['', [Validators.required]],
    password: ['', [Validators.required]],
    passwordConfirmation: ['', [Validators.required]]
  });

  passwordsDoNotMatch(): boolean {
    const password = this.registerForm.controls.password.value;
    const confirmation = this.registerForm.controls.passwordConfirmation.value;

    return (
      this.registerForm.controls.passwordConfirmation.touched &&
      confirmation.length > 0 &&
      password !== confirmation
    );
  }

  onSubmit(): void {
    this.errorMessage.set('');

    if (this.registerForm.invalid) {
      this.registerForm.markAllAsTouched();
      return;
    }

    if (this.passwordsDoNotMatch()) {
      this.errorMessage.set('Les deux mots de passe ne correspondent pas.');
      return;
    }

    const {
      passwordConfirmation,
      ...request
    } = this.registerForm.getRawValue();

    this.isSubmitting.set(true);

    this.authService.register(request).subscribe({
      next: () => {
        this.isSubmitting.set(false);
        this.router.navigateByUrl('/dashboard');
      },
      error: (error: HttpErrorResponse) => {
        this.isSubmitting.set(false);

        if (error.status === 0) {
          this.errorMessage.set('Impossible de contacter le serveur.');
        } else if (error.status === 409) {
          this.errorMessage.set(
            'Cette adresse e-mail est déjà utilisée.'
          );
        } else if (error.status === 400) {
          this.errorMessage.set(
            'Les informations saisies sont invalides. Vérifiez les champs et réessayez.'
          );
        } else {
          this.errorMessage.set(
            'Une erreur est survenue lors de la création du compte.'
          );
        }
      }
    });
  }
}
