import { Routes } from '@angular/router';

export const HOME_ROUTES: Routes = [
  {
    path: 'customers',
    loadComponent: () =>
      import('./customers.component/customers.component')
        .then(c => c.CustomersComponent)
  },
  {
    path: 'orders',
    loadComponent: () =>
      import('./orders.component/orders.component')
        .then(c => c.OrdersComponent)
  },
  {
    path: 'reports',
    loadComponent: () =>
      import('./reports.component/reports.component')
        .then(c => c.ReportsComponent)
  }
];