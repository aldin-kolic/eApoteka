import { Component } from '@angular/core';

/**
 * Postavke (ruta /admin/settings): podaci o apoteci i postavke aplikacije.
 * Stranica je samo "okvir" - svaka forma je zasebna komponenta (npr. app-pharmacy-form).
 * Lični podaci i lozinka su na stranici "Moj profil" (/admin/profile).
 */
@Component({
  selector: 'app-admin-settings',
  standalone: false,
  templateUrl: './admin-settings.component.html',
  styleUrl: './admin-settings.component.scss',
})
export class AdminSettingsComponent {}
