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

/** Pacijenta i doktora odredjuje backend iz tokena - zato ih ovdje nema. */
export interface CreateTherapyRequestCommand {
    medicineId: number;
    note: string;
}
