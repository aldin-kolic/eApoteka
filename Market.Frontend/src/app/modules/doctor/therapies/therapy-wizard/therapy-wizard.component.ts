import { Component, inject, OnInit } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { ListPatientsQueryDto } from '../../../../api-services/patients/patients-api.model';
import { DIAGNOSIS_CODE_PATTERN, FINDING_CONSTRAINTS } from '../../patients/finding-constraints';
import { PatientsApiService } from '../../../../api-services/patients/patients-api.service';
import { displayLookupPatient, PatientLookup } from '../patient-lookup';
import { ListFindingsQueryDto, ListFindingsRequest } from '../../../../api-services/findings/findings-api.model';
import { FindingsApiService } from '../../../../api-services/findings/findings-api.service';
import { getErrorMessage } from '../../../../core/interceptors/error-logging-interceptor.service';
import { ToasterService } from '../../../../core/services/toaster.service';
import { allItemsPaging } from '../../../../core/models/paging/paging-utils';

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
  private route = inject(ActivatedRoute);
  private toaster = inject(ToasterService);

  protected readonly patientLookup = new PatientLookup(this.patientsApi);
  protected readonly displayPatient = displayLookupPatient;
  protected findings: ListFindingsQueryDto[] = [];

  protected readonly form = new FormGroup({
    patientStep: new FormGroup({
      patient: new FormControl<ListPatientsQueryDto | null>(null, { validators: [Validators.required] }),
    }),
    diagnosisStep: new FormGroup({
      findingId: new FormControl<number | null>(null),
      diagnosisCode: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.pattern(DIAGNOSIS_CODE_PATTERN)] }),
      diagnosis: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.maxLength(FINDING_CONSTRAINTS.diagnosisMaxLength)] }),
    }),
  });

  /** Uz ?patientId=5 (dolazak iz kartona) pacijent je unaprijed odabran. */
  ngOnInit(): void {
    const patientId = Number(this.route.snapshot.queryParamMap.get('patientId'));
    if (!patientId) {
      return;
    }

    this.patientsApi.getById(patientId).subscribe({
      next: (patient) => {
        this.form.controls.patientStep.controls.patient.setValue(patient);
        this.onPatientSelected(patient);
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
}
