import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

import { PharmacistLayoutComponent } from './pharmacist-layout/pharmacist-layout.component';
import { MyProfileComponent } from '../account/my-profile/my-profile.component';
import { StockMedicinesComponent } from './stock/stock-medicines/stock-medicines.component';

const routes: Routes = [
  {
    path: '',
    component: PharmacistLayoutComponent,
    children: [
      // STANJE PO LIJEKU
      {
        path: 'stock',
        component: StockMedicinesComponent,
      },
      // MOJ PROFIL (ista stranica kao /client/profile, deklarisana u AccountModule)
      {
        path: 'profile',
        component: MyProfileComponent,
      },
      {
        path: '',
        redirectTo: 'stock',
        pathMatch: 'full',
      },
    ],
  },
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class PharmacistRoutingModule { }
