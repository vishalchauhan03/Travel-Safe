import { Routes } from '@angular/router';
import { HomeComponent } from './components/homepage/homepage.component';
import { LoginComponent } from './components/login/login.component';
import { EmployeeDashboardComponent } from './components/employee-dashboard/employee-dashboard.component';
import { ManagerDashboardComponent } from './components/manager-dashboard/manager-dashboard.component';
import { TravelRequestFormComponent } from './components/travel-request-form/travel-request-form.component';


export const routes: Routes = [

  {   path: '', component: HomeComponent },
  {   path: 'login', component: LoginComponent },
  {   path: 'employee', component: EmployeeDashboardComponent },
  {   path: 'manager', component: ManagerDashboardComponent },
  {   path: 'create-request', component: TravelRequestFormComponent },
  {   path: 'edit-request/:id', component: TravelRequestFormComponent },
  {   path: '**', redirectTo: '' }
];