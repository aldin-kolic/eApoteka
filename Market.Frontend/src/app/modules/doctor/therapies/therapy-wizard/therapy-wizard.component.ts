import { Component, inject, OnInit } from '@angular/core';
import { FormControl, FormGroup, Validators, FormArray, AbstractControl, ValidationErrors } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { ListPatientsQueryDto } from '../../../../api-services/patients/patients-api.model';
import { DIAGNOSIS_CODE_PATTERN, FINDING_CONSTRAINTS } from '../../patients/finding-constraints';
import { PatientsApiService } from '../../../../api-services/patients/patients-api.service';
import { displayLookupPatient, PatientLookup } from '../patient-lookup';
import { THERAPY_CONSTRAINTS } from '../therapy-constraints';
import { ListFindingsQueryDto, ListFindingsRequest } from '../../../../api-services/findings/findings-api.model';
import { FindingsApiService } from '../../../../api-services/findings/findings-api.service';
import { getErrorMessage } from '../../../../core/interceptors/error-logging-interceptor.service';
import { ToasterService } from '../../../../core/services/toaster.service';
import { allItemsPaging } from '../../../../core/models/paging/paging-utils';
import { LookupMedicinesQueryDto } from '../../../../api-services/medicines/medicines-api.model';
import { MedicinesApiService } from '../../../../api-services/medicines/medicines-api.service';
import { displayLookupMedicine, MedicineLookup } from '../../../shared/medicine-lookup';
import { AppValidators } from '../../../../core/forms/validators';
import { applyServerErrors } from '../../../../core/forms/server-errors';
import { toDateOnlyString } from '../../../../core/forms/utc-date';
import { CreateTherapyCommand } from '../../../../api-services/therapies/therapies-api.model';
import { TherapyRequestsApiService } from '../../../../api-services/therapy-requests/therapy-requests-api.service';
import { TherapiesApiService } from '../../../../api-services/therapies/therapies-api.service';

