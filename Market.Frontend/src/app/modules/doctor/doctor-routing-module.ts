import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

import { DoctorLayoutComponent } from './doctor-layout/doctor-layout.component';
import { MyProfileComponent } from '../account/my-profile/my-profile.component';
import { PatientsListComponent } from './patients/patients-list/patients-list.component';
import { PatientUpsertComponent } from './patients/patient-upsert/patient-upsert.component';
import { PatientDetailsComponent } from './patients/patient-details/patient-details.component';
import { FindingCreateComponent } from './patients/finding-create/finding-create.component';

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
      // 'new' prije ':id/edit' (ovdje se ne bi sudarile, ali staticna ruta ide prva - navika)
      {
        path: 'patients/new',
        component: PatientUpsertComponent,
      },
      {
        path: 'patients/:id/edit',
        component: PatientUpsertComponent,
      },
      // KARTON PACIJENTA - POSLIJE 'patients/new' (inace bi se "new" shvatilo kao :id)
      {
        path: 'patients/:id',
        component: PatientDetailsComponent,
      },
      // NOVI NALAZ (nalaz uvijek pripada pacijentu -> ruta ispod pacijenta)
      {
        path: 'patients/:id/findings/new',
        component: FindingCreateComponent,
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
