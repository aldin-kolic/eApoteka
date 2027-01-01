import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { ClientLayoutComponent } from './client-layout/client-layout.component';
import { ClientHomeComponent } from './client-home/client-home.component';
import { MyProfileComponent } from '../account/my-profile/my-profile.component';
import { TherapyRequestsListComponent } from './therapy-requests/therapy-requests-list/therapy-requests-list.component';
import { TherapyRequestCreateComponent } from './therapy-requests/therapy-request-create/therapy-request-create.component';
import { MyTherapiesComponent } from './my-therapies/my-therapies.component';
import { NotificationsComponent } from '../notifications/notifications/notifications.component';
import { myAuthData, myAuthGuard } from '../../core/guards/my-auth-guard';

// Rute ispod /client (guard u app-routing-module.ts: bilo koji prijavljeni korisnik)
const routes: Routes = [
  {
    path: '',
    component: ClientLayoutComponent,
    children: [
      // default → /client
      { path: '', component: ClientHomeComponent, pathMatch: 'full' },
      // ista stranica kao /admin/profile (deklarisana u AccountModule)
      { path: 'profile', component: MyProfileComponent },
      // samo pacijent (/client otvara svaki prijavljeni, zato ovdje jos jedan guard)
      {
        path: 'therapy-requests',
        canActivate: [myAuthGuard],
        data: myAuthData({ requirePatient: true }),
        children: [
          { path: '', component: TherapyRequestsListComponent, pathMatch: 'full' },
          { path: 'new', component: TherapyRequestCreateComponent },
        ]
      },
      {
        path: 'therapies',
        component: MyTherapiesComponent,
        canActivate: [myAuthGuard],
        data: myAuthData({ requirePatient: true })
      },
      {
        path: 'notifications',
        component: NotificationsComponent,
        canActivate: [myAuthGuard],
        data: myAuthData({ requirePatient: true })
      },
    ]
  }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class ClientRoutingModule { }