/** Propisivanje stalne terapije u pet koraka (/doctor/therapies/new). */
@Component({
  selector: 'app-therapy-wizard',
  standalone: false,
  templateUrl: './therapy-wizard.component.html',
  styleUrl: './therapy-wizard.component.scss',
})
export class TherapyWizardComponent implements OnInit {
  private patientsApi = inject(PatientsApiService);
  private findingsApi = inject(FindingsApiService);
  private medicinesApi = inject(MedicinesApiService);
  private therapiesApi = inject(TherapiesApiService);
  private therapyRequestsApi = inject(TherapyRequestsApiService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private translate = inject(TranslateService);
  private toaster = inject(ToasterService);

  protected readonly patientLookup = new PatientLookup(this.patientsApi);
  protected readonly displayPatient = displayLookupPatient;
  /** Svaki red ima svoju pretragu, inace kucanje u jednom redu filtrira i ostale. */
  protected readonly medicineLookups = [new MedicineLookup(this.medicinesApi)];
  protected readonly displayMedicine = displayLookupMedicine;
  protected readonly maxItems = THERAPY_CONSTRAINTS.maxItems;
  protected readonly today = new Date();
  protected findings: ListFindingsQueryDto[] = [];
  /** Prihvacen zahtjev iz kojeg se terapija propisuje (?requestId=3); null = bez zahtjeva. */
  private therapyRequestId: number | null = null;
  protected isSaving = false;
  protected errorMessage: string | null = null;

  protected readonly form = new FormGroup({
    patientStep: new FormGroup({
      patient: new FormControl<ListPatientsQueryDto | null>(null, { validators: [Validators.required] }),
    }),
    diagnosisStep: new FormGroup({
      findingId: new FormControl<number | null>(null),
      diagnosisCode: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.pattern(DIAGNOSIS_CODE_PATTERN)] }),
      diagnosis: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.maxLength(FINDING_CONSTRAINTS.diagnosisMaxLength)] }),
    }),
    medicinesStep: new FormGroup({
      items: new FormArray([this.createItem()], { validators: [uniqueMedicines] }),
    }),
    durationStep: new FormGroup({
      startDate: new FormControl<Date | null>(this.today, { validators: [Validators.required] }),
      durationDays: new FormControl<number | null>(null, {
        validators: [
          Validators.required,
          Validators.min(THERAPY_CONSTRAINTS.minDurationDays),
          Validators.max(THERAPY_CONSTRAINTS.maxDurationDays),
          AppValidators.integer,
        ],
      }),
    }),
  });

  /**
   * ?patientId=5 (iz kartona): pacijent je unaprijed odabran.
   * ?requestId=3 (iz prihvacenog zahtjeva): odabrani su pacijent i prvi lijek.
   */
  ngOnInit(): void {
    const params = this.route.snapshot.queryParamMap;
    const requestId = Number(params.get('requestId'));
    const patientId = Number(params.get('patientId'));

    if (requestId) {
      this.loadRequest(requestId);
    } else if (patientId) {
      this.loadPatient(patientId);
    }
  }

  private loadRequest(requestId: number): void {
    this.therapyRequestsApi.getById(requestId).subscribe({
      next: (request) => {
        // npr. stari link: zahtjev nije prihvacen ili je terapija vec propisana
        if (request.status !== 'Approved' || request.therapyId) {
          this.toaster.error(this.translate.instant('THERAPIES.WIZARD.REQUEST_NOT_AVAILABLE'));
          this.router.navigate(['/doctor/therapy-requests', requestId]);
          return;
        }

        this.therapyRequestId = request.id;
        this.form.controls.medicinesStep.controls.items.at(0).controls.medicine.setValue({
          id: request.medicineId,
          name: request.medicineName,
          form: request.medicineForm,
          unitsPerPiece: request.medicineUnitsPerPiece,
        });
        this.loadPatient(request.patientId);
      },
      error: (err) => this.toaster.error(getErrorMessage(err)),
    });
  }

  private loadPatient(patientId: number): void {
    this.patientsApi.getById(patientId).subscribe({
      next: (patient) => {
        this.form.controls.patientStep.controls.patient.setValue(patient);
        this.onPatientSelected(patient);
        // terapija iz zahtjeva mora biti za pacijenta koji ga je poslao
        if (this.therapyRequestId) {
          this.form.controls.patientStep.controls.patient.disable();
        }
      },
      error: (err) => this.toaster.error(getErrorMessage(err)),
    });
  }

  protected onPatientSelected(patient: ListPatientsQueryDto): void {
    this.findings = [];
    // dijagnoza prethodnog pacijenta ne smije ostati u formi
    this.form.controls.diagnosisStep.reset();

    const request = new ListFindingsRequest();
    request.paging = allItemsPaging;
    this.findingsApi.list(patient.id, request).subscribe({
      next: (page) => (this.findings = page.items),
      error: (err) => this.toaster.error(getErrorMessage(err)),
    });
  }

  protected onFindingSelected(findingId: number | null): void {
    const finding = this.findings.find((f) => f.id === findingId);
    if (!finding) {
      return;
    }

    this.form.controls.diagnosisStep.patchValue({
      diagnosisCode: finding.diagnosisCode,
      diagnosis: finding.diagnosis,
    });
  }

  /** Zadnji dan terapije; null dok korak "Trajanje" nije ispravno popunjen. */
  protected get endDate(): Date | null {
    const step = this.form.controls.durationStep;
    const { startDate, durationDays } = step.getRawValue();
    if (step.invalid || !startDate || !durationDays) {
      return null;
    }
    // prvi dan se broji, zato - 1 (isto kao na backendu)
    return new Date(startDate.getFullYear(), startDate.getMonth(), startDate.getDate() + durationDays - 1);
  }

  protected addItem(): void {
    this.form.controls.medicinesStep.controls.items.push(this.createItem());
    this.medicineLookups.push(new MedicineLookup(this.medicinesApi));
  }

  protected removeItem(index: number): void {
    this.form.controls.medicinesStep.controls.items.removeAt(index);
    this.medicineLookups.splice(index, 1);
  }

  protected save(): void {
    const { patientStep, diagnosisStep, medicinesStep, durationStep } = this.form.getRawValue();
    if (this.form.invalid || this.isSaving) {
      return;
    }

    const patientId = patientStep.patient!.id;
    const data: CreateTherapyCommand = {
      patientId,
      therapyRequestId: this.therapyRequestId,
      specialistFindingId: diagnosisStep.findingId,
      diagnosisCode: diagnosisStep.diagnosisCode.trim(),
      diagnosis: diagnosisStep.diagnosis.trim(),
      startDate: toDateOnlyString(durationStep.startDate)!,
      durationDays: durationStep.durationDays!,
      items: medicinesStep.items.map((row) => ({
        medicineId: row.medicine!.id,
        dosage: row.dosage,
        instructions: row.instructions.trim() || null,
      })),
    };

    this.isSaving = true;
    this.errorMessage = null;
    this.therapiesApi.create(data).subscribe({
      next: () => {
        this.toaster.success(this.translate.instant('THERAPIES.WIZARD.CREATED'));
        this.router.navigate(['/doctor/patients', patientId]);
      },
      error: (err) => {
        this.isSaving = false;
        this.errorMessage = getErrorMessage(err);
        // server salje ravna imena polja (durationDays), a forma je podijeljena po koracima
        const steps = this.form.controls;
        [steps.diagnosisStep, steps.medicinesStep, steps.durationStep].forEach((step) => applyServerErrors(step, err));
      },
    });
  }

  private createItem() {
    const item = new FormGroup({
      medicine: new FormControl<LookupMedicinesQueryDto | null>(null, { validators: [Validators.required] }),
      dosage: new FormControl('', { nonNullable: true, validators: [Validators.required, AppValidators.dosage] }),
      instructions: new FormControl('', { nonNullable: true, validators: [Validators.maxLength(THERAPY_CONSTRAINTS.instructionsMaxLength)] }),
    });

    // inzulin se dozira u jedinicama (do 99), ostali lijekovi u komadima (do 9)
    item.controls.medicine.valueChanges.subscribe((medicine) => {
      const dosage = item.controls.dosage;
      dosage.setValidators([Validators.required, medicine?.unitsPerPiece ? AppValidators.dosageInUnits : AppValidators.dosage]);
      dosage.updateValueAndValidity();
    });

    return item;
  }
}
/** Isti lijek ne smije biti u dva reda. Greška je na cijeloj listi: { duplicateMedicine: true } */
function uniqueMedicines(items: AbstractControl): ValidationErrors | null {
  const rows = items.value as { medicine: LookupMedicinesQueryDto | null }[];
  const ids = rows.filter((row) => row.medicine).map((row) => row.medicine!.id);
  const uniqueCount = new Set(ids).size;
  return uniqueCount === ids.length ? null : { duplicateMedicine: true };
}