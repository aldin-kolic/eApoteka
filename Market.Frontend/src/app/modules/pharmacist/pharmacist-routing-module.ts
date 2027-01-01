import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

import { PharmacistLayoutComponent } from './pharmacist-layout/pharmacist-layout.component';
import { MyProfileComponent } from '../account/my-profile/my-profile.component';
import { NotificationsComponent } from '../notifications/notifications/notifications.component';
import { StockMedicinesComponent } from './stock/stock-medicines/stock-medicines.component';
import { BatchesListComponent } from './batches/batches-list/batches-list.component';
import { BatchCreateComponent } from './batches/batch-create/batch-create.component';
import { DispensingComponent } from './dispensing/dispensing.component';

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
      // SERIJE (?medicineId= filtrira po lijeku / unaprijed odabere lijek u formi)
      {
        path: 'batches',
        component: BatchesListComponent,
      },
      {
        path: 'batches/new',
        component: BatchCreateComponent,
      },
      // OBAVIJESTI O LAGERU (ista stranica kao /client/notifications, deklarisana u NotificationsModule)
      {
        path: 'notifications',
        component: NotificationsComponent,
      },
      // IZDAVANJE (pronalazak pacijenta po JMBG-u ili QR kodu terapije)
      {
        path: 'dispensing',
        component: DispensingComponent,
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
