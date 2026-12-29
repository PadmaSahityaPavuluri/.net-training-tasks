
import { Routes } from '@angular/router';

import { Login } from './components/login/login';
import { AdminDashboard } from './components/admin-dashboard/admin-dashboard';
import { EmployeeDashboard } from './components/employee-dashboard/employee-dashboard';
import { EmployeeList } from './components/employee-list/employee-list';
import { Unauthorized } from './components/unauthorized/unauthorized';

import { AuthGuard } from './guards/auth-guard';
import { RoleGuard } from './guards/role-guard';

export const routes: Routes = [

  { path: 'login', component: Login },

  {
    path: 'admin/dashboard',
    component: AdminDashboard,
    canActivate: [AuthGuard, RoleGuard],
    data: { role: 'ADMIN' }
  },

  {
    path: 'admin/employees',
    component: EmployeeList,
    canActivate: [AuthGuard, RoleGuard],
    data: { role: 'ADMIN' }
  },

  {
    path: 'employee/dashboard',
    component: EmployeeDashboard,
    canActivate: [AuthGuard, RoleGuard],
    data: { role: 'EMPLOYEE' }
  },

  { path: 'unauthorized', component: Unauthorized },

  { path: '', redirectTo: 'login', pathMatch: 'full' },

  { path: '**', redirectTo: 'login' }

];
