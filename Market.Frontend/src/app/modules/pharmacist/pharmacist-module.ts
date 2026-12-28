import { NgModule } from '@angular/core';

import { PharmacistRoutingModule } from './pharmacist-routing-module';
import { PharmacistLayoutComponent } from './pharmacist-layout/pharmacist-layout.component';
import { StockMedicinesComponent } from './stock/stock-medicines/stock-medicines.component';
import { BatchesListComponent } from './batches/batches-list/batches-list.component';
import { BatchCreateComponent } from './batches/batch-create/batch-create.component';
import { DispensingComponent } from './dispensing/dispensing.component';

import { SharedModule } from '../shared/shared-module';
import { AccountModule } from '../account/account-module';


@NgModule({
  declarations: [
    PharmacistLayoutComponent,
    StockMedicinesComponent,
    BatchesListComponent,
    BatchCreateComponent,
    DispensingComponent,
  ],
  imports: [
    PharmacistRoutingModule,
    SharedModule,
    // "Moj profil" (/pharmacist/profile) – ista stranica kao /client/profile
    AccountModule,
  ]
})
export class PharmacistModule { }
