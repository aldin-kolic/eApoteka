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
