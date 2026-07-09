import { Component, signal, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import {
  ReactiveFormsModule,
  FormBuilder,
  FormGroup,
  Validators,
  AbstractControl,
  ValidationErrors,
} from '@angular/forms';
import { RouterLink } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    RouterLink,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatIconModule,
    MatProgressSpinnerModule,
    MatProgressBarModule,
  ],
  template: `
    <div class="flex min-h-screen items-center justify-center bg-gray-50 dark:bg-gray-900 px-4">
      <mat-card class="w-full max-w-md">
        <mat-card-header class="justify-center mb-6">
          <mat-card-title class="text-2xl font-bold text-center">Create Account</mat-card-title>
          <mat-card-subtitle class="text-center">Start your job search journey</mat-card-subtitle>
        </mat-card-header>

        <mat-card-content>
          @if (successMessage()) {
            <div class="mb-4 rounded-md bg-green-50 dark:bg-green-900/20 p-3 text-sm text-green-700 dark:text-green-400">
              {{ successMessage() }}
            </div>
          }

          @if (errorMessage()) {
            <div class="mb-4 rounded-md bg-red-50 dark:bg-red-900/20 p-3 text-sm text-red-700 dark:text-red-400">
              {{ errorMessage() }}
            </div>
          }

          @if (!successMessage()) {
            <form [formGroup]="registerForm" (ngSubmit)="onSubmit()">
              <mat-form-field appearance="outline" class="w-full mb-2">
                <mat-label>Full Name</mat-label>
                <input matInput formControlName="fullName" placeholder="John Doe" />
                @if (registerForm.get('fullName')?.hasError('required') && registerForm.get('fullName')?.touched) {
                  <mat-error>Full name is required</mat-error>
                }
                @if (registerForm.get('fullName')?.hasError('minlength') && registerForm.get('fullName')?.touched) {
                  <mat-error>Name must be at least 2 characters</mat-error>
                }
              </mat-form-field>

              <mat-form-field appearance="outline" class="w-full mb-2">
                <mat-label>Email</mat-label>
                <input matInput type="email" formControlName="email" placeholder="you@example.com" />
                @if (registerForm.get('email')?.hasError('required') && registerForm.get('email')?.touched) {
                  <mat-error>Email is required</mat-error>
                }
                @if (registerForm.get('email')?.hasError('email') && registerForm.get('email')?.touched) {
                  <mat-error>Please enter a valid email</mat-error>
                }
              </mat-form-field>

              <mat-form-field appearance="outline" class="w-full mb-1">
                <mat-label>Password</mat-label>
                <input matInput [type]="hidePassword() ? 'password' : 'text'" formControlName="password" />
                <button mat-icon-button matSuffix type="button" (click)="hidePassword.set(!hidePassword())">
                  <mat-icon>{{ hidePassword() ? 'visibility_off' : 'visibility' }}</mat-icon>
                </button>
                @if (registerForm.get('password')?.hasError('required') && registerForm.get('password')?.touched) {
                  <mat-error>Password is required</mat-error>
                }
                @if (registerForm.get('password')?.hasError('minlength') && registerForm.get('password')?.touched) {
                  <mat-error>Password must be at least 8 characters</mat-error>
                }
              </mat-form-field>

              <!-- Password strength indicator -->
              <div class="mb-3">
                <mat-progress-bar
                  [value]="passwordStrength()"
                  [color]="passwordStrengthColor()"
                  mode="determinate"
                ></mat-progress-bar>
                <p class="text-xs mt-1" [class]="passwordStrengthTextClass()">
                  {{ passwordStrengthLabel() }}
                </p>
              </div>

              <mat-form-field appearance="outline" class="w-full mb-2">
                <mat-label>Confirm Password</mat-label>
                <input matInput [type]="hideConfirmPassword() ? 'password' : 'text'" formControlName="confirmPassword" />
                <button mat-icon-button matSuffix type="button" (click)="hideConfirmPassword.set(!hideConfirmPassword())">
                  <mat-icon>{{ hideConfirmPassword() ? 'visibility_off' : 'visibility' }}</mat-icon>
                </button>
                @if (registerForm.get('confirmPassword')?.hasError('required') && registerForm.get('confirmPassword')?.touched) {
                  <mat-error>Please confirm your password</mat-error>
                }
                @if (registerForm.get('confirmPassword')?.hasError('passwordMismatch') && registerForm.get('confirmPassword')?.touched) {
                  <mat-error>Passwords do not match</mat-error>
                }
              </mat-form-field>

              <button
                mat-flat-button
                color="primary"
                type="submit"
                class="w-full"
                [disabled]="isLoading()"
              >
                @if (isLoading()) {
                  <mat-spinner diameter="20" class="inline-block mr-2"></mat-spinner>
                }
                Create Account
              </button>
            </form>
          }
        </mat-card-content>

        <mat-card-actions class="justify-center mt-4">
          <p class="text-sm text-gray-600 dark:text-gray-400">
            Already have an account?
            <a routerLink="/auth/login" class="text-primary font-medium hover:underline">Sign In</a>
          </p>
        </mat-card-actions>
      </mat-card>
    </div>
  `,
  styles: [`
    :host {
      display: block;
    }
  `],
})
export class RegisterComponent {
  registerForm: FormGroup;
  hidePassword = signal(true);
  hideConfirmPassword = signal(true);
  isLoading = signal(false);
  errorMessage = signal('');
  successMessage = signal('');

