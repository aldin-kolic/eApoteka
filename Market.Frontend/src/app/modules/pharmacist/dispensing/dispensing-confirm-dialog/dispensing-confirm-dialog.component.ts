import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { BehaviorSubject, catchError, map, Observable, of, startWith, switchMap } from 'rxjs';
import { CurrenciesApiService } from '../../../../api-services/currencies/currencies-api.service';
import { PaymentCurrency } from '../../../../api-services/dispensings/dispensings-api.model';
import { getErrorMessage } from '../../../../core/interceptors/error-logging-interceptor.service';

export interface DispensingConfirmData {
  patientName: string;
  lines: { name: string; quantity: number; offList: boolean; amount: number }[];
  /** Koliko pacijent placa, u KM. */
  total: number;
}

/** Valuta i iznos koje je farmaceut vidio kad je potvrdio izdavanje. */
export interface DispensingConfirmResult {
  currency: PaymentCurrency;
  amount: number;
}

interface PaymentState {
  currency: PaymentCurrency;
  /** Iznos u izabranoj valuti; null dok ne stigne sa servera ili ako kursa nema. */
  amount: number | null;
  /** Koliko eura vrijedi 1 KM. */
  rate?: number;
  error?: string;
}

/** Potvrda prije izdavanja: kome i sta se izdaje i u kojoj valuti se placa. Rezultat vraca samo na "Izdaj". */
@Component({
  selector: 'app-dispensing-confirm-dialog',
  standalone: false,
  templateUrl: './dispensing-confirm-dialog.component.html',
  styleUrl: './dispensing-confirm-dialog.component.scss',
})
export class DispensingConfirmDialogComponent {
  private currenciesApi = inject(CurrenciesApiService);
  private dialogRef = inject<MatDialogRef<DispensingConfirmDialogComponent, DispensingConfirmResult>>(MatDialogRef);
  readonly data = inject<DispensingConfirmData>(MAT_DIALOG_DATA);

  private readonly currency$ = new BehaviorSubject<PaymentCurrency>('BAM');

  /** switchMap odbaci prethodni zahtjev, pa zakasnio odgovor za EUR ne moze pregaziti izabrane KM. */
  protected readonly payment = toSignal(this.currency$.pipe(switchMap((currency) => this.loadPayment(currency))), {
    requireSync: true,
  });

  protected selectCurrency(currency: PaymentCurrency): void {
    this.currency$.next(currency);
  }

  protected confirm(): void {
    const { currency, amount } = this.payment();
    if (amount !== null) {
      this.dialogRef.close({ currency, amount });
    }
  }

  /** Eure racuna server, da iznos i zaokruzivanje budu isti kao pri naplati. */
  private loadPayment(currency: PaymentCurrency): Observable<PaymentState> {
    if (currency === 'BAM') {
      return of({ currency, amount: this.data.total });
    }

    return this.currenciesApi.convert({ amount: this.data.total, from: 'BAM', to: currency }).pipe(
      map((result): PaymentState => ({ currency, amount: result.convertedAmount, rate: result.rate })),
      catchError((err: HttpErrorResponse) => of<PaymentState>({ currency, amount: null, error: getErrorMessage(err) })),
      startWith<PaymentState>({ currency, amount: null })
    );
  }
}
