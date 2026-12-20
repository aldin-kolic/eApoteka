import { NgModule } from '@angular/core';

import { DoctorRoutingModule } from './doctor-routing-module';
import { DoctorLayoutComponent } from './doctor-layout/doctor-layout.component';

import { SharedModule } from '../shared/shared-module';
import { AccountModule } from '../account/account-module';


@NgModule({
  declarations: [
    DoctorLayoutComponent,
  ],
  imports: [
    DoctorRoutingModule,
    SharedModule,
    // "Moj profil" (/doctor/profile) – ista stranica kao /client/profile
    AccountModule,
  ]
})
export class DoctorModule { }
