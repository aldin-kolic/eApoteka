import { HttpErrorResponse } from '@angular/common/http';
import { Component, DestroyRef, inject, input, OnInit, output } from '@angular/core';
import { AbstractControl, FormArray, FormControl, FormGroup, FormRecord, ValidationErrors, Validators } from '@angular/forms';
import { MatDialog } from '@angular/material/dialog';
import { TranslateService } from '@ngx-translate/core';
import { CreateDispensingCommand } from '../../../../api-services/dispensings/dispensings-api.model';
import { DispensingsApiService } from '../../../../api-services/dispensings/dispensings-api.service';
import { ListStockMedicinesQueryDto } from '../../../../api-services/stock/stock-api.model';
import { StockApiService } from '../../../../api-services/stock/stock-api.service';
import { LookupTherapiesItemDto, LookupTherapiesResponse, LookupTherapiesTherapyDto } from '../../../../api-services/therapies/therapies-api.model';
import { AppValidators } from '../../../../core/forms/validators';
import { getErrorMessage } from '../../../../core/interceptors/error-logging-interceptor.service';
import { ToasterService } from '../../../../core/services/toaster.service';
import { THERAPY_STATUS_CLASSES, therapyStatusOf } from '../../../shared/therapy-status';
import { displayMedicine, MedicineSearch } from '../../medicine-search';
import { DispensingConfirmData, DispensingConfirmDialogComponent, DispensingConfirmResult } from '../dispensing-confirm-dialog/dispensing-confirm-dialog.component';

/**
 * Terapije pronadjenog pacijenta i izdavanje: broj kutija po lijeku i lijekovi van liste.
 * Enter u poljima ne radi nista: rucni skener ga salje poslije svakog koda, pa bi mogao pokrenuti izdavanje.
 */
@Component({
  selector: 'app-dispensing-form',
  standalone: false,
  templateUrl: './dispensing-form.component.html',
  styleUrl: './dispensing-form.component.scss',
})
export class DispensingFormComponent implements OnInit {
  private api = inject(DispensingsApiService);
  private stockApi = inject(StockApiService);
  private dialog = inject(MatDialog);
  private translate = inject(TranslateService);
  private toaster = inject(ToasterService);

  readonly found = input.required<LookupTherapiesResponse>();
  /** Podaci su zastarjeli (izdato je ili se lager promijenio): stranica ih ponovo ucita. */
  readonly refresh = output<void>();

  protected readonly statusClasses = THERAPY_STATUS_CLASSES;
  protected readonly statusOf = therapyStatusOf;
  protected readonly displayMedicine = displayMedicine;

  protected readonly form = new FormGroup({
    /** Id stavke terapije -> broj kutija. Polje postoji samo za lijek koji se danas moze izdati. */
    quantities: new FormRecord<FormControl<number | null>>({}),
    offList: new FormArray<ReturnType<typeof this.createOffListItem>>([], { validators: [uniqueMedicines] }),
  });
  /** Svaki red ima svoju pretragu, inace kucanje u jednom redu filtrira i ostale. */
  protected readonly medicineSearches: MedicineSearch[] = [];

  protected isSaving = false;
  protected errorMessage: string | null = null;
  private destroyed = false;

  constructor() {
    inject(DestroyRef).onDestroy(() => (this.destroyed = true));
  }

  ngOnInit(): void {
    for (const therapy of this.found().therapies) {
      for (const item of therapy.items) {
        const max = this.maxQuantity(item);
        if (max > 0) {
          this.form.controls.quantities.addControl(
            String(item.id),
            new FormControl<number | null>(null, [Validators.min(0), Validators.max(max), AppValidators.integer])
          );
        }
      }
    }
  }

  /** Najvise sto se danas moze izdati: ogranicava i terapija i lager. */
  protected maxQuantity(item: LookupTherapiesItemDto): number {
    return Math.min(item.boxesAllowedNow, item.availableQuantity);
  }

  protected quantityOf(item: LookupTherapiesItemDto): FormControl<number | null> | undefined {
    return this.form.controls.quantities.controls[String(item.id)];
  }

  /** Terapije iz kojih je upisan bar jedan lijek. */
  protected get selectedTherapies(): LookupTherapiesTherapyDto[] {
    return this.found().therapies.filter((therapy) => therapy.items.some((item) => !!this.quantityOf(item)?.value));
  }

  protected get hasSelection(): boolean {
    return this.selectedTherapies.length > 0 || this.form.controls.offList.length > 0;
  }

  /** Koliko pacijent placa za sve sto je trenutno upisano; neispravna polja se ne racunaju. */
  protected get total(): number {
    const therapyItems = this.found().therapies.flatMap((therapy) => therapy.items);
    const amounts = [
      ...therapyItems.map((item) => amountOf(item, this.quantityOf(item))),
      ...this.form.controls.offList.controls.map((row) => amountOf(row.controls.medicine.value, row.controls.quantity)),
    ];
    return roundMoney(amounts.reduce((sum, amount) => sum + amount, 0));
  }