  passwordStrength = signal(0);
  passwordStrengthLabel = signal('');
  passwordStrengthColor = computed<'primary' | 'accent' | 'warn'>(() => {
    const strength = this.passwordStrength();
    if (strength <= 25) return 'warn';
    if (strength <= 50) return 'warn';
    if (strength <= 75) return 'accent';
    return 'primary';
  });
  passwordStrengthTextClass = computed(() => {
    const strength = this.passwordStrength();
    if (strength <= 25) return 'text-red-500';
    if (strength <= 50) return 'text-orange-500';
    if (strength <= 75) return 'text-yellow-600';
    return 'text-green-600';
  });

  constructor(
    private readonly fb: FormBuilder,
    private readonly authService: AuthService,
  ) {
    this.registerForm = this.fb.group({
      fullName: ['', [Validators.required, Validators.minLength(2)]],
      email: ['', [Validators.required, Validators.email]],
      password: ['', [Validators.required, Validators.minLength(8)]],
      confirmPassword: ['', [Validators.required]],
    });

    // Watch password changes for strength indicator
    this.registerForm.get('password')?.valueChanges.subscribe((value: string) => {
      this.updatePasswordStrength(value);
    });

    // Add confirm password validator
    this.registerForm.get('confirmPassword')?.addValidators(
      this.matchPasswordValidator.bind(this),
    );
  }

  onSubmit(): void {
    if (this.registerForm.invalid) {
      this.registerForm.markAllAsTouched();
      return;
    }

    this.isLoading.set(true);
    this.errorMessage.set('');

    const { fullName, email, password } = this.registerForm.value;

    this.authService.register({ fullName, email, password }).subscribe({
      next: () => {
        this.isLoading.set(false);
        this.successMessage.set(
          'Account created successfully! Check your email for verification.',
        );
      },
      error: (error) => {
        this.isLoading.set(false);
        this.errorMessage.set(
          error.error?.message || 'Registration failed. Please try again.',
        );
      },
    });
  }

  private matchPasswordValidator(control: AbstractControl): ValidationErrors | null {
    const password = this.registerForm?.get('password')?.value;
    if (control.value !== password) {
      return { passwordMismatch: true };
    }
    return null;
  }

  private updatePasswordStrength(password: string): void {
    if (!password) {
      this.passwordStrength.set(0);
      this.passwordStrengthLabel.set('');
      return;
    }

    let strength = 0;

    if (password.length >= 8) strength += 25;
    if (/[A-Z]/.test(password)) strength += 25;
    if (/[0-9]/.test(password)) strength += 25;
    if (/[^A-Za-z0-9]/.test(password)) strength += 25;

    this.passwordStrength.set(strength);

    if (strength <= 25) this.passwordStrengthLabel.set('Weak');
    else if (strength <= 50) this.passwordStrengthLabel.set('Fair');
    else if (strength <= 75) this.passwordStrengthLabel.set('Good');
    else this.passwordStrengthLabel.set('Strong');
  }
}
