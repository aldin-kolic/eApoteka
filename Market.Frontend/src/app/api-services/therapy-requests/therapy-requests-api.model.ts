import { BasePagedQuery } from '../../core/models/paging/base-paged-query';
import { PageResult } from '../../core/models/paging/page-result';

export type TherapyRequestStatus = 'Pending' | 'Approved' | 'Rejected';

export class ListMyTherapyRequestsRequest extends BasePagedQuery {
    /** null = svi statusi */
    status?: TherapyRequestStatus | null;
}

export interface ListMyTherapyRequestsQueryDto {
    id: number;
    medicineId: number;
    medicineName: string;
    medicineForm: string;
    note: string;
    status: TherapyRequestStatus;
    /** Razlog odbijanja (ili napomena doktora); null dok zahtjev nije obradjen. */
    doctorComment: string | null;
    doctorName: string;
    /** Pravo UTC vrijeme ("...Z"), a ne DateOnly. */
    createdAtUtc: string;
}

export type ListMyTherapyRequestsResponse = PageResult<ListMyTherapyRequestsQueryDto>;

/** Lista za doktora: zahtjevi poslani njemu. */
export class ListTherapyRequestsRequest extends BasePagedQuery {
    /** null = svi statusi */
    status?: TherapyRequestStatus | null;
}

export interface ListTherapyRequestsQueryDto {
    id: number;
    patientId: number;
    patientName: string;
    medicineName: string;
    medicineForm: string;
    note: string;
    status: TherapyRequestStatus;
    /** Pravo UTC vrijeme ("...Z"), a ne DateOnly. */
    createdAtUtc: string;
}

export type ListTherapyRequestsResponse = PageResult<ListTherapyRequestsQueryDto>;

export interface GetTherapyRequestByIdQueryDto extends ListTherapyRequestsQueryDto {
    /** DateOnly ("yyyy-MM-dd") */
    patientDateOfBirth: string;
    medicineId: number;
    /** Broj jedinica u jednom komadu (inzulin); null = dozira se u komadima. */
    medicineUnitsPerPiece: number | null;
    /** Razlog odbijanja; null dok zahtjev nije odbijen. */
    doctorComment: string | null;
    /** Terapija propisana iz ovog zahtjeva; null = još nije propisana. */
    therapyId: number | null;
}

export interface RejectTherapyRequestCommand {
    reason: string;
}

/** Pacijenta i doktora odredjuje backend iz tokena - zato ih ovdje nema. */
export interface CreateTherapyRequestCommand {
    medicineId: number;
    note: string;
}
