import { Component, inject } from '@angular/core';
import { MAT_DIALOG_DATA } from '@angular/material/dialog';
import { ListMyTherapiesQueryDto } from '../../../../api-services/therapies/therapies-api.model';

/** QR kod terapije koji pacijent pokazuje u apoteci. Backend salje samo tekst, slika se crta ovdje. */
@Component({
  selector: 'app-therapy-qr-dialog',
  standalone: false,
  templateUrl: './therapy-qr-dialog.component.html',
  styleUrl: './therapy-qr-dialog.component.scss',
})
export class TherapyQrDialogComponent {
  readonly therapy = inject<ListMyTherapiesQueryDto>(MAT_DIALOG_DATA);
}
