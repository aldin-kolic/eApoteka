import { HttpErrorResponse } from '@angular/common/http';
import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { filter } from 'rxjs';
import { GetTherapyRequestByIdQueryDto } from '../../../../api-services/therapy-requests/therapy-requests-api.model';
import { TherapyRequestsApiService } from '../../../../api-services/therapy-requests/therapy-requests-api.service';
import { applyServerErrors } from '../../../../core/forms/server-errors';
import { getErrorMessage } from '../../../../core/interceptors/error-logging-interceptor.service';
import { ToasterService } from '../../../../core/services/toaster.service';
import { DialogButton } from '../../../shared/models/dialog-config.model';
import { DialogHelperService } from '../../../shared/services/dialog-helper.service';
import { THERAPY_REQUEST_STATUS_CLASSES } from '../../../shared/therapy-request-status';

/**
 * Jedan zahtjev za terapiju (/doctor/therapy-requests/:id): zahtjev, pacijent i njegovi nalazi.
 * Dok je zahtjev na cekanju (Pending), doktor ga moze prihvatiti ili odbiti uz obavezan razlog.
 */
@Component({
  selector: 'app-therapy-request-details',
  standalone: false,
  templateUrl: './therapy-request-details.component.html',
  styleUrl: './therapy-request-details.component.scss',
})
export class TherapyRequestDetailsComponent implements OnInit {
  private api = inject(TherapyRequestsApiService);
  private route = inject(ActivatedRoute);
  private dialogHelper = inject(DialogHelperService);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);
  private destroyRef = inject(DestroyRef);

  private id!: number;
  request: GetTherapyRequestByIdQueryDto | null = null;
  loadError: string | null = null;

  /** Prihvatanje/odbijanje je u toku -> dugmad su iskljucena. */
  isSaving = false;
  actionError: string | null = null;

  /** Isto ogranicenje kao na backendu (TherapyRequestEntity.Constraints.DoctorCommentMaxLength). */
  readonly reasonMaxLength = 1000;
  isRejecting = false;
  readonly rejectForm = new FormGroup({
    // /\S/ = bar jedan znak koji nije razmak (backend odbija razlog od samih razmaka)
    reason: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.pattern(/\S/), Validators.maxLength(this.reasonMaxLength)] })
  });

  ngOnInit(): void {
    this.id = Number(this.route.snapshot.paramMap.get('id'));
    this.load();
  }

  get statusClass(): string {
    return this.request ? THERAPY_REQUEST_STATUS_CLASSES[this.request.status] : '';
  }

  load(): void {
    this.loadError = null;

    this.api
      .getById(this.id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (request) => (this.request = request),
        error: (err) => {
          this.request = null;
          this.loadError = getErrorMessage(err);
        }
      });
  }

  approve(): void {
    this.dialogHelper
      .confirm('THERAPY_REQUESTS.PROCESSING.APPROVE_TITLE', 'THERAPY_REQUESTS.PROCESSING.APPROVE_MESSAGE', {
        patient: this.request!.patientName,
        medicine: this.request!.medicineName
      })
      .pipe(
        // "Ne" / zatvaranje dijaloga -> nista se ne salje
        filter((result) => result?.button === DialogButton.YES),
        takeUntilDestroyed(this.destroyRef)
      )
      .subscribe(() => {
        this.startSaving();
        this.api.approve(this.id).subscribe({
          next: () => this.onProcessed('THERAPY_REQUESTS.PROCESSING.APPROVED'),
          error: (err) => this.onError(err)
        });
      });
  }

  openReject(): void {
    this.actionError = null;
    this.rejectForm.reset();
    this.isRejecting = true;
  }

  reject(): void {
    this.rejectForm.markAllAsTouched();
    if (this.rejectForm.invalid) {
      return;
    }

    this.startSaving();
    this.api.reject(this.id, { reason: this.rejectForm.getRawValue().reason.trim() }).subscribe({
      next: () => this.onProcessed('THERAPY_REQUESTS.PROCESSING.REJECTED'),
      error: (err) => this.onError(err)
    });
  }

  private startSaving(): void {
    this.isSaving = true;
    this.actionError = null;
  }

  private onProcessed(messageKey: string): void {
    this.toaster.success(this.translate.instant(messageKey));
    this.isSaving = false;
    this.isRejecting = false;
    // ostajemo na stranici: ucitaj novi status (i razlog)
    this.load();
  }

  private onError(err: HttpErrorResponse): void {
    this.isSaving = false;

    // 409: zahtjev je u medjuvremenu obradjen (npr. u drugom tabu) -> poruka i stvarno stanje
    if (err.status === 409) {
      this.toaster.error(getErrorMessage(err));
      this.isRejecting = false;
      this.load();
      return;
    }

    // 400 -> greska uz polje za razlog; ostalo -> poruka iznad dugmadi
    this.actionError = applyServerErrors(this.rejectForm, err);
  }
}
