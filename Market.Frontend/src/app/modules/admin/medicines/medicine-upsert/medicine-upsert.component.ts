import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { GetMedicineByIdQueryDto, CreateMedicineCommand } from '../../../../api-services/medicines/medicines-api.model';
import { BaseFormComponent } from '../../../../core/components/base-classes/base-form-component';
import { MedicinesApiService } from '../../../../api-services/medicines/medicines-api.service';
import { SettingsApiService } from '../../../../api-services/settings/settings-api.service';
import { ActivatedRoute, Router } from '@angular/router';
import { ToasterService } from '../../../../core/services/toaster.service';
import { TranslateService } from '@ngx-translate/core';
import { AppValidators } from '../../../../core/forms/validators';
import { applyServerErrors } from '../../../../core/forms/server-errors';
import { getErrorMessage } from '../../../../core/interceptors/error-logging-interceptor.service';
import { Observable } from 'rxjs';

interface MedicineForm {
  name: FormControl<string>;
  atcCode: FormControl<string>;
  form: FormControl<string>;
  manufacturer: FormControl<string>;
  isOnList: FormControl<boolean>;
  packageSize: FormControl<number | null>;
  unitsPerPiece: FormControl<number | null>;
  price: FormControl<number | null>;
  minStockLevel: FormControl<number | null>;
  participationAmount: FormControl<number | null>;
}

@Component({
  selector: 'app-medicine-upsert',
  standalone: false,
  templateUrl: './medicine-upsert.component.html',
  styleUrl: './medicine-upsert.component.scss',
})
export class MedicineUpsertComponent
  extends BaseFormComponent<GetMedicineByIdQueryDto, FormGroup<MedicineForm>> implements OnInit {
  private api = inject(MedicinesApiService);
  private settingsApi = inject(SettingsApiService);
  private router = inject(Router);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);
  private route = inject(ActivatedRoute);
  private destroyRef = inject(DestroyRef);
  private id: number | null = null;

  ngOnInit(): void {
    this.form = new FormGroup<MedicineForm>({
      name: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.maxLength(200)] }),
      atcCode: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.minLength(7), Validators.maxLength(7)] }),
      form: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.maxLength(50)] }),
      manufacturer: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.maxLength(100)] }),
      isOnList: new FormControl(false, { nonNullable: true }),
      packageSize: new FormControl<number | null>(null, { nonNullable: true, validators: [Validators.required, Validators.min(1)] }),
      // prazno = lijek se dozira u komadima
      unitsPerPiece: new FormControl<number | null>(null, { validators: [Validators.min(1), AppValidators.integer] }),
      price: new FormControl<number | null>(null, { nonNullable: true, validators: [Validators.required, Validators.min(0.01)] }),
      minStockLevel: new FormControl<number | null>(0, { nonNullable: true, validators: [Validators.required, Validators.min(0)] }),
      participationAmount: new FormControl<number | null>(null, { nonNullable: true, validators: [Validators.min(0)] })
    });

    // Participacija: početno stanje + prati kvačicu "Na listi".
    // Kod uređivanja form.reset(...) u loadData() također okine valueChanges,
    // pa se polje samo postavi prema učitanom lijeku.
    this.updateParticipationState(this.form.controls.isOnList.value);
    this.form.controls.isOnList.valueChanges
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe((isOnList) => this.updateParticipationState(isOnList));

    const idParam = this.route.snapshot.paramMap.get('id');
    this.id = idParam ? Number(idParam) : null;
    this.initForm(this.id !== null);

    // Novi lijek: minimalna zaliha iz postavki (Settings). Postojeci lijek vec ima svoj minimum.
    if (!this.isEditMode) {
      this.loadDefaultMinStockLevel();
    }
  }

  private loadDefaultMinStockLevel(): void {
    this.settingsApi.get()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (settings) => {
          const control = this.form.controls.minStockLevel;
          // pristine = korisnik jos nije dirao polje; ako je vec upisao vrijednost, ne pregazimo je
          if (control.pristine) {
            control.setValue(settings.defaultMinStockLevel);
          }
        },
        // Bez bannera: forma radi i bez postavki (ostaje pocetna vrijednost 0)
        error: () => {}
      });
  }

  protected loadData(): void {
    this.startLoading();
    this.api.getById(this.id!).subscribe({
      next: (medicine) => {
        this.model = medicine;
        this.form.reset({
          name: medicine.name,
          atcCode: medicine.atcCode,
          form: medicine.form,
          manufacturer: medicine.manufacturer,
          isOnList: medicine.isOnList,
          packageSize: medicine.packageSize,
          unitsPerPiece: medicine.unitsPerPiece,
          price: medicine.price,
          minStockLevel: medicine.minStockLevel,
          participationAmount: medicine.participationAmount
        });
        this.stopLoading();
      },
      error: (err) => this.stopLoading(getErrorMessage(err))
    });
  }

  protected save(): void {
    const value = this.form.getRawValue();
    const command: CreateMedicineCommand = {
      name: value.name,
      atcCode: value.atcCode,
      form: value.form,
      manufacturer: value.manufacturer,
      isOnList: value.isOnList,
      packageSize: value.packageSize ?? 0,
      unitsPerPiece: value.unitsPerPiece,
      price: value.price ?? 0,
      minStockLevel: value.minStockLevel ?? 0,
      participationAmount: value.participationAmount
    };
    this.startLoading();
    const request$: Observable<unknown> = this.isEditMode
      ? this.api.update(this.id!, command)
      : this.api.create(command);
    request$.subscribe({
      next: () => {
        this.toaster.success(this.translate.instant('MEDICINES.SAVED'));
        this.router.navigate(['/admin/medicines']);
      },
      error: (err) => this.stopLoading(applyServerErrors(this.form, err))
    });
  }

  /**
   * Pravilo s backenda: lijek na listi MORA imati participaciju, lijek koji nije na listi NE SMIJE.
   * Zato je polje uključeno i obavezno samo kad je kvačica "Na listi" označena; inače je
   * isključeno i prazno. getRawValue() u save() vraća i isključena polja, pa backend dobije null.
   * Pravilo "participacija <= cijena" provjerava backend (greška se prikaže ispod polja).
   */
  private updateParticipationState(isOnList: boolean): void {
    const participation = this.form.controls.participationAmount;

    if (isOnList) {
      participation.setValidators([Validators.required, Validators.min(0)]);
      participation.enable();
    } else {
      participation.setValidators([Validators.min(0)]);
      participation.setValue(null);
      participation.disable();
    }

    // ponovo provjeri polje s novim pravilima
    participation.updateValueAndValidity();
  }
}
