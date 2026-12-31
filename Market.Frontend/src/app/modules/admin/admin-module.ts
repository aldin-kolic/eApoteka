import {NgModule} from '@angular/core';

import {AdminRoutingModule} from './admin-routing-module';
import {AdminLayoutComponent} from './admin-layout/admin-layout.component';

import {SharedModule} from '../shared/shared-module';
import {AccountModule} from '../account/account-module';
import { ExchangeRatesComponent } from './finance/exchange-rates/exchange-rates.component';
import { AdminSettingsComponent } from './admin-settings/admin-settings.component';
import { MedicinesListComponent } from './medicines/medicines-list/medicines-list.component';
import { MedicineUpsertComponent } from './medicines/medicine-upsert/medicine-upsert.component';
import { UsersListComponent } from './users/users-list/users-list.component';
import { UserUpsertComponent } from './users/user-upsert/user-upsert.component';
import { BackgroundJobsComponent } from './background-jobs/background-jobs.component';
import { PharmacyFormComponent } from './admin-settings/pharmacy-form/pharmacy-form.component';
import { AppSettingsFormComponent } from './admin-settings/app-settings-form/app-settings-form.component';


@NgModule({
  declarations: [   
    AdminLayoutComponent,
    ExchangeRatesComponent,
    AdminSettingsComponent,
    MedicinesListComponent,
    MedicineUpsertComponent,
    UsersListComponent,
    UserUpsertComponent,
    PharmacyFormComponent,
    AppSettingsFormComponent,
    BackgroundJobsComponent,
  ],
  imports: [
    AdminRoutingModule,
    SharedModule,
    // "Moj profil" (/admin/profile) – ista stranica kao /client/profile
    AccountModule,
  ]
})
export class AdminModule { }
