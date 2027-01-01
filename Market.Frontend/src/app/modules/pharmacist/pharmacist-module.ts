import { NgModule } from '@angular/core';

import { PharmacistRoutingModule } from './pharmacist-routing-module';
import { PharmacistLayoutComponent } from './pharmacist-layout/pharmacist-layout.component';
import { StockMedicinesComponent } from './stock/stock-medicines/stock-medicines.component';
import { BatchesListComponent } from './batches/batches-list/batches-list.component';
import { BatchCreateComponent } from './batches/batch-create/batch-create.component';
import { DispensingComponent } from './dispensing/dispensing.component';
import { DispensingCancelDialogComponent } from './dispensing/dispensing-cancel-dialog/dispensing-cancel-dialog.component';
import { DispensingConfirmDialogComponent } from './dispensing/dispensing-confirm-dialog/dispensing-confirm-dialog.component';
import { DispensingFormComponent } from './dispensing/dispensing-form/dispensing-form.component';
import { PatientDispensingsComponent } from './dispensing/patient-dispensings/patient-dispensings.component';

import { SharedModule } from '../shared/shared-module';
import { AccountModule } from '../account/account-module';
import { NotificationsModule } from '../notifications/notifications-module';


@NgModule({
  declarations: [
    PharmacistLayoutComponent,
    StockMedicinesComponent,
    BatchesListComponent,
    BatchCreateComponent,
    DispensingComponent,
    DispensingCancelDialogComponent,
    DispensingConfirmDialogComponent,
    DispensingFormComponent,
    PatientDispensingsComponent,
  ],
  imports: [
    PharmacistRoutingModule,
    SharedModule,
    // "Moj profil" (/pharmacist/profile) – ista stranica kao /client/profile
    AccountModule,
    // Obavijesti (/pharmacist/notifications) – ista stranica kao /client/notifications
    NotificationsModule,
  ]
})
export class PharmacistModule { }
