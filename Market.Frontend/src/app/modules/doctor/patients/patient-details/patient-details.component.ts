import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { ActivatedRoute } from '@angular/router';
import { ListFindingsQueryDto, ListFindingsRequest } from '../../../../api-services/findings/findings-api.model';
import { FindingsApiService } from '../../../../api-services/findings/findings-api.service';
import { GetPatientByIdQueryDto } from '../../../../api-services/patients/patients-api.model';
import { PatientsApiService } from '../../../../api-services/patients/patients-api.service';
import { BaseListPagedComponent } from '../../../../core/components/base-classes/base-list-paged-component';
import { getErrorMessage } from '../../../../core/interceptors/error-logging-interceptor.service';

/**
 * Karton pacijenta (/doctor/patients/:id): podaci pacijenta gore, nalazi specijalista ispod.
 *
 * Lista nalaza (paging) koristi BaseListPagedComponent (items, isLoading, errorMessage).
 * Pacijent ima svoje stanje (patient, patientLoading, patientError): ako pacijent nije
 * nadjen (404 - tudji ili nepostojeci), umjesto kartona se prikaze samo poruka.
 *
 * patientId se cita iz rute (ActivatedRoute), a ne iz nekog "globalnog" stanja:
 * stranica tako radi i nakon osvjezavanja (F5) i kad se link otvori direktno.
 */
@Component({
  selector: 'app-patient-details',
  standalone: false,
  templateUrl: './patient-details.component.html',
  styleUrl: './patient-details.component.scss',
})
export class PatientDetailsComponent
  extends BaseListPagedComponent<ListFindingsQueryDto, ListFindingsRequest>
  implements OnInit {

  private patientsApi = inject(PatientsApiService);
  private findingsApi = inject(FindingsApiService);
  private route = inject(ActivatedRoute);
  private destroyRef = inject(DestroyRef);

  patientId!: number;
  patient: GetPatientByIdQueryDto | null = null;
  patientLoading = false;
  patientError: string | null = null;

  // Napomena (description) nije posebna kolona - prikazuje se ispod dijagnoze (dug tekst)
  readonly displayedColumns = ['findingDate', 'specialty', 'specialistName', 'diagnosis'];

  constructor() {
    super();
    this.request = new ListFindingsRequest();
  }

  ngOnInit(): void {
    this.patientId = Number(this.route.snapshot.paramMap.get('id'));
    this.loadPatient();
  }

  /** Prvo pacijent; nalazi se ucitavaju tek kad znamo da pacijent postoji i da je nas. */
  loadPatient(): void {
    this.patientLoading = true;
    this.patientError = null;

    this.patientsApi
      .getById(this.patientId)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (patient) => {
          this.patient = patient;
          this.patientLoading = false;
          this.initList();
        },
        error: (err) => {
          this.patientLoading = false;
          this.patientError = getErrorMessage(err);
        }
      });
  }

  protected loadPagedData(): void {
    this.startLoading();

    this.findingsApi
      .list(this.patientId, this.request)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (response) => {
          this.handlePageResult(response);
          this.stopLoading();
        },
        error: (err) => this.stopLoading(getErrorMessage(err))
      });
  }
}
