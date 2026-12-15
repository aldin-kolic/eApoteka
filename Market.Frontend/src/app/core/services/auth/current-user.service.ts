// src/app/core/services/auth/current-user.service.ts
import { Injectable, inject, computed } from '@angular/core';
import { AuthFacadeService } from './auth-facade.service';

@Injectable({ providedIn: 'root' })
export class CurrentUserService {
  private auth = inject(AuthFacadeService);

  /** Signal koji UI može čitati (readonly) */
  currentUser = computed(() => this.auth.currentUser());

  isAuthenticated = computed(() => this.auth.isAuthenticated());
  isAdmin = computed(() => this.auth.isAdmin());
  isDoctor = computed(() => this.auth.isDoctor());
  isPharmacist = computed(() => this.auth.isPharmacist());
  isPatient = computed(() => this.auth.isPatient());

  get snapshot() {
    return this.auth.currentUser();
  }

  /** Pravilo: admin > ostali → client */
  getDefaultRoute(): string {
    const user = this.snapshot;
    // Redoslijed: admin -> doktor -> farmaceut -> pacijent (uloga s najvise ovlasti ima prednost).
    // Doktor i farmaceut zasad idu na /client; svoje module dobijaju u #7 i #9.
    if (!user) return '/auth/login';

    if (user.isAdmin) return '/admin';
    return '/client';
  }
}
