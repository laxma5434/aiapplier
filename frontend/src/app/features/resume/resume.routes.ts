import { Routes } from '@angular/router';

export const RESUME_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./resume.component').then((m) => m.ResumeComponent),
  },
];
