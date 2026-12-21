import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { buildHttpParams } from '../../core/models/build-http-params';
import { CreatedResponse } from '../../core/models/created-response';
import {
  ListFindingsRequest,
  ListFindingsResponse,
  CreateFindingCommand
} from './findings-api.model';

@Injectable({
  providedIn: 'root'
})
export class FindingsApiService {
    private http = inject(HttpClient);

    /** Nalaz uvijek pripada pacijentu -> URL se gradi od patientId. */
    private url(patientId: number): string {
        return `${environment.apiUrl}/Patients/${patientId}/Findings`;
    }

    list(patientId: number, request?: ListFindingsRequest): Observable<ListFindingsResponse> {
        const params = request ? buildHttpParams(request) : undefined;
        return this.http.get<ListFindingsResponse>(this.url(patientId), { params });
    }

    create(patientId: number, payload: CreateFindingCommand): Observable<CreatedResponse> {
        return this.http.post<CreatedResponse>(this.url(patientId), payload);
    }
}
