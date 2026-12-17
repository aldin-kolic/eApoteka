import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { buildHttpParams } from '../../core/models/build-http-params';
import { CreatedResponse } from '../../core/models/created-response';
import {
  ListUsersRequest,
  ListUsersResponse,
  CreateUserCommand,
  UpdateUserCommand,
  GetUserByIdQueryDto
} from './users-api.model';

@Injectable({
  providedIn: 'root'
})
export class UsersApiService {
    private readonly baseUrl = `${environment.apiUrl}/Users`;
    private http = inject(HttpClient);

    list(request?: ListUsersRequest): Observable<ListUsersResponse> {
        const params = request ? buildHttpParams(request) : undefined;
        return this.http.get<ListUsersResponse>(`${this.baseUrl}`, { params });
    }

    getById(id: number): Observable<GetUserByIdQueryDto> {
        return this.http.get<GetUserByIdQueryDto>(`${this.baseUrl}/${id}`);
    }

    create(payload: CreateUserCommand): Observable<CreatedResponse> {
        return this.http.post<CreatedResponse>(`${this.baseUrl}`, payload);
    }

    update(id: number, payload: UpdateUserCommand): Observable<void> {
        return this.http.put<void>(`${this.baseUrl}/${id}`, payload);
    }

    // Korisnici se ne brisu - samo se ukida / vraca pristup
    disable(id: number): Observable<void> {
        return this.http.put<void>(`${this.baseUrl}/${id}/disable`, {});
    }

    enable(id: number): Observable<void> {
        return this.http.put<void>(`${this.baseUrl}/${id}/enable`, {});
    }
}
