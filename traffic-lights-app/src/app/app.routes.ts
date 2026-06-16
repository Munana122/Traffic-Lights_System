import { Routes } from '@angular/router';
import { Login } from './components/auth/login/login';
import { Register } from './components/auth/register/register';
import { authGuard } from './guards/auth-guard';

export const routes: Routes = [
  { path: '', redirectTo: 'login', pathMatch: 'full' },
  { path: 'login', component: Login },
  { path: 'register', component: Register },
  
  // Driver Module Routes
  {
    path: 'driver',
    // canActivate: [authGuard],  <--- COMMENT THIS LINE OUT TEMPORARILY!
    children: [
      { path: '', redirectTo: 'map', pathMatch: 'full' },
      { path: 'map', loadComponent: () => import('./components/driver/map/map').then(m => m.Map) },
      { path: 'profile', loadComponent: () => import('./components/driver/profile/profile').then(m => m.Profile) },
      { path: 'notifications', loadComponent: () => import('./components/driver/notifications/notifications').then(m => m.Notifications) }
    ]
  },

  // Police Module Routes (New section added here)
  {
    path: 'police',
    children: [
      { path: '', redirectTo: 'override', pathMatch: 'full' },
      // Replace the police route lazy-loading block with this:
   { 
        path: 'override', 
        loadComponent: () => import('./components/police/override/override.component').then(m => m.PoliceOverride) 
    }
    ]
  },

  // Fallback Catch-all
  { path: '**', redirectTo: 'login' }
];