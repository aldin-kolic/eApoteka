import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

import { DoctorLayoutComponent } from './doctor-layout/doctor-layout.component';
import { MyProfileComponent } from '../account/my-profile/my-profile.component';

const routes: Routes = [
  {
    path: '',
    component: DoctorLayoutComponent,
    children: [
      // MOJ PROFIL (ista stranica kao /client/profile, deklarisana u AccountModule)
      {
        path: 'profile',
        component: MyProfileComponent,
      },
      {
        path: '',
        redirectTo: 'profile',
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
