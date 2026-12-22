import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { buildHttpParams } from '../../core/models/build-http-params';
import { CreatedResponse } from '../../core/models/created-response';
import {
  CreateTherapyRequestCommand,
  GetTherapyRequestByIdQueryDto,
  ListMyTherapyRequestsRequest,
  ListMyTherapyRequestsResponse,
  ListTherapyRequestsRequest,
  ListTherapyRequestsResponse,
  RejectTherapyRequestCommand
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

    /** Doktor: zahtjevi poslani njemu. */
    list(request?: ListTherapyRequestsRequest): Observable<ListTherapyRequestsResponse> {
        const params = request ? buildHttpParams(request) : undefined;
        return this.http.get<ListTherapyRequestsResponse>(this.baseUrl, { params });
    }

    getById(id: number): Observable<GetTherapyRequestByIdQueryDto> {
        return this.http.get<GetTherapyRequestByIdQueryDto>(`${this.baseUrl}/${id}`);
    }

    approve(id: number): Observable<void> {
        return this.http.put<void>(`${this.baseUrl}/${id}/approve`, {});
    }

    reject(id: number, payload: RejectTherapyRequestCommand): Observable<void> {
        return this.http.put<void>(`${this.baseUrl}/${id}/reject`, payload);
    }
}
