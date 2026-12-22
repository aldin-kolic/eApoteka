import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { buildHttpParams } from '../../core/models/build-http-params';
import { CreatedResponse } from '../../core/models/created-response';
import {
  CreateTherapyRequestCommand,
  ListMyTherapyRequestsRequest,
  ListMyTherapyRequestsResponse
} from './therapy-requests-api.model';

@Injectable({
  providedIn: 'root'
})
export class TherapyRequestsApiService {
    private readonly baseUrl = `${environment.apiUrl}/TherapyRequests`;
    private http = inject(HttpClient);

    /** Samo zahtjevi prijavljenog pacijenta. */
    listMy(request?: ListMyTherapyRequestsRequest): Observable<ListMyTherapyRequestsResponse> {
        const params = request ? buildHttpParams(request) : undefined;
        return this.http.get<ListMyTherapyRequestsResponse>(`${this.baseUrl}/my`, { params });
    }

    create(payload: CreateTherapyRequestCommand): Observable<CreatedResponse> {
        return this.http.post<CreatedResponse>(this.baseUrl, payload);
    }
}
