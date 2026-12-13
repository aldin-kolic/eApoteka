import { Component, OnInit } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { GetMedicineByIdQueryDto } from '../../../../api-services/medicines/medicines-api.model';
import { BaseFormComponent } from '../../../../core/components/base-classes/base-form-component';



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
  extends BaseFormComponent<GetMedicineByIdQueryDto, FormGroup<MedicineForm>> implements OnInit
{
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
  protected save(): void { }
}
