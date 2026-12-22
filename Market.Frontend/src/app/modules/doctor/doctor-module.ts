import { NgModule } from '@angular/core';

import { DoctorRoutingModule } from './doctor-routing-module';
import { DoctorLayoutComponent } from './doctor-layout/doctor-layout.component';
import { PatientsListComponent } from './patients/patients-list/patients-list.component';
import { PatientUpsertComponent } from './patients/patient-upsert/patient-upsert.component';
import { PatientDetailsComponent } from './patients/patient-details/patient-details.component';
import { FindingCreateComponent } from './patients/finding-create/finding-create.component';
import { DoctorTherapyRequestsListComponent } from './therapy-requests/doctor-therapy-requests-list/doctor-therapy-requests-list.component';

import { SharedModule } from '../shared/shared-module';
import { AccountModule } from '../account/account-module';


@NgModule({
  declarations: [
    DoctorLayoutComponent,
    PatientsListComponent,
    PatientUpsertComponent,
    PatientDetailsComponent,
    FindingCreateComponent,
    DoctorTherapyRequestsListComponent,
  ],
  imports: [
    DoctorRoutingModule,
    SharedModule,
    // "Moj profil" (/doctor/profile) – ista stranica kao /client/profile
    AccountModule,
  ]
})
export class DoctorModule { }
