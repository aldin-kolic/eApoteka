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

  /** Pravilo: admin > doktor > farmaceut > ostali → client */
  getDefaultRoute(): string {
    const user = this.snapshot;
    // Redoslijed: admin -> doktor -> farmaceut -> pacijent (uloga s najvise ovlasti ima prednost).
    // Doktor ima svoj modul (/doctor, #7), farmaceut svoj (/pharmacist, #9); pacijent ide na /client.
    if (!user) return '/auth/login';

    if (user.isAdmin) return '/admin';
    if (user.isDoctor) return '/doctor';
    if (user.isPharmacist) return '/pharmacist';
    return '/client';
  }
}
