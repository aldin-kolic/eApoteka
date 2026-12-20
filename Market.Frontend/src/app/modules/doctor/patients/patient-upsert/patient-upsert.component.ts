import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { AbstractControl, FormControl, FormGroup, FormGroupDirective, NgForm, Validators } from '@angular/forms';
import { ErrorStateMatcher } from '@angular/material/core';
import { ActivatedRoute, Router } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { Observable } from 'rxjs';
import {
  GetPatientByIdQueryDto,
  UpdatePatientCommand
} from '../../../../api-services/patients/patients-api.model';
import { PatientsApiService } from '../../../../api-services/patients/patients-api.service';
import { BaseFormComponent } from '../../../../core/components/base-classes/base-form-component';
import { applyServerErrors } from '../../../../core/forms/server-errors';
import { fromDateOnlyString, toDateOnlyString } from '../../../../core/forms/utc-date';
import { AppValidators, jmbgToDateOfBirth } from '../../../../core/forms/validators';
import { getErrorMessage } from '../../../../core/interceptors/error-logging-interceptor.service';
import { ToasterService } from '../../../../core/services/toaster.service';
import { PATIENT_CONSTRAINTS, PHONE_PATTERN } from '../patient-constraints';
import { jmbgAvailableValidator } from '../validators/jmbg-available.validator';

/**
 * Kada prikazati grešku ispod JMBG-a. Material je inače prikaže tek kad korisnik napusti polje
 * (touched); ovdje je prikazujemo ODMAH:
 *  - kad je upisano svih 13 cifara (neispravan JMBG se vidi bez klika van polja)
 *  - kad server javi da JMBG već postoji (jmbgTaken)
 */
class JmbgErrorStateMatcher implements ErrorStateMatcher {
  isErrorState(control: AbstractControl | null, form: FormGroupDirective | NgForm | null): boolean {
    if (!control || !control.invalid) {
      return false;
    }
    const fullLength = String(control.value ?? '').length >= PATIENT_CONSTRAINTS.jmbgLength;
    return control.touched || !!form?.submitted || (control.dirty && fullLength) || control.hasError('jmbgTaken');
  }
}

interface PatientForm {
  jmbg: FormControl<string>;
  firstName: FormControl<string>;
  lastName: FormControl<string>;
  dateOfBirth: FormControl<Date | null>;
  phone: FormControl<string>;
  address: FormControl<string>;
  city: FormControl<string>;
}

/**
 * Dodavanje (/doctor/patients/new) i izmjena (/doctor/patients/:id/edit) pacijenta.
 * DoctorId se ne šalje – backend ga uzima iz tokena prijavljenog doktora.
 */
@Component({
  selector: 'app-patient-upsert',
  standalone: false,
  templateUrl: './patient-upsert.component.html',
  styleUrl: './patient-upsert.component.scss',
})
export class PatientUpsertComponent
  extends BaseFormComponent<GetPatientByIdQueryDto, FormGroup<PatientForm>> implements OnInit {
  private api = inject(PatientsApiService);
  private router = inject(Router);
  private route = inject(ActivatedRoute);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);
  private destroyRef = inject(DestroyRef);
  private id: number | null = null;

  protected readonly limits = PATIENT_CONSTRAINTS;
  protected readonly today = new Date();
  protected readonly jmbgErrorMatcher = new JmbgErrorStateMatcher();

  ngOnInit(): void {
    const idParam = this.route.snapshot.paramMap.get('id');
    this.id = idParam ? Number(idParam) : null;

    this.form = new FormGroup<PatientForm>({
      jmbg: new FormControl('', {
        nonNullable: true,
        validators: [Validators.required, AppValidators.jmbg],
        // kod izmjene id pacijenta - vlastiti JMBG nije "zauzet"
        asyncValidators: [jmbgAvailableValidator(this.api, this.id)]
      }),
      firstName: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.maxLength(this.limits.firstNameMaxLength)] }),
      lastName: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.maxLength(this.limits.lastNameMaxLength)] }),
      dateOfBirth: new FormControl<Date | null>(null, { validators: [Validators.required] }),
      phone: new FormControl('', { nonNullable: true, validators: [Validators.maxLength(this.limits.phoneMaxLength), Validators.pattern(PHONE_PATTERN)] }),
      address: new FormControl('', { nonNullable: true, validators: [Validators.maxLength(this.limits.addressMaxLength)] }),
      city: new FormControl('', { nonNullable: true, validators: [Validators.maxLength(this.limits.cityMaxLength)] })
    });

    this.fillDateOfBirthFromJmbg();
    this.initForm(this.id !== null);
  }

  /**
   * Kad JMBG postane ispravan, datum rođenja se popuni sam (prvih 7 cifara = DDMMGGG).
   * Samo dok korisnik datum nije ručno mijenjao (pristine): njegov unos ne pregazimo.
   * setValue ne čini polje "dirty", pa se datum mijenja i kad se JMBG kasnije ispravi.
   * Backend ionako provjerava da datum odgovara JMBG-u.
   */
  private fillDateOfBirthFromJmbg(): void {
    const { jmbg, dateOfBirth } = this.form.controls;

    jmbg.valueChanges
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe((value) => {
        if (dateOfBirth.dirty || AppValidators.jmbg(jmbg) !== null) {
          return;
        }
        const date = jmbgToDateOfBirth(value);
        if (date) {
          dateOfBirth.setValue(date);
        }
      });
  }

  protected loadData(): void {
    this.startLoading();
    this.api.getById(this.id!).subscribe({
      next: (patient) => {
        this.model = patient;
        // reset: vrijednosti + polja ponovo pristine (nema "dirty" od učitavanja)
        this.form.reset({
          jmbg: patient.jmbg,
          firstName: patient.firstName,
          lastName: patient.lastName,
          dateOfBirth: fromDateOnlyString(patient.dateOfBirth),
          phone: patient.phone ?? '',
          address: patient.address ?? '',
          city: patient.city ?? ''
        });
        this.stopLoading();
      },
      // tuđi ili nepostojeći pacijent -> 404 -> poruka umjesto forme
      error: (err) => this.stopLoading(getErrorMessage(err))
    });
  }

  protected save(): void {
    const value = this.form.getRawValue();
    // Create i Update imaju ista polja; prazan tekst -> null (opciona polja na backendu)
    const data: UpdatePatientCommand = {
      jmbg: value.jmbg.trim(),
      firstName: value.firstName.trim(),
      lastName: value.lastName.trim(),
      // DateOnly na backendu -> "yyyy-MM-dd" (vidi core/forms/utc-date.ts)
      dateOfBirth: toDateOnlyString(value.dateOfBirth)!,
      phone: value.phone.trim() || null,
      address: value.address.trim() || null,
      city: value.city.trim() || null
    };

    this.startLoading();
    const request$: Observable<unknown> = this.isEditMode
      ? this.api.update(this.id!, data)
      : this.api.create(data);

    request$.subscribe({
      next: () => {
        this.toaster.success(this.translate.instant(this.isEditMode ? 'PATIENTS.UPDATED' : 'PATIENTS.CREATED'));
        this.router.navigate(['/doctor/patients']);
      },
      // 400 -> greške uz polja; 409 (JMBG već postoji) -> banner iznad dugmadi
      error: (err) => this.stopLoading(applyServerErrors(this.form, err))
    });
  }
}
