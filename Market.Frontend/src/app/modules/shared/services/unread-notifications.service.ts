import { computed, effect, inject, Injectable, signal } from '@angular/core';
import { catchError, EMPTY, merge, Subject, switchMap, timer } from 'rxjs';
import { NotificationsApiService } from '../../../api-services/notifications/notifications-api.service';
import { CurrentUserService } from '../../../core/services/auth/current-user.service';

const REFRESH_INTERVAL_MS = 60_000;

/**
 * Broj nepročitanih obavijesti prijavljenog pacijenta ili farmaceuta (ostale uloge ih ne dobijaju).
 * Jedan servis za cijelu aplikaciju: zvonce u headeru, meni farmaceuta i stranica obavijesti čitaju isti signal.
 */
@Injectable({ providedIn: 'root' })
export class UnreadNotificationsService {
  private api = inject(NotificationsApiService);
  private currentUser = inject(CurrentUserService);

  private readonly refreshRequested = new Subject<void>();
  private readonly _count = signal(0);

  readonly count = this._count.asReadonly();

  // Samo Id, a ne cijeli korisnik: obnova tokena pravi novi objekat istog korisnika,
  // a zbog nje osvježavanje ne treba kretati iznova
  private readonly recipientUserId = computed(() => {
    const user = this.currentUser.currentUser();
    return user?.isPatient || user?.isPharmacist ? user.userId : null;
  });

  constructor() {
    // Pokreće se na prijavu, odjavu i promjenu naloga
    effect((onCleanup) => {
      const userId = this.recipientUserId();
      this._count.set(0);

      if (userId === null) {
        return;
      }

      const subscription = merge(timer(0, REFRESH_INTERVAL_MS), this.refreshRequested)
        .pipe(
          // Greška se hvata unutar switchMap-a: jedan neuspio poziv ne smije ugasiti tajmer
          switchMap(() => this.api.getUnreadCount().pipe(catchError(() => EMPTY)))
        )
        .subscribe((response) => this._count.set(response.count));

      onCleanup(() => subscription.unsubscribe());
    });
  }

  /** Učitaj broj odmah, bez čekanja na sljedeći minut (npr. poslije označavanja). */
  refresh(): void {
    this.refreshRequested.next();
  }
}
