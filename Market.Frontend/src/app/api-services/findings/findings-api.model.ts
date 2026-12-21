import { BasePagedQuery } from '../../core/models/paging/base-paged-query';
import { PageResult } from '../../core/models/paging/page-result';

// Nalazi specijalista su ugnijezdjeni pod pacijenta: /Patients/{patientId}/Findings.
// patientId ide u URL (ne u request/body). Backend vraca samo nalaze pacijenata
// prijavljenog doktora (tudji pacijent -> 404).
// FindingDate je na backendu DateOnly -> u JSON-u string "yyyy-MM-dd".

/** Lista nema pretragu ni sortiranje (uvijek najnoviji prvi) - samo paging. */
export class ListFindingsRequest extends BasePagedQuery {
}

export interface ListFindingsQueryDto {
    id: number;
    findingDate: string;
    specialistName: string;
    specialty: string;
    diagnosisCode: string;
    diagnosis: string;
    description: string;
}

export type ListFindingsResponse = PageResult<ListFindingsQueryDto>;

export interface CreateFindingCommand {
    findingDate: string;
    specialistName: string;
    specialty: string;
    diagnosisCode: string;
    diagnosis: string;
    description: string;
}
