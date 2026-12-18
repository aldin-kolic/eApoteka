import { Component, inject, OnInit } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { TranslateService } from '@ngx-translate/core';
import { GetPharmacyQueryDto, UpdatePharmacyCommand } from '../../../../api-services/pharmacy/pharmacy-api.model';
import { PharmacyApiService } from '../../../../api-services/pharmacy/pharmacy-api.service';
import { BaseFormComponent } from '../../../../core/components/base-classes/base-form-component';
import { applyServerErrors } from '../../../../core/forms/server-errors';
import { getErrorMessage } from '../../../../core/interceptors/error-logging-interceptor.service';
import { ToasterService } from '../../../../core/services/toaster.service';

interface PharmacyForm {
  name: FormControl<string>;
  address: FormControl<string>;
  city: FormControl<string>;
  phone: FormControl<string>;
  email: FormControl<string>;
  workingHours: FormControl<string>;
}

// Iste granice kao PharmacyEntity.Constraints na backendu
const PHARMACY_CONSTRAINTS = {
  nameMaxLength: 200,
  addressMaxLength: 200,
  cityMaxLength: 100,
  phoneMaxLength: 30,
  emailMaxLength: 200,
  workingHoursMaxLength: 200,
} as const;

// Isti izraz kao u UpdatePharmacyCommandValidator: cifre, razmak i + - / ( )
const PHONE_PATTERN = /^[0-9+\-/() ]+$/;

/**
 * Forma "Podaci o apoteci" na stranici /admin/settings.
 * Apoteka uvijek postoji (jedan red u bazi), pa je forma UVIJEK u edit modu
 * i nakon snimanja ostaje na stranici (nema liste u koju bi se vratila).
 */
@Component({
  selector: 'app-pharmacy-form',
  standalone: false,
  templateUrl: './pharmacy-form.component.html',
  styleUrl: './pharmacy-form.component.scss',
})
export class PharmacyFormComponent
  extends BaseFormComponent<GetPharmacyQueryDto, FormGroup<PharmacyForm>> implements OnInit {
  private api = inject(PharmacyApiService);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);
  private readonly limits = PHARMACY_CONSTRAINTS;

  ngOnInit(): void {
    this.form = new FormGroup<PharmacyForm>({
      name: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.maxLength(this.limits.nameMaxLength)] }),
      address: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.maxLength(this.limits.addressMaxLength)] }),
      city: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.maxLength(this.limits.cityMaxLength)] }),
      phone: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.maxLength(this.limits.phoneMaxLength), Validators.pattern(PHONE_PATTERN)] }),
      email: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.email, Validators.maxLength(this.limits.emailMaxLength)] }),
      // opciono polje
      workingHours: new FormControl('', { nonNullable: true, validators: [Validators.maxLength(this.limits.workingHoursMaxLength)] })
    });

    // true = edit mode -> BaseFormComponent odmah zove loadData()
    this.initForm(true);
  }

  protected loadData(): void {
    this.startLoading();
    this.api.get().subscribe({
      next: (pharmacy) => {
        this.model = pharmacy;
        this.form.reset({
          name: pharmacy.name,
          address: pharmacy.address,
          city: pharmacy.city,
          phone: pharmacy.phone,
          email: pharmacy.email,
          workingHours: pharmacy.workingHours ?? ''
        });
        this.stopLoading();
      },
      error: (err) => this.stopLoading(getErrorMessage(err))
    });
  }

  protected save(): void {
    const value = this.form.getRawValue();
    const data: UpdatePharmacyCommand = {
      name: value.name,
      address: value.address,
      city: value.city,
      phone: value.phone,
      email: value.email,
      // prazno radno vrijeme -> null (kao na backendu)
      workingHours: value.workingHours.trim() || null
    };

    this.startLoading();
    this.api.update(data).subscribe({
      next: () => {
        this.toaster.success(this.translate.instant('PHARMACY.UPDATED'));
        // Ostajemo na stranici: gasimo loading i oznacavamo formu kao "ne-izmijenjenu"
        this.form.markAsPristine();
        this.stopLoading();
      },
      // 400 -> greske uz polja, ostalo -> banner
      error: (err) => this.stopLoading(applyServerErrors(this.form, err))
    });
  }
}
