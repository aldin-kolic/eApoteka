import { Component, inject } from '@angular/core';
import { FormControl, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { ListDispensingsQueryDto } from '../../../../api-services/dispensings/dispensings-api.model';

/** Potvrda storna: sta se vraca na lager i koliko novca pacijentu. Vraca razlog samo na "Storniraj". */
@Component({
  selector: 'app-dispensing-cancel-dialog',
  standalone: false,
  templateUrl: './dispensing-cancel-dialog.component.html',
  styleUrl: './dispensing-cancel-dialog.component.scss',
})
export class DispensingCancelDialogComponent {
  private dialogRef = inject<MatDialogRef<DispensingCancelDialogComponent, string>>(MatDialogRef);
  readonly dispensing = inject<ListDispensingsQueryDto>(MAT_DIALOG_DATA);

  protected readonly reasonMaxLength = 500;
  protected readonly reason = new FormControl('', {
    nonNullable: true,
    validators: [Validators.required, Validators.pattern(/\S/), Validators.maxLength(this.reasonMaxLength)],
  });

  protected confirm(): void {
    if (this.reason.invalid) {
      this.reason.markAsTouched();
      return;
    }
    this.dialogRef.close(this.reason.value.trim());
  }
}
