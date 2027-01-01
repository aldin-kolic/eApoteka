import { Component, inject } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';
import { AuthFacadeService } from '../../../core/services/auth/auth-facade.service';
import { UnreadNotificationsService } from '../../shared/services/unread-notifications.service';

/**
 * Okvir farmaceutskog modula: sidebar s menijem, izbor jezika i <router-outlet> za stranice.
 * Isti obrazac kao DoctorLayoutComponent.
 */
@Component({
  selector: 'app-pharmacist-layout',
  standalone: false,
  templateUrl: './pharmacist-layout.component.html',
  // Isti izgled kao admin panel: koristimo njegov SCSS umjesto da kopiramo 500+ linija.
  styleUrl: '../../admin/admin-layout/admin-layout.component.scss'
})
export class PharmacistLayoutComponent {
  private translate = inject(TranslateService);
  auth = inject(AuthFacadeService);
  readonly unreadCount = inject(UnreadNotificationsService).count;

  currentLang: string;

  languages = [
    { code: 'bs', name: 'Bosanski', flag: '🇧🇦' },
    { code: 'en', name: 'English', flag: '🇬🇧' }
  ];

  constructor() {
    this.currentLang = this.translate.currentLang || 'bs';
  }

  switchLanguage(langCode: string): void {
    this.currentLang = langCode;
    this.translate.use(langCode);
    localStorage.setItem('language', langCode);
  }

  getCurrentLanguage() {
    return this.languages.find(lang => lang.code === this.currentLang);
  }
}
