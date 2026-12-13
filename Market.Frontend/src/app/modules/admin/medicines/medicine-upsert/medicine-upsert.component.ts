import { Component, inject, OnInit } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { GetMedicineByIdQueryDto, CreateMedicineCommand } from '../../../../api-services/medicines/medicines-api.model';
import { BaseFormComponent } from '../../../../core/components/base-classes/base-form-component';
import { MedicinesApiService } from '../../../../api-services/medicines/medicines-api.service';
import { Router } from '@angular/router';
import { ToasterService } from '../../../../core/services/toaster.service';
import { TranslateService } from '@ngx-translate/core';
import { applyServerErrors } from '../../../../core/forms/server-errors';

interface MedicineForm {
  name: FormControl<string>;
  atcCode: FormControl<string>;
  form: FormControl<string>;
  manufacturer: FormControl<string>;
  isOnList: FormControl<boolean>;
  packageSize: FormControl<number | null>;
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
  private router = inject(Router);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);

  ngOnInit(): void {
    this.form = new FormGroup<MedicineForm>({
      name: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.maxLength(200)] }),
      atcCode: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.minLength(7), Validators.maxLength(7)] }),
      form: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.maxLength(50)] }),
      manufacturer: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.maxLength(100)] }),
      isOnList: new FormControl(false, { nonNullable: true }),
      packageSize: new FormControl<number | null>(null, { nonNullable: true, validators: [Validators.required, Validators.min(1)] }),
      price: new FormControl<number | null>(null, { nonNullable: true, validators: [Validators.required, Validators.min(0.01)] }),
      minStockLevel: new FormControl<number | null>(0, { nonNullable: true, validators: [Validators.required, Validators.min(0)] }),
      participationAmount: new FormControl<number | null>(null, { nonNullable: true, validators: [Validators.min(0)] })
    });
  }

  protected loadData(): void { }
  protected save(): void {
    const value = this.form.getRawValue();
    const command: CreateMedicineCommand = {
      name: value.name,
      atcCode: value.atcCode,
      form: value.form,
      manufacturer: value.manufacturer,
      isOnList: value.isOnList,
      packageSize: value.packageSize ?? 0,
      price: value.price ?? 0,
      minStockLevel: value.minStockLevel ?? 0,
      participationAmount: value.participationAmount
    };
    this.startLoading();
    this.api.create(command).subscribe({
      next: () => {
        this.toaster.success(this.translate.instant('MEDICINES.SAVED'));
        this.router.navigate(['/admin/medicines']);
      },
      error: (err) => this.stopLoading(applyServerErrors(this.form, err))
    });
  }
}
