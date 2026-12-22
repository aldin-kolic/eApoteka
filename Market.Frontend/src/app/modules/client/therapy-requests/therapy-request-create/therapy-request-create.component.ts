import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { LookupMedicinesQueryDto, LookupMedicinesRequest } from '../../../../api-services/medicines/medicines-api.model';
import { MedicinesApiService } from '../../../../api-services/medicines/medicines-api.service';
import { TherapyRequestsApiService } from '../../../../api-services/therapy-requests/therapy-requests-api.service';
import { BaseFormComponent } from '../../../../core/components/base-classes/base-form-component';
import { applyServerErrors } from '../../../../core/forms/server-errors';
import { getErrorMessage } from '../../../../core/interceptors/error-logging-interceptor.service';
import { ToasterService } from '../../../../core/services/toaster.service';
import { displayLookupMedicine, MedicineLookup, parseMedicineId } from '../../../shared/medicine-lookup';

interface TherapyRequestForm {
  medicine: FormControl<LookupMedicinesQueryDto | null>;
  note: FormControl<string>;
}

/**
 * Novi zahtjev za terapiju (/client/therapy-requests/new).
 * Uz ?medicineId=5 lijek je unaprijed odabran ("Posalji novi" kod odbijenog zahtjeva).
 */
@Component({
  selector: 'app-therapy-request-create',
  standalone: false,
  templateUrl: './therapy-request-create.component.html',
  styleUrl: './therapy-request-create.component.scss',
})
export class TherapyRequestCreateComponent
  extends BaseFormComponent<LookupMedicinesQueryDto, FormGroup<TherapyRequestForm>> implements OnInit {
  private api = inject(TherapyRequestsApiService);
  private medicinesApi = inject(MedicinesApiService);
  private router = inject(Router);
  private route = inject(ActivatedRoute);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);
  private destroyRef = inject(DestroyRef);

  /** Isto ogranicenje kao na backendu (TherapyRequestEntity.Constraints). */
  protected readonly noteMaxLength = 1000;
  protected readonly medicineLookup = new MedicineLookup(this.medicinesApi);
  protected readonly displayMedicine = displayLookupMedicine;
  private medicineId: number | null = null;

  ngOnInit(): void {
    this.medicineId = parseMedicineId(this.route.snapshot.queryParamMap.get('medicineId'));

    this.form = new FormGroup<TherapyRequestForm>({
      medicine: new FormControl<LookupMedicinesQueryDto | null>(null, { validators: [Validators.required] }),
      // /\S/ = bar jedan znak koji nije razmak (backend odbija poruku od samih razmaka)
      note: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.pattern(/\S/), Validators.maxLength(this.noteMaxLength)] })
    });

    this.initForm(false);
    if (this.medicineId !== null) {
      this.loadData();
    }
  }

  /** Unaprijed odabran lijek (iz URL-a). */
  protected loadData(): void {
    const request = new LookupMedicinesRequest();
    request.medicineId = this.medicineId;
    this.medicinesApi
      .lookup(request)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (page) => this.form.controls.medicine.setValue(page.items[0] ?? null),
        error: (err) => this.stopLoading(getErrorMessage(err))
      });
  }

  protected save(): void {
    const value = this.form.getRawValue();

    this.startLoading();
    this.api.create({ medicineId: value.medicine!.id, note: value.note.trim() }).subscribe({
      next: () => {
        this.toaster.success(this.translate.instant('THERAPY_REQUESTS.FORM.CREATED'));
        this.router.navigate(['/client/therapy-requests']);
      },
      // 400 -> greske uz polja; 409 (vec ima zahtjev na cekanju / nalog bez kartona) i 404 -> banner
      error: (err) => this.stopLoading(applyServerErrors(this.form, err))
    });
  }
}
