import { BasePagedQuery } from '../../core/models/paging/base-paged-query';
import { PageResult } from '../../core/models/paging/page-result';

export type NotificationType = 'TherapyRequestApproved' | 'TherapyRequestRejected' | 'TherapyPrescribed';

/** Obavijesti prijavljenog korisnika (uvijek najnovija prva). */
export class ListNotificationsRequest extends BasePagedQuery {
    unreadOnly = false;
}

export interface ListNotificationsQueryDto {
    id: number;
    type: NotificationType;
    /** Naziv lijeka ili dijagnoza; tekst se sklapa iz prevoda (NOTIFICATIONS.TYPES). */
    subject: string;
    isRead: boolean;
    createdAtUtc: string;
}

export type ListNotificationsResponse = PageResult<ListNotificationsQueryDto>;

export interface UnreadNotificationsCountDto {
    count: number;
}
