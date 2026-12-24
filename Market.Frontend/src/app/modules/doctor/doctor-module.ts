import { NgModule } from '@angular/core';

import { DoctorRoutingModule } from './doctor-routing-module';
import { DoctorLayoutComponent } from './doctor-layout/doctor-layout.component';
import { PatientsListComponent } from './patients/patients-list/patients-list.component';
import { PatientUpsertComponent } from './patients/patient-upsert/patient-upsert.component';
import { PatientDetailsComponent } from './patients/patient-details/patient-details.component';
import { FindingCreateComponent } from './patients/finding-create/finding-create.component';
import { PatientFindingsComponent } from './patients/patient-findings/patient-findings.component';
import { PatientTherapiesComponent } from './patients/patient-therapies/patient-therapies.component';
import { DoctorTherapyRequestsListComponent } from './therapy-requests/doctor-therapy-requests-list/doctor-therapy-requests-list.component';
import { TherapyRequestDetailsComponent } from './therapy-requests/therapy-request-details/therapy-request-details.component';
import { TherapyWizardComponent } from './therapies/therapy-wizard/therapy-wizard.component';

import { SharedModule } from '../shared/shared-module';
import { AccountModule } from '../account/account-module';


@NgModule({
  declarations: [
    DoctorLayoutComponent,
    PatientsListComponent,
    PatientUpsertComponent,
    PatientDetailsComponent,
    FindingCreateComponent,
    PatientFindingsComponent,
    PatientTherapiesComponent,
    DoctorTherapyRequestsListComponent,
    TherapyRequestDetailsComponent,
    TherapyWizardComponent,
  ],
  imports: [
    DoctorRoutingModule,
    SharedModule,
    // "Moj profil" (/doctor/profile) – ista stranica kao /client/profile
    AccountModule,
  ]
})
export class DoctorModule { }
