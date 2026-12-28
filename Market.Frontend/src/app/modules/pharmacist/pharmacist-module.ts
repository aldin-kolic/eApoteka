import { NgModule } from '@angular/core';

import { PharmacistRoutingModule } from './pharmacist-routing-module';
import { PharmacistLayoutComponent } from './pharmacist-layout/pharmacist-layout.component';
import { StockMedicinesComponent } from './stock/stock-medicines/stock-medicines.component';
import { BatchesListComponent } from './batches/batches-list/batches-list.component';
import { BatchCreateComponent } from './batches/batch-create/batch-create.component';
import { DispensingComponent } from './dispensing/dispensing.component';
import { DispensingConfirmDialogComponent } from './dispensing/dispensing-confirm-dialog/dispensing-confirm-dialog.component';
import { DispensingFormComponent } from './dispensing/dispensing-form/dispensing-form.component';

import { SharedModule } from '../shared/shared-module';
import { AccountModule } from '../account/account-module';


@NgModule({
  declarations: [
    PharmacistLayoutComponent,
    StockMedicinesComponent,
    BatchesListComponent,
    BatchCreateComponent,
    DispensingComponent,
    DispensingConfirmDialogComponent,
    DispensingFormComponent,
  ],
  imports: [
    PharmacistRoutingModule,
    SharedModule,
    // "Moj profil" (/pharmacist/profile) – ista stranica kao /client/profile
    AccountModule,
  ]
})
export class PharmacistModule { }
