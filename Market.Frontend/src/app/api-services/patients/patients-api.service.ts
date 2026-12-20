import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { buildHttpParams } from '../../core/models/build-http-params';
import { CreatedResponse } from '../../core/models/created-response';
import {
  ListPatientsRequest,
  ListPatientsResponse,
  GetPatientByIdQueryDto,
  CreatePatientCommand,
  UpdatePatientCommand,
  JmbgAvailableResponse
} from './patients-api.model';

@Injectable({
  providedIn: 'root'
})
export class PatientsApiService {
    private readonly baseUrl = `${environment.apiUrl}/Patients`;
    private http = inject(HttpClient);

    list(request?: ListPatientsRequest): Observable<ListPatientsResponse> {
        const params = request ? buildHttpParams(request) : undefined;
        return this.http.get<ListPatientsResponse>(`${this.baseUrl}`, { params });
    }

    getById(id: number): Observable<GetPatientByIdQueryDto> {
        return this.http.get<GetPatientByIdQueryDto>(`${this.baseUrl}/${id}`);
    }

    create(payload: CreatePatientCommand): Observable<CreatedResponse> {
        return this.http.post<CreatedResponse>(`${this.baseUrl}`, payload);
    }

    update(id: number, payload: UpdatePatientCommand): Observable<void> {
        return this.http.put<void>(`${this.baseUrl}/${id}`, payload);
    }

    /**
     * Da li je JMBG slobodan (u cijeloj bazi). Kod izmjene se salje excludeId,
     * da pacijent ne bude "duplikat" sam sebi.
     */
    isJmbgAvailable(jmbg: string, excludeId?: number | null): Observable<JmbgAvailableResponse> {
        const params = buildHttpParams({ jmbg, excludeId: excludeId ?? null });
        return this.http.get<JmbgAvailableResponse>(`${this.baseUrl}/jmbg-available`, { params });
    }
}
