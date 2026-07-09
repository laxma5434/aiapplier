import { Routes } from '@angular/router';

export const JOBS_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./jobs.component').then((m) => m.JobsComponent),
  },
];
