import { Routes } from '@angular/router';

export const INTERVIEWS_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./interviews.component').then((m) => m.InterviewsComponent),
  },
];
