import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

import { DoctorLayoutComponent } from './doctor-layout/doctor-layout.component';
import { MyProfileComponent } from '../account/my-profile/my-profile.component';
import { PatientsListComponent } from './patients/patients-list/patients-list.component';

const routes: Routes = [
  {
    path: '',
    component: DoctorLayoutComponent,
    children: [
      // PACIJENTI
      {
        path: 'patients',
        component: PatientsListComponent,
      },
      // MOJ PROFIL (ista stranica kao /client/profile, deklarisana u AccountModule)
      {
        path: 'profile',
        component: MyProfileComponent,
      },
      {
        path: '',
        redirectTo: 'patients',
        pathMatch: 'full',
      },
    ],
  },
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class DoctorRoutingModule { }
