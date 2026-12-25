import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { buildHttpParams } from '../../core/models/build-http-params';
import {
  ListNotificationsRequest,
  ListNotificationsResponse,
  UnreadNotificationsCountDto
} from './notifications-api.model';

@Injectable({
  providedIn: 'root'
})
export class NotificationsApiService {
    private readonly baseUrl = `${environment.apiUrl}/Notifications`;
    private http = inject(HttpClient);

    list(request?: ListNotificationsRequest): Observable<ListNotificationsResponse> {
        const params = request ? buildHttpParams(request) : undefined;
        return this.http.get<ListNotificationsResponse>(this.baseUrl, { params });
    }

    getUnreadCount(): Observable<UnreadNotificationsCountDto> {
        return this.http.get<UnreadNotificationsCountDto>(`${this.baseUrl}/unread-count`);
    }

    markAsRead(id: number): Observable<void> {
        return this.http.put<void>(`${this.baseUrl}/${id}/read`, null);
    }

    markAllAsRead(): Observable<void> {
        return this.http.put<void>(`${this.baseUrl}/read-all`, null);
    }
}
