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
    /** Id stavke terapije. */
    id: number;
    /** Koliko kutija pacijent još može podići do kraja terapije (propušteni mjeseci propadaju). */
    boxesRemaining: number;
    /** Koliko kutija može podići danas. */
    boxesAllowedNow: number;
    /** Od kojeg dana može podići sljedeće kutije ("yyyy-MM-dd"); null = nema više podizanja. */
    nextPickupDate: string | null;
}

export interface ListMyTherapiesQueryDto extends Omit<ListTherapiesQueryDto, 'items'> {
    doctorName: string;
    /** Tekst koji se crta kao QR kod. */
    qrCode: string;
    items: ListMyTherapiesQueryItemDto[];
}

export type ListMyTherapiesResponse = PageResult<ListMyTherapiesQueryDto>;

/** Kod je JMBG pacijenta ili QR kod terapije. */
export interface LookupTherapiesRequest {
    code: string;
}

export interface LookupTherapiesPatientDto {
    id: number;
    firstName: string;
    lastName: string;
    dateOfBirth: string;
}

export interface LookupTherapiesItemDto extends ListMyTherapiesQueryItemDto {
    /** Koliko kutija ima na lageru (bez isteklih serija). */
    availableQuantity: number;
    /** Lijek s liste: placa se participacija. Van liste: puna cijena. */
    isOnList: boolean;
    /** Puna cijena jedne kutije, u KM. */
    unitPrice: number;
    /** Koliko pacijent placa po kutiji, u KM. */
    patientPaysPerBox: number;
}

/** Bez dijagnoze i QR koda: farmaceutu za izdavanje ne trebaju. */
export interface LookupTherapiesTherapyDto
    extends Omit<ListMyTherapiesQueryDto, 'diagnosisCode' | 'diagnosis' | 'qrCode' | 'items'> {
    items: LookupTherapiesItemDto[];
}

export interface LookupTherapiesResponse {
    patient: LookupTherapiesPatientDto;
    therapies: LookupTherapiesTherapyDto[];
}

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
