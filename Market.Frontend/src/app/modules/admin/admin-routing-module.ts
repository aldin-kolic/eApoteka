import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

import { AdminLayoutComponent } from './admin-layout/admin-layout.component';
import {MyProfileComponent} from '../account/my-profile/my-profile.component';
import {AdminSettingsComponent} from './admin-settings/admin-settings.component';
import {ExchangeRatesComponent} from './finance/exchange-rates/exchange-rates.component';
import {MedicinesListComponent} from './medicines/medicines-list/medicines-list.component';
import {MedicineUpsertComponent} from './medicines/medicine-upsert/medicine-upsert.component';
import {UsersListComponent} from './users/users-list/users-list.component';
import {UserUpsertComponent} from './users/user-upsert/user-upsert.component';
import {BackgroundJobsComponent} from './background-jobs/background-jobs.component';


const routes: Routes = [
  {
    path: '',
    component: AdminLayoutComponent,
    children: [
      // USERS
      {
        path: 'users',
        component: UsersListComponent,
      },
      {
        path: 'users/new',
        component: UserUpsertComponent,
      },
      {
        path: 'users/:id/edit',
        component: UserUpsertComponent,
      },
      // MEDICINES
      {
        path: 'medicines',
        component: MedicinesListComponent,
      },
      {
        path: 'medicines/new',
        component: MedicineUpsertComponent,
      },
      {
        path: 'medicines/:id/edit',
        component: MedicineUpsertComponent,
      },
      // FINANCE
      {
        path: 'exchange-rates',
        component: ExchangeRatesComponent,
      },

      // POZADINSKI PROCES (dnevna provjera zaliha)
      {
        path: 'background-jobs',
        component: BackgroundJobsComponent,
      },

      // POSTAVKE APLIKACIJE (prazna stranica – ovdje idu postavke vaše aplikacije)
      {
        path: 'settings',
        component: AdminSettingsComponent,
      },

      // MOJ PROFIL (ista stranica kao /client/profile, deklarisana u AccountModule)
      {
        path: 'profile',
        component: MyProfileComponent,
      },

      {
        path: '',
        redirectTo: 'exchange-rates',
        pathMatch: 'full',
      },
    ],
  },
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule],
})
export class AdminRoutingModule {}
