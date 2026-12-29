import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { buildHttpParams } from '../../core/models/build-http-params';
import { CreatedResponse } from '../../core/models/created-response';
import {
  CancelDispensingCommand,
  CreateDispensingCommand,
  ListDispensingsRequest,
  ListDispensingsResponse
} from './dispensings-api.model';

@Injectable({
  providedIn: 'root'
})
export class DispensingsApiService {
    private readonly baseUrl = `${environment.apiUrl}/Dispensings`;
    private http = inject(HttpClient);

    list(request: ListDispensingsRequest): Observable<ListDispensingsResponse> {
        return this.http.get<ListDispensingsResponse>(this.baseUrl, { params: buildHttpParams(request) });
    }

    create(payload: CreateDispensingCommand): Observable<CreatedResponse> {
        return this.http.post<CreatedResponse>(this.baseUrl, payload);
    }

    /** Storno: vraća kutije na lager i novac pacijentu. */
    cancel(id: number, payload: CancelDispensingCommand): Observable<void> {
        return this.http.put<void>(`${this.baseUrl}/${id}/cancel`, payload);
    }
}
