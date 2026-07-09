import { Component, signal, computed, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import {
  ReactiveFormsModule,
  FormBuilder,
  FormGroup,
  Validators,
  AbstractControl,
  ValidationErrors,
} from '@angular/forms';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-reset-password',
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
          <mat-card-title class="text-2xl font-bold text-center">Reset Password</mat-card-title>
          <mat-card-subtitle class="text-center">Enter your new password</mat-card-subtitle>
        </mat-card-header>

        <mat-card-content>
          @if (successMessage()) {
            <div class="mb-4 rounded-md bg-green-50 dark:bg-green-900/20 p-4 text-sm text-green-700 dark:text-green-400">
              <div class="flex items-center gap-2">
                <mat-icon class="text-green-600">check_circle</mat-icon>
                <span>{{ successMessage() }}</span>
              </div>
            </div>
            <div class="text-center mt-4">
              <a routerLink="/auth/login" mat-flat-button color="primary">Go to Sign In</a>
            </div>
          }

          @if (errorMessage()) {
            <div class="mb-4 rounded-md bg-red-50 dark:bg-red-900/20 p-3 text-sm text-red-700 dark:text-red-400">
              {{ errorMessage() }}
            </div>
          }

          @if (!successMessage()) {
            <form [formGroup]="resetPasswordForm" (ngSubmit)="onSubmit()">
              <mat-form-field appearance="outline" class="w-full mb-1">
                <mat-label>New Password</mat-label>
                <input matInput [type]="hidePassword() ? 'password' : 'text'" formControlName="newPassword" />
                <button mat-icon-button matSuffix type="button" (click)="hidePassword.set(!hidePassword())">
                  <mat-icon>{{ hidePassword() ? 'visibility_off' : 'visibility' }}</mat-icon>
                </button>
                @if (resetPasswordForm.get('newPassword')?.hasError('required') && resetPasswordForm.get('newPassword')?.touched) {
                  <mat-error>Password is required</mat-error>
                }
                @if (resetPasswordForm.get('newPassword')?.hasError('minlength') && resetPasswordForm.get('newPassword')?.touched) {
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

              <mat-form-field appearance="outline" class="w-full mb-4">
                <mat-label>Confirm New Password</mat-label>
                <input matInput [type]="hideConfirmPassword() ? 'password' : 'text'" formControlName="confirmPassword" />
                <button mat-icon-button matSuffix type="button" (click)="hideConfirmPassword.set(!hideConfirmPassword())">
                  <mat-icon>{{ hideConfirmPassword() ? 'visibility_off' : 'visibility' }}</mat-icon>
                </button>
                @if (resetPasswordForm.get('confirmPassword')?.hasError('required') && resetPasswordForm.get('confirmPassword')?.touched) {
                  <mat-error>Please confirm your password</mat-error>
                }
                @if (resetPasswordForm.get('confirmPassword')?.hasError('passwordMismatch') && resetPasswordForm.get('confirmPassword')?.touched) {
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
                Reset Password
              </button>
            </form>
          }
        </mat-card-content>

        <mat-card-actions class="justify-center mt-4">
          <a routerLink="/auth/login" class="text-sm text-primary hover:underline">
            ← Back to Sign In
          </a>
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
export class ResetPasswordComponent implements OnInit {
  resetPasswordForm: FormGroup;
  hidePassword = signal(true);
  hideConfirmPassword = signal(true);
  isLoading = signal(false);
  errorMessage = signal('');
  successMessage = signal('');

  private token = '';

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
    private readonly route: ActivatedRoute,
    private readonly authService: AuthService,
  ) {
    this.resetPasswordForm = this.fb.group({
      newPassword: ['', [Validators.required, Validators.minLength(8)]],
      confirmPassword: ['', [Validators.required]],
    });

    // Watch password changes for strength indicator
    this.resetPasswordForm.get('newPassword')?.valueChanges.subscribe((value: string) => {
      this.updatePasswordStrength(value);
    });

    // Add confirm password validator
    this.resetPasswordForm.get('confirmPassword')?.addValidators(
      this.matchPasswordValidator.bind(this),
    );
  }

  ngOnInit(): void {
    this.token = this.route.snapshot.paramMap.get('token') || '';
    if (!this.token) {
      this.errorMessage.set('Invalid or missing reset token. Please request a new reset link.');
    }
  }

  onSubmit(): void {
    if (this.resetPasswordForm.invalid) {
      this.resetPasswordForm.markAllAsTouched();
      return;
    }

    if (!this.token) {
      this.errorMessage.set('Invalid reset token. Please request a new reset link.');
      return;
    }

    this.isLoading.set(true);
    this.errorMessage.set('');

    this.authService
      .resetPassword({
        token: this.token,
        newPassword: this.resetPasswordForm.get('newPassword')?.value,
      })
      .subscribe({
        next: () => {
          this.isLoading.set(false);
          this.successMessage.set(
            'Your password has been reset successfully. You can now sign in with your new password.',
          );
        },
        error: (error) => {
          this.isLoading.set(false);
          this.errorMessage.set(
            error.error?.message || 'Failed to reset password. The link may have expired.',
          );
        },
      });
  }

  private matchPasswordValidator(control: AbstractControl): ValidationErrors | null {
    const password = this.resetPasswordForm?.get('newPassword')?.value;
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
