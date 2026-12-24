import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { buildHttpParams } from '../../core/models/build-http-params';
import { CreatedResponse } from '../../core/models/created-response';
import {
  CreateTherapyCommand,
  ListTherapiesRequest,
  ListTherapiesResponse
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

    create(payload: CreateTherapyCommand): Observable<CreatedResponse> {
        return this.http.post<CreatedResponse>(`${environment.apiUrl}/Therapies`, payload);
    }
}
