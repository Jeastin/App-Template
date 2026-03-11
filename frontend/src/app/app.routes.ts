import { Routes } from '@angular/router';
import { MainLayoutComponent } from './core/layout/main-layout.component/main-layout.component';
import { authGuard } from './core/guards/auth.guard';
import { OrdersComponent } from './features/orders.component/orders.component';

export const routes: Routes = [
  {
    path: 'login',
    loadComponent: () =>
      import('./features/auth/pages/login/login')
        .then(c => c.LoginComponent)
  },
  {
    path: 'dashboard',
    canActivate: [authGuard],
    loadChildren: () =>
      import('./features/dashboard/dashboard.routes')
        .then(r => r.DASHBOARD_ROUTES)
  },
  // 🔒 App CON menú
  {
    path: '',
    component: MainLayoutComponent,
    canActivate: [authGuard],
    children: [
      {
        path: 'orders',
        component: OrdersComponent
      },
      {
        path: 'reports',
        loadComponent: () =>
          import('./features/reports.component/reports.component')
            .then(m => m.ReportsComponent)
      },
      {
        path: 'customers',
        loadComponent: () =>
          import('./features/customers.component/customers.component')
            .then(m => m.CustomersComponent)
      },
      {
        path: 'moreOptions',
        loadComponent: () =>
          import('./features/more-options.component/more-options.component')
            .then(m => m.MoreOptionsComponent)
      },
      {
        path: '',
        redirectTo: 'orders',
        pathMatch: 'full'
      }
    ]
  },
  {
    path: '**',
    redirectTo: 'login'
  }
];
