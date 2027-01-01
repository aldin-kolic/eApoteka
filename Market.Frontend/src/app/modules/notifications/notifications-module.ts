import { NgModule } from '@angular/core';
import { SharedModule } from '../shared/shared-module';
import { NotificationsComponent } from './notifications/notifications.component';

/**
 * Stranica obavijesti za pacijenta (/client/notifications) i farmaceuta (/pharmacist/notifications).
 * Zaseban modul iz istog razloga kao AccountModule: komponenta smije biti deklarisana samo u jednom modulu,
 * a u SharedModule bi završila u početnom bundleu. Ruta je u routing modulu svake uloge.
 */
@NgModule({
  declarations: [NotificationsComponent],
  imports: [SharedModule],
  exports: [NotificationsComponent]
})
export class NotificationsModule {}
