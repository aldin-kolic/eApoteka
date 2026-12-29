import { BasePagedQuery } from '../../core/models/paging/base-paged-query';
import { PageResult } from '../../core/models/paging/page-result';

export interface CreateDispensingTherapyItemDto {
    therapyItemId: number;
    /** Broj kutija. */
    quantity: number;
}

export interface CreateDispensingOffListItemDto {
    medicineId: number;
    /** Broj kutija. */
    quantity: number;
    prescriptionConfirmed: boolean;
}

/** Valute u kojima apoteka naplaćuje (BAM = KM). */
export type PaymentCurrency = 'BAM' | 'EUR';

/** Farmaceuta određuje backend iz tokena - zato ga ovdje nema. */
export interface CreateDispensingCommand {
    patientId: number;
    /** null kad se izdaju samo lijekovi van liste. */
    therapyId: number | null;
    therapyItems: CreateDispensingTherapyItemDto[];
    offListItems: CreateDispensingOffListItemDto[];
    /** Iznos u KM koji je farmaceut vidio; ako se cijena u međuvremenu promijenila, backend vraća 409. */
    expectedToPay: number;
    paymentCurrency: PaymentCurrency;
    /** Iznos u izabranoj valuti koji je farmaceut vidio; ako se kurs u međuvremenu promijenio, backend vraća 409. */
    expectedPaymentAmount: number;
}

/** Iznos povrata određuje backend: uvijek je jednak uplati. */
export interface CancelDispensingCommand {
    reason: string;
}

/** GET /Dispensings, najnovije prvo. */
export class ListDispensingsRequest extends BasePagedQuery {
    /** Bez njega vraća izdavanja svih pacijenata. */
    patientId?: number;
}

export type DispensingStatus = 'Completed' | 'Cancelled';

export interface ListDispensingsQueryDto {
    id: number;
    /** ISO string (UTC) */
    createdAtUtc: string;
    pharmacistName: string;
    status: DispensingStatus;
    /** U KM. */
    totalToPay: number;
    /** null = izdavanje od 0 KM, bez uplate. */
    payment: ListDispensingsQueryPaymentDto | null;
    /** null = nije stornirano. */
    cancellation: ListDispensingsQueryCancellationDto | null;
    items: ListDispensingsQueryItemDto[];
}

export interface ListDispensingsQueryPaymentDto {
    currencyCode: PaymentCurrency;
    amount: number;
    /** Kurs prema KM u trenutku uplate (1,95583 za EUR). */
    exchangeRate: number;
}

export interface ListDispensingsQueryCancellationDto {
    /** ISO string (UTC) */
    cancelledAtUtc: string;
    cancelledByName: string;
    reason: string;
}

/** Kutije iz jedne serije: lijek izdat iz dvije serije ima dvije stavke. */
export interface ListDispensingsQueryItemDto {
    id: number;
    medicineName: string;
    medicineForm: string;
    batchNumber: string;
    /** Broj kutija. */
    quantity: number;
}

export type ListDispensingsResponse = PageResult<ListDispensingsQueryDto>;
