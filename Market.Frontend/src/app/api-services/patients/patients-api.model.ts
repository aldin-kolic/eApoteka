import { BasePagedQuery } from '../../core/models/paging/base-paged-query';
import { PageResult } from '../../core/models/paging/page-result';

// Backend vraca samo pacijente prijavljenog doktora (DoctorId se uzima iz tokena).
// DateOfBirth je na backendu DateOnly -> u JSON-u dolazi i odlazi kao string "yyyy-MM-dd".

export class ListPatientsRequest extends BasePagedQuery {
    search?: string | null;
    sortBy?: string | null;
    sortDescending?: boolean;
}

export interface ListPatientsQueryDto {
    id: number;
    jmbg: string;
    firstName: string;
    lastName: string;
    dateOfBirth: string;
    phone: string | null;
    address: string | null;
    city: string | null;
}

export type ListPatientsResponse = PageResult<ListPatientsQueryDto>;

export interface GetPatientByIdQueryDto {
    id: number;
    jmbg: string;
    firstName: string;
    lastName: string;
    dateOfBirth: string;
    phone: string | null;
    address: string | null;
    city: string | null;
}

export interface CreatePatientCommand {
    jmbg: string;
    firstName: string;
    lastName: string;
    dateOfBirth: string;
    phone: string | null;
    address: string | null;
    city: string | null;
}

export interface UpdatePatientCommand {
    jmbg: string;
    firstName: string;
    lastName: string;
    dateOfBirth: string;
    phone: string | null;
    address: string | null;
    city: string | null;
}

/** GET /Patients/jmbg-available - samo da/ne (ne otkriva ciji je pacijent). */
export interface JmbgAvailableResponse {
    available: boolean;
}
