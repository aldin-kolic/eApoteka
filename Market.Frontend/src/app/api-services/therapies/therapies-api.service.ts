import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { buildHttpParams } from '../../core/models/build-http-params';
import { CreatedResponse } from '../../core/models/created-response';
import {
  CreateTherapyCommand,
  ListMyTherapiesRequest,
  ListMyTherapiesResponse,
  ListTherapiesRequest,
  ListTherapiesResponse,
  LookupTherapiesRequest,
  LookupTherapiesResponse
} from './therapies-api.model';

@Injectable({
  providedIn: 'root'
})
export class TherapiesApiService {
    private http = inject(HttpClient);

    list(patientId: number, request?: ListTherapiesRequest): Observable<ListTherapiesResponse> {
        const params = request ? buildHttpParams(request) : undefined;
        return this.http.get<ListTherapiesResponse>(`${environment.apiUrl}/Patients/${patientId}/Therapies`, { params });
    }

    listMy(request?: ListMyTherapiesRequest): Observable<ListMyTherapiesResponse> {
        const params = request ? buildHttpParams(request) : undefined;
        return this.http.get<ListMyTherapiesResponse>(`${environment.apiUrl}/Therapies/my`, { params });
    }

    /** Odgovor je fajl, a ne JSON - zato responseType 'blob'. */
    downloadPdf(id: number): Observable<Blob> {
        return this.http.get(`${environment.apiUrl}/Therapies/${id}/pdf`, { responseType: 'blob' });
    }

    /** POST iako samo cita: JMBG ne smije biti u adresi, jer adrese zavrse u logovima. */
    lookup(request: LookupTherapiesRequest): Observable<LookupTherapiesResponse> {
        return this.http.post<LookupTherapiesResponse>(`${environment.apiUrl}/Therapies/lookup`, request);
    }

    create(payload: CreateTherapyCommand): Observable<CreatedResponse> {
        return this.http.post<CreatedResponse>(`${environment.apiUrl}/Therapies`, payload);
    }
}
