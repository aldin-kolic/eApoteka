import { Component, inject } from '@angular/core';
import { MAT_DIALOG_DATA } from '@angular/material/dialog';

export interface DispensingConfirmData {
  patientName: string;
  lines: { name: string; quantity: number; offList: boolean; amount: number }[];
  /** Koliko pacijent placa, u KM. */
  total: number;
}

/** Potvrda prije izdavanja: kome i sta se izdaje. Zatvara se sa true samo na "Izdaj". */
@Component({
  selector: 'app-dispensing-confirm-dialog',
  standalone: false,
  templateUrl: './dispensing-confirm-dialog.component.html',
  styleUrl: './dispensing-confirm-dialog.component.scss',
})
export class DispensingConfirmDialogComponent {
  readonly data = inject<DispensingConfirmData>(MAT_DIALOG_DATA);
}
