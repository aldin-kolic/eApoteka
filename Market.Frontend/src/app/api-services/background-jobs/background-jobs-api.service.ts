import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { buildHttpParams } from '../../core/models/build-http-params';
import {
  BackgroundJobRunDto,
  DailyStockCheckStatusDto,
  ListBackgroundJobRunsRequest,
  ListBackgroundJobRunsResponse
} from './background-jobs-api.model';

@Injectable({
  providedIn: 'root'
})
export class BackgroundJobsApiService {
    private readonly baseUrl = `${environment.apiUrl}/BackgroundJobs`;
    private http = inject(HttpClient);

    listRuns(request?: ListBackgroundJobRunsRequest): Observable<ListBackgroundJobRunsResponse> {
        const params = request ? buildHttpParams(request) : undefined;
        return this.http.get<ListBackgroundJobRunsResponse>(`${this.baseUrl}/runs`, { params });
    }

    getDailyStockCheckStatus(): Observable<DailyStockCheckStatusDto> {
        return this.http.get<DailyStockCheckStatusDto>(`${this.baseUrl}/daily-stock-check`);
    }

    /** Čeka kraj provjere. Uspješan odgovor ne znači i uspješnu provjeru: rezultat je u polju status. */
    runDailyStockCheck(): Observable<BackgroundJobRunDto> {
        return this.http.post<BackgroundJobRunDto>(`${this.baseUrl}/daily-stock-check/run`, null);
    }
}
