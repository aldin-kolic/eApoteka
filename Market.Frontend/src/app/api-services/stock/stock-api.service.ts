import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { buildHttpParams } from '../../core/models/build-http-params';
import { CreatedResponse } from '../../core/models/created-response';
import {
  ListStockBatchesRequest,
  ListStockBatchesResponse,
  ListStockMedicinesRequest,
  ListStockMedicinesResponse,
  CreateStockBatchCommand
} from './stock-api.model';

@Injectable({
  providedIn: 'root'
})
export class StockApiService {
    private readonly baseUrl = `${environment.apiUrl}/Stock`;
    private http = inject(HttpClient);

    listBatches(request?: ListStockBatchesRequest): Observable<ListStockBatchesResponse> {
        const params = request ? buildHttpParams(request) : undefined;
        return this.http.get<ListStockBatchesResponse>(`${this.baseUrl}/batches`, { params });
    }

    listMedicines(request?: ListStockMedicinesRequest): Observable<ListStockMedicinesResponse> {
        const params = request ? buildHttpParams(request) : undefined;
        return this.http.get<ListStockMedicinesResponse>(`${this.baseUrl}/medicines`, { params });
    }

    createBatch(payload: CreateStockBatchCommand): Observable<CreatedResponse> {
        return this.http.post<CreatedResponse>(`${this.baseUrl}/batches`, payload);
    }
}
