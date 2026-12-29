import { BasePagedQuery } from '../../core/models/paging/base-paged-query';
import { PageResult } from '../../core/models/paging/page-result';

// ExpiryDate / NearestExpiry su na backendu DateOnly -> u JSON-u string "yyyy-MM-dd".

export type ExpiryStatus = 'All' | 'Expiring' | 'Expired';

export class ListStockBatchesRequest extends BasePagedQuery {
    medicineId?: number | null;
    expiryStatus?: ExpiryStatus;
    onlyAvailable?: boolean;
    sortBy?: string | null;
    sortDescending?: boolean;
}

export interface ListStockBatchesQueryDto {
    id: number;
    medicineId: number;
    medicineName: string;
    medicineForm: string;
    batchNumber: string;
    expiryDate: string;
    quantityReceived: number;
    quantityAvailable: number;
    isExpired: boolean;
    isExpiringSoon: boolean;
}

export type ListStockBatchesResponse = PageResult<ListStockBatchesQueryDto>;

export class ListStockMedicinesRequest extends BasePagedQuery {
    medicineId?: number | null;
    search?: string | null;
    /** false = samo lijekovi van liste; bez vrijednosti = svi. */
    isOnList?: boolean;
    onlyBelowMinimum?: boolean;
    sortBy?: string | null;
    sortDescending?: boolean;
}

export interface ListStockMedicinesQueryDto {
    medicineId: number;
    name: string;
    form: string;
    atcCode: string;
    minStockLevel: number;
    /** Samo neistekle serije (istekle se ne smiju izdati). */
    totalAvailable: number;
    expiredQuantity: number;
    belowMinimum: boolean;
    nearestExpiry: string | null;
    isExpiringSoon: boolean;
    /** Lijek s liste: placa se participacija. Van liste: puna cijena. */
    isOnList: boolean;
    /** Puna cijena jedne kutije, u KM. */
    unitPrice: number;
    /** Koliko pacijent placa po kutiji, u KM. */
    patientPaysPerBox: number;
}

export type ListStockMedicinesResponse = PageResult<ListStockMedicinesQueryDto>;

export interface CreateStockBatchCommand {
    medicineId: number;
    batchNumber: string;
    expiryDate: string;
    quantity: number;
}
