import {NgModule} from '@angular/core';
import {QRCodeComponent} from 'angularx-qrcode';

import {ClientRoutingModule} from './client-routing-module';
import {SharedModule} from '../shared/shared-module';
import {ClientLayoutComponent} from './client-layout/client-layout.component';
import {ClientHomeComponent} from './client-home/client-home.component';
import {TherapyRequestsListComponent} from './therapy-requests/therapy-requests-list/therapy-requests-list.component';
import {TherapyRequestCreateComponent} from './therapy-requests/therapy-request-create/therapy-request-create.component';
import {MyTherapiesComponent} from './my-therapies/my-therapies.component';
import {TherapyQrDialogComponent} from './my-therapies/therapy-qr-dialog/therapy-qr-dialog.component';
import {AccountModule} from '../account/account-module';
import {NotificationsModule} from '../notifications/notifications-module';


@NgModule({
  declarations: [
    ClientLayoutComponent,
    ClientHomeComponent,
    TherapyRequestsListComponent,
    TherapyRequestCreateComponent,
    MyTherapiesComponent,
    TherapyQrDialogComponent,
  ],
  imports: [
    SharedModule,
    ClientRoutingModule,
    QRCodeComponent,
    // "Moj profil" (/client/profile) – ista stranica kao /admin/profile
    AccountModule,
    // Obavijesti (/client/notifications) – ista stranica kao /pharmacist/notifications
    NotificationsModule
  ]
})
export class ClientModule { }
