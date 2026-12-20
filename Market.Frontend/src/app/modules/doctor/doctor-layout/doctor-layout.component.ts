import { Component, inject } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';
import { AuthFacadeService } from '../../../core/services/auth/auth-facade.service';

/**
 * Okvir doktorskog modula: sidebar s menijem, izbor jezika i <router-outlet> za stranice.
 * Pojednostavljena kopija AdminLayoutComponent. Meni ce dobiti jos linkova u #8, #11 i #12.
 */
@Component({
  selector: 'app-doctor-layout',
  standalone: false,
  templateUrl: './doctor-layout.component.html',
  // Isti izgled kao admin panel: koristimo njegov SCSS umjesto da kopiramo 500+ linija.
  styleUrl: '../../admin/admin-layout/admin-layout.component.scss'
})
export class DoctorLayoutComponent {
  private translate = inject(TranslateService);
  auth = inject(AuthFacadeService);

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
