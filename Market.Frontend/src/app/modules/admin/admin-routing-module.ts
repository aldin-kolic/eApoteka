import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

import { AdminLayoutComponent } from './admin-layout/admin-layout.component';
import {MyProfileComponent} from '../account/my-profile/my-profile.component';
import {AdminSettingsComponent} from './admin-settings/admin-settings.component';
import {ExchangeRatesComponent} from './finance/exchange-rates/exchange-rates.component';
import {MedicinesListComponent} from './medicines/medicines-list/medicines-list.component';
import {MedicineUpsertComponent} from './medicines/medicine-upsert/medicine-upsert.component';
import {UsersListComponent} from './users/users-list/users-list.component';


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
