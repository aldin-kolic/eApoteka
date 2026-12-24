import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { ActivatedRoute } from '@angular/router';
import { GetPatientByIdQueryDto } from '../../../../api-services/patients/patients-api.model';
import { PatientsApiService } from '../../../../api-services/patients/patients-api.service';
import { getErrorMessage } from '../../../../core/interceptors/error-logging-interceptor.service';

/**
 * Karton pacijenta (/doctor/patients/:id): podaci pacijenta, terapije i nalazi specijalista.
 *
 * Terapije i nalaze ucitavaju PatientTherapiesComponent i PatientFindingsComponent. Ako pacijent nije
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
export class PatientDetailsComponent implements OnInit {

  private patientsApi = inject(PatientsApiService);
  private route = inject(ActivatedRoute);
  private destroyRef = inject(DestroyRef);

  patientId!: number;
  patient: GetPatientByIdQueryDto | null = null;
  patientLoading = false;
  patientError: string | null = null;

  ngOnInit(): void {
    this.patientId = Number(this.route.snapshot.paramMap.get('id'));
    this.loadPatient();
  }

  /** Prvo pacijent; nalazi se prikazu (i ucitaju) tek kad znamo da pacijent postoji i da je nas. */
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
        },
        error: (err) => {
          this.patientLoading = false;
          this.patientError = getErrorMessage(err);
        }
      });
  }
}
