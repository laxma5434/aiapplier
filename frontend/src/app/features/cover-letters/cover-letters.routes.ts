import { Routes } from '@angular/router';

export const COVER_LETTERS_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./cover-letters.component').then((m) => m.CoverLettersComponent),
  },
];
