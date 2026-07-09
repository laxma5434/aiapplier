import { Routes } from '@angular/router';

export const APPLICATIONS_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./applications.component').then((m) => m.ApplicationsComponent),
  },
];
