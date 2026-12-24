import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

import { DoctorLayoutComponent } from './doctor-layout/doctor-layout.component';
import { MyProfileComponent } from '../account/my-profile/my-profile.component';
import { PatientsListComponent } from './patients/patients-list/patients-list.component';
import { PatientUpsertComponent } from './patients/patient-upsert/patient-upsert.component';
import { PatientDetailsComponent } from './patients/patient-details/patient-details.component';
import { FindingCreateComponent } from './patients/finding-create/finding-create.component';
import { DoctorTherapyRequestsListComponent } from './therapy-requests/doctor-therapy-requests-list/doctor-therapy-requests-list.component';
import { TherapyRequestDetailsComponent } from './therapy-requests/therapy-request-details/therapy-request-details.component';
import { TherapyWizardComponent } from './therapies/therapy-wizard/therapy-wizard.component';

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
      // ZAHTJEVI ZA TERAPIJU
      {
        path: 'therapy-requests',
        component: DoctorTherapyRequestsListComponent,
      },
      {
        path: 'therapy-requests/:id',
        component: TherapyRequestDetailsComponent,
      },
      // PROPISIVANJE TERAPIJE (wizard)
      {
        path: 'therapies/new',
        component: TherapyWizardComponent,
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
