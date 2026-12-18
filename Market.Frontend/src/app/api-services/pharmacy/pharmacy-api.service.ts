import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { GetPharmacyQueryDto, UpdatePharmacyCommand } from './pharmacy-api.model';

@Injectable({
  providedIn: 'root'
})
export class PharmacyApiService {
    private readonly baseUrl = `${environment.apiUrl}/Pharmacy`;
    private http = inject(HttpClient);

    // Javno (bez prijave) - trebace i pocetnoj stranici
    get(): Observable<GetPharmacyQueryDto> {
        return this.http.get<GetPharmacyQueryDto>(`${this.baseUrl}`);
    }

    // Samo admin
    update(payload: UpdatePharmacyCommand): Observable<void> {
        return this.http.put<void>(`${this.baseUrl}`, payload);
    }
}