  protected addOffListItem(): void {
    this.form.controls.offList.push(this.createOffListItem());
    this.medicineSearches.push(new MedicineSearch(this.stockApi, false));
  }

  protected removeOffListItem(index: number): void {
    this.form.controls.offList.removeAt(index);
    this.medicineSearches.splice(index, 1);
  }

  protected dispense(): void {
    this.form.markAllAsTouched();
    // Jedno izdavanje = jedna terapija (poruka je ispod dugmeta)
    if (this.form.invalid || this.isSaving || !this.hasSelection || this.selectedTherapies.length > 1) {
      return;
    }

    const therapy = this.selectedTherapies.at(0);
    const therapyItems = (therapy?.items ?? []).filter((item) => !!this.quantityOf(item)?.value);
    const offList = this.form.controls.offList.getRawValue();
    const { patient } = this.found();

    const data: DispensingConfirmData = {
      patientName: `${patient.firstName} ${patient.lastName}`,
      lines: [
        ...therapyItems.map((item) => ({
          name: `${item.medicineName} (${item.medicineForm})`,
          quantity: this.quantityOf(item)!.value!,
          offList: false,
          amount: amountOf(item, this.quantityOf(item)),
        })),
        ...this.form.controls.offList.controls.map(({ controls: { medicine, quantity } }) => ({
          name: displayMedicine(medicine.value),
          quantity: quantity.value!,
          offList: true,
          amount: amountOf(medicine.value, quantity),
        })),
      ],
      total: this.total,
    };
    const command: Omit<CreateDispensingCommand, 'paymentCurrency' | 'expectedPaymentAmount'> = {
      patientId: patient.id,
      therapyId: therapy?.id ?? null,
      therapyItems: therapyItems.map((item) => ({ therapyItemId: item.id, quantity: this.quantityOf(item)!.value! })),
      offListItems: offList.map((row) => ({
        medicineId: row.medicine!.medicineId,
        quantity: row.quantity!,
        prescriptionConfirmed: row.prescriptionConfirmed,
      })),
      expectedToPay: data.total,
    };

    this.dialog
      .open<DispensingConfirmDialogComponent, DispensingConfirmData, DispensingConfirmResult>(DispensingConfirmDialogComponent, {
        data,
        width: '480px',
      })
      .afterClosed()
      .subscribe((payment) => {
        if (payment) {
          this.save({ ...command, paymentCurrency: payment.currency, expectedPaymentAmount: payment.amount });
        }
      });
  }

  private save(command: CreateDispensingCommand): void {
    this.isSaving = true;
    this.errorMessage = null;

    // Bez takeUntilDestroyed: izdavanje se ne prekida, a poruka mora stici i ako je skeniran sljedeci pacijent
    this.api.create(command).subscribe({
      next: () => {
        this.toaster.success(this.translate.instant('DISPENSING.FORM.SAVED'));
        this.isSaving = false;
        // Ako je u medjuvremenu otvoren drugi pacijent, njegovi podaci se ne diraju
        if (!this.destroyed) {
          this.refresh.emit();
        }
      },
      error: (err: HttpErrorResponse) => {
        this.isSaving = false;
        this.errorMessage = getErrorMessage(err);
        if (this.destroyed) {
          this.toaster.error(this.errorMessage);
        }
      },
    });
  }

  private createOffListItem() {
    const item = new FormGroup({
      medicine: new FormControl<ListStockMedicinesQueryDto | null>(null, { validators: [Validators.required] }),
      quantity: new FormControl<number | null>(1, { validators: quantityValidators() }),
      prescriptionConfirmed: new FormControl(false, { nonNullable: true, validators: [Validators.requiredTrue] }),
    });

    // Najvise koliko ima na lageru, a to zavisi od izabranog lijeka
    item.controls.medicine.valueChanges.subscribe((medicine) => {
      item.controls.quantity.setValidators(quantityValidators(medicine?.totalAvailable));
      item.controls.quantity.updateValueAndValidity();
    });
    return item;
  }
}

/** Iznos za jedan lijek: 0 dok nije izabran ili dok broj kutija nije ispravan. */
function amountOf(medicine: { patientPaysPerBox: number } | null, quantity?: FormControl<number | null>): number {
  return medicine && quantity?.valid ? roundMoney(medicine.patientPaysPerBox * (quantity.value ?? 0)) : 0;
}

/** JavaScript racuna u double (0.1 + 0.2 = 0.30000000000000004), a server poredi tacan iznos. */
function roundMoney(amount: number): number {
  return Math.round(amount * 100) / 100;
}

function quantityValidators(max?: number) {
  const validators = [Validators.required, Validators.min(1), AppValidators.integer];
  return max === undefined ? validators : [...validators, Validators.max(max)];
}

function uniqueMedicines(items: AbstractControl): ValidationErrors | null {
  const rows = items.value as { medicine: ListStockMedicinesQueryDto | null }[];
  const ids = rows.filter((row) => row.medicine).map((row) => row.medicine!.medicineId);
  return new Set(ids).size === ids.length ? null : { duplicateMedicine: true };
}
