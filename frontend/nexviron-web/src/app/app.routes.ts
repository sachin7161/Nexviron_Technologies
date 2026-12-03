
import { Routes } from '@angular/router';

import { adminGuard } from './core/auth/auth.guard';

export const routes: Routes = [
  // Admin Login - without Admin Layout
  {
    path: 'admin/login',
    loadComponent: () =>
      import('./features/admin/login/login')
        .then(m => m.Login)
  },

  // Public Website
  {
    path: '',
    loadComponent: () =>
      import('./layouts/public-layout/public-layout')
        .then(m => m.PublicLayout),

    children: [
      {
        path: '',
        loadComponent: () =>
          import('./features/public/home/home')
            .then(m => m.Home)
      },
      {
        path: 'about',
        loadComponent: () =>
          import('./features/public/about/about')
            .then(m => m.About)
      },
      {
        path: 'services',
        loadComponent: () =>
          import('./features/public/services/services')
            .then(m => m.Services)
      },
      {
        path: 'projects',
        loadComponent: () =>
          import('./features/public/projects/projects')
            .then(m => m.Projects)
      },
      {
        path: 'technologies',
        loadComponent: () =>
          import('./features/public/technologies/technologies')
            .then(m => m.Technologies)
      },
      {
        path: 'team',
        loadComponent: () =>
          import('./features/public/team/team')
            .then(m => m.Team)
      },
      {
        path: 'careers',
        loadComponent: () =>
          import('./features/public/career/career')
            .then(m => m.Career)
      },
      {
  path: 'careers/:slug',
  loadComponent: () =>
    import('./features/public/career/career')
      .then(m => m.Career)
},
      {
        path: 'contact',
        loadComponent: () =>
          import('./features/public/contact/contact')
            .then(m => m.Contact)
      }
    ]
  },

  // Admin Panel
  {
    path: 'admin',
    loadComponent: () =>
      import('./layouts/admin-layout/admin-layout')
        .then(m => m.AdminLayout),

    children: [
      // Admin Dashboard
      {
        path: 'dashboard',
        canActivate: [adminGuard],
        loadComponent: () =>
          import('./features/admin/dashboard/dashboard')
            .then(m => m.Dashboard)
      },

      // Admin Services
      {
        path: 'services',
        canActivate: [adminGuard],
        loadComponent: () =>
          import('./features/admin/services/services')
            .then(m => m.AdminServices)
      },

      //Admin Dashboard

      {
  path: 'projects',
  canActivate: [adminGuard],
  loadComponent: () =>
    import('./features/admin/projects/projects')
      .then(m => m.Projects)
},
{
  path: 'technologies',
  canActivate: [adminGuard],
  loadComponent: () =>
    import('./features/admin/technologies/technologies')
      .then(m => m.Technologies)
},

{
  path: 'team-members',
  canActivate: [adminGuard],
  loadComponent: () =>
    import('./features/admin/team-members/team-members')
      .then(m => m.TeamMembers)
},
{
  path: 'testimonials',
  canActivate: [adminGuard],
  loadComponent: () =>
    import('./features/admin/testimonials/testimonials')
      .then(m => m.Testimonials)
},

      // Default admin route
      {
        path: '',
        pathMatch: 'full',
        redirectTo: 'dashboard'
      }
    ]
  },

  // Unknown routes
  {
    path: '**',
    redirectTo: ''
  }
];
