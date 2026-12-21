import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import {
  CreateStockBatchCommand,
  ListStockMedicinesQueryDto,
  ListStockMedicinesRequest
} from '../../../../api-services/stock/stock-api.model';
import { StockApiService } from '../../../../api-services/stock/stock-api.service';
import { BaseFormComponent } from '../../../../core/components/base-classes/base-form-component';
import { applyServerErrors } from '../../../../core/forms/server-errors';
import { toDateOnlyString } from '../../../../core/forms/utc-date';
import { AppValidators } from '../../../../core/forms/validators';
import { getErrorMessage } from '../../../../core/interceptors/error-logging-interceptor.service';
import { ToasterService } from '../../../../core/services/toaster.service';
import { displayMedicine, MedicineSearch, parseMedicineId } from '../../medicine-search';

interface BatchForm {
  medicine: FormControl<ListStockMedicinesQueryDto | null>;
  batchNumber: FormControl<string>;
  expiryDate: FormControl<Date | null>;
  quantity: FormControl<number | null>;
}

/** Ista ogranicenja kao na backendu (CreateStockBatchCommandValidator). */
const BATCH_LIMITS = { batchNumberMaxLength: 50, maxQuantity: 100_000 };

/**
 * Nova serija (/pharmacist/batches/new). Samo dodavanje - serija se ne mijenja ni ne brise.
 * Uz ?medicineId=5 lijek je unaprijed odabran.
 */
@Component({
  selector: 'app-batch-create',
  standalone: false,
  templateUrl: './batch-create.component.html',
  styleUrl: './batch-create.component.scss',
})
export class BatchCreateComponent
  extends BaseFormComponent<ListStockMedicinesQueryDto, FormGroup<BatchForm>> implements OnInit {
  private api = inject(StockApiService);
  private router = inject(Router);
  private route = inject(ActivatedRoute);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);
  private destroyRef = inject(DestroyRef);

  protected readonly medicineSearch = new MedicineSearch(this.api);
  protected readonly displayMedicine = displayMedicine;
  protected medicineId: number | null = null;
  protected minDate!: Date;

  ngOnInit(): void {
    this.medicineId = parseMedicineId(this.route.snapshot.queryParamMap.get('medicineId'));

    // Rok mora biti u buducnosti -> prvi dan koji datepicker nudi je sutra
    const today = new Date();
    this.minDate = new Date(today.getFullYear(), today.getMonth(), today.getDate() + 1);

    this.form = new FormGroup<BatchForm>({
      medicine: new FormControl<ListStockMedicinesQueryDto | null>(null, { validators: [Validators.required] }),
      batchNumber: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.maxLength(BATCH_LIMITS.batchNumberMaxLength)] }),
      expiryDate: new FormControl<Date | null>(null, { validators: [Validators.required] }),
      quantity: new FormControl<number | null>(null, { validators: [Validators.required, AppValidators.integer, Validators.min(1), Validators.max(BATCH_LIMITS.maxQuantity)] })
    });

    this.initForm(false);
    if (this.medicineId !== null) {
      this.loadData();
    }
  }

  /** Unaprijed odabran lijek (iz URL-a). */
  protected loadData(): void {
    const request = new ListStockMedicinesRequest();
    request.medicineId = this.medicineId;
    this.api
      .listMedicines(request)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (page) => this.form.controls.medicine.setValue(page.items[0] ?? null),
        error: (err) => this.stopLoading(getErrorMessage(err))
      });
  }

  protected save(): void {
    const value = this.form.getRawValue();
    const data: CreateStockBatchCommand = {
      medicineId: value.medicine!.medicineId,
      batchNumber: value.batchNumber.trim().toUpperCase(),
      // DateOnly na backendu -> "yyyy-MM-dd" (vidi core/forms/utc-date.ts)
      expiryDate: toDateOnlyString(value.expiryDate)!,
      quantity: value.quantity!
    };

    this.startLoading();
    this.api.createBatch(data).subscribe({
      next: () => {
        this.toaster.success(this.translate.instant('BATCHES.FORM.CREATED'));
        // na serije tog lijeka - tu se vidi i nova
        this.router.navigate(['/pharmacist/batches'], { queryParams: { medicineId: data.medicineId } });
      },
      // 400 -> greske uz polja; 404 (lijek) i 409 (serija vec postoji) -> banner
      error: (err) => this.stopLoading(applyServerErrors(this.form, err))
    });
  }
}
