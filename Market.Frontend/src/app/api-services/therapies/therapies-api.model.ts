import { BasePagedQuery } from '../../core/models/paging/base-paged-query';
import { PageResult } from '../../core/models/paging/page-result';

// StartDate i EndDate su na backendu DateOnly -> u JSON-u string "yyyy-MM-dd".

/** Terapije jednog pacijenta (uvijek najnovija prva) - samo paging. */
export class ListTherapiesRequest extends BasePagedQuery {
}

export interface ListTherapiesQueryItemDto {
    medicineId: number;
    medicineName: string;
    medicineForm: string;
    /** "ujutro-podne-naveče", npr. "1-0-1" */
    dosage: string;
    /** Doziranje je u jedinicama (inzulin), a ne u komadima. */
    isDosedInUnits: boolean;
    boxesNeeded: number;
    packageSize: number;
    instructions: string | null;
}

export interface ListTherapiesQueryDto {
    id: number;
    diagnosisCode: string;
    diagnosis: string;
    startDate: string;
    endDate: string;
    durationDays: number;
    isActive: boolean;
    items: ListTherapiesQueryItemDto[];
}

export type ListTherapiesResponse = PageResult<ListTherapiesQueryDto>;

/** Terapije prijavljenog pacijenta (uvijek najnovija prva) - samo paging. */
export class ListMyTherapiesRequest extends BasePagedQuery {
}

export interface ListMyTherapiesQueryItemDto extends ListTherapiesQueryItemDto {
    /** Koliko kutija pacijent još može podići. */
    boxesRemaining: number;
}

export interface ListMyTherapiesQueryDto extends Omit<ListTherapiesQueryDto, 'items'> {
    doctorName: string;
    /** Tekst koji se crta kao QR kod. */
    qrCode: string;
    items: ListMyTherapiesQueryItemDto[];
}

export type ListMyTherapiesResponse = PageResult<ListMyTherapiesQueryDto>;

export interface CreateTherapyItemDto {
    medicineId: number;
    dosage: string;
    instructions: string | null;
}

/** Doktora određuje backend iz tokena - zato ga ovdje nema. */
export interface CreateTherapyCommand {
    patientId: number;
    therapyRequestId: number | null;
    specialistFindingId: number | null;
    diagnosisCode: string;
    diagnosis: string;
    startDate: string;
    durationDays: number;
    items: CreateTherapyItemDto[];
}
