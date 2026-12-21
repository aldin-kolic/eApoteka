import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { CreateFindingCommand } from '../../../../api-services/findings/findings-api.model';
import { FindingsApiService } from '../../../../api-services/findings/findings-api.service';
import { GetPatientByIdQueryDto } from '../../../../api-services/patients/patients-api.model';
import { PatientsApiService } from '../../../../api-services/patients/patients-api.service';
import { BaseFormComponent } from '../../../../core/components/base-classes/base-form-component';
import { applyServerErrors } from '../../../../core/forms/server-errors';
import { fromDateOnlyString, toDateOnlyString } from '../../../../core/forms/utc-date';
import { getErrorMessage } from '../../../../core/interceptors/error-logging-interceptor.service';
import { ToasterService } from '../../../../core/services/toaster.service';
import { DIAGNOSIS_CODE_PATTERN, FINDING_CONSTRAINTS } from '../finding-constraints';

interface FindingForm {
  findingDate: FormControl<Date | null>;
  specialty: FormControl<string>;
  specialistName: FormControl<string>;
  diagnosisCode: FormControl<string>;
  diagnosis: FormControl<string>;
  description: FormControl<string>;
}

/**
 * Novi nalaz specijaliste (/doctor/patients/:id/findings/new). Samo dodavanje – nalaz
 * se ne mijenja ni ne briše (medicinski zapis).
 *
 * Pacijent se učitava zbog imena u naslovu i datuma rođenja: datepicker ne nudi dane
 * prije rođenja (udobnost). Pravu zaštitu radi backend (400 na polju findingDate),
 * a applyServerErrors tu grešku prikaže ispod datuma.
 */
@Component({
  selector: 'app-finding-create',
  standalone: false,
  templateUrl: './finding-create.component.html',
  styleUrl: './finding-create.component.scss',
})
export class FindingCreateComponent
  extends BaseFormComponent<GetPatientByIdQueryDto, FormGroup<FindingForm>> implements OnInit {
  private findingsApi = inject(FindingsApiService);
  private patientsApi = inject(PatientsApiService);
  private router = inject(Router);
  private route = inject(ActivatedRoute);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);
  private destroyRef = inject(DestroyRef);

  protected patientId!: number;
  protected readonly limits = FINDING_CONSTRAINTS;
  protected readonly today = new Date();
  protected minDate: Date | null = null;

  ngOnInit(): void {
    this.patientId = Number(this.route.snapshot.paramMap.get('id'));

    this.form = new FormGroup<FindingForm>({
      // početno danas (najčešći slučaj: nalaz je donesen danas)
      findingDate: new FormControl<Date | null>(new Date(), { validators: [Validators.required] }),
      specialty: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.maxLength(this.limits.specialtyMaxLength)] }),
      specialistName: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.maxLength(this.limits.specialistNameMaxLength)] }),
      diagnosisCode: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.pattern(DIAGNOSIS_CODE_PATTERN)] }),
      diagnosis: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.maxLength(this.limits.diagnosisMaxLength)] }),
      description: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.maxLength(this.limits.descriptionMaxLength)] })
    });

    // Forma je uvijek "dodavanje"; pacijenta ipak treba učitati (ime + datum rođenja)
    this.initForm(false);
    this.loadData();
  }

  protected loadData(): void {
    this.patientsApi
      .getById(this.patientId)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (patient) => {
          this.model = patient;
          this.minDate = fromDateOnlyString(patient.dateOfBirth);
        },
        // tuđi ili nepostojeći pacijent -> 404 -> banner iznad dugmadi
        error: (err) => this.stopLoading(getErrorMessage(err))
      });
  }

  protected save(): void {
    const value = this.form.getRawValue();
    const data: CreateFindingCommand = {
      // DateOnly na backendu -> "yyyy-MM-dd" (vidi core/forms/utc-date.ts)
      findingDate: toDateOnlyString(value.findingDate)!,
      specialty: value.specialty.trim(),
      specialistName: value.specialistName.trim(),
      diagnosisCode: value.diagnosisCode.trim().toUpperCase(),
      diagnosis: value.diagnosis.trim(),
      description: value.description.trim()
    };

    this.startLoading();
    this.findingsApi.create(this.patientId, data).subscribe({
      next: () => {
        this.toaster.success(this.translate.instant('FINDINGS.FORM.CREATED'));
        // nazad na karton - novi nalaz je prvi u listi
        this.router.navigate(['/doctor/patients', this.patientId]);
      },
      // 400 -> greške uz polja (i "datum prije rođenja" sa servera); 404 -> banner
      error: (err) => this.stopLoading(applyServerErrors(this.form, err))
    });
  }
}
