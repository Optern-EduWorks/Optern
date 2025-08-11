import { Routes } from '@angular/router';

export const routes: Routes = [
  { path: '', loadComponent: () => import('./pages/home/home.component').then(m => m.HomeComponent) },
  { path: 'opportunities', loadComponent: () => import('./pages/opportunities/opportunities.component').then(m => m.OpportunitiesComponent) },
  { path: 'mentorships', loadComponent: () => import('./pages/mentorships/mentorships.component').then(m => m.MentorshipsComponent) },
  { path: 'institutions', loadComponent: () => import('./pages/institutions/institutions.component').then(m => m.InstitutionsComponent) },
  { path: 'dashboard', loadComponent: () => import('./pages/dashboard/dashboard.component').then(m => m.DashboardComponent) },
  { path: 'auth/login', loadComponent: () => import('./pages/auth/login.component').then(m => m.LoginComponent) },
  { path: 'auth/register', loadComponent: () => import('./pages/auth/register.component').then(m => m.RegisterComponent) },
  { path: '**', redirectTo: '' }
];
