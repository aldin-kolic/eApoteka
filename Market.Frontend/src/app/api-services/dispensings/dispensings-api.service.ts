import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { CreatedResponse } from '../../core/models/created-response';
import { CreateDispensingCommand } from './dispensings-api.model';

@Injectable({
  providedIn: 'root'
})
export class DispensingsApiService {
    private http = inject(HttpClient);

    create(payload: CreateDispensingCommand): Observable<CreatedResponse> {
        return this.http.post<CreatedResponse>(`${environment.apiUrl}/Dispensings`, payload);
    }
}
