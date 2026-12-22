import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { buildHttpParams } from '../../core/models/build-http-params';
import { CreatedResponse } from '../../core/models/created-response';
import {
  ListMedicinesRequest,
  ListMedicinesResponse,
  LookupMedicinesRequest,
  LookupMedicinesResponse,
  CreateMedicineCommand,
  UpdateMedicineCommand,
  GetMedicineByIdQueryDto
} from './medicines-api.model';

@Injectable({
  providedIn: 'root'
})
export class MedicinesApiService {
    private readonly baseUrl = `${environment.apiUrl}/Medicines`;
    private http = inject(HttpClient);

    list(request?: ListMedicinesRequest): Observable<ListMedicinesResponse> {
        const params = request ? buildHttpParams(request) : undefined;
        return this.http.get<ListMedicinesResponse>(`${this.baseUrl}`, { params });
    }

    lookup(request?: LookupMedicinesRequest): Observable<LookupMedicinesResponse> {
        const params = request ? buildHttpParams(request) : undefined;
        return this.http.get<LookupMedicinesResponse>(`${this.baseUrl}/lookup`, { params });
    }

    getById(id: number): Observable<GetMedicineByIdQueryDto> {
        return this.http.get<GetMedicineByIdQueryDto>(`${this.baseUrl}/${id}`);
    }

    create(payload: CreateMedicineCommand): Observable<CreatedResponse> {
        return this.http.post<CreatedResponse>(`${this.baseUrl}`, payload);
    }

    update(id: number, payload: UpdateMedicineCommand): Observable<void> {
        return this.http.put<void>(`${this.baseUrl}/${id}`, payload);
    }

    delete(id: number): Observable<void> {
        return this.http.delete<void>(`${this.baseUrl}/${id}`);
    }
}