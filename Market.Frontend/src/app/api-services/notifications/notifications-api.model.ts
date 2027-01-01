import { BasePagedQuery } from '../../core/models/paging/base-paged-query';
import { PageResult } from '../../core/models/paging/page-result';

export type NotificationType = 
    | 'TherapyRequestApproved'
    | 'TherapyRequestRejected'
    | 'TherapyPrescribed'
    | 'LowStock'
    | 'BatchExpiring';

/** Obavijesti prijavljenog korisnika (uvijek najnovija prva). */
export class ListNotificationsRequest extends BasePagedQuery {
    unreadOnly = false;
}

export interface ListNotificationsQueryDto {
    id: number;
    type: NotificationType;
    /** Naziv lijeka ili dijagnoza; tekst se sklapa iz prevoda (NOTIFICATIONS.TYPES). */
    subject: string;
    /** Samo obavijesti o lageru */
    medicineId: number | null;
    /** Samo BatchExpiring: serija i njen rok ("yyyy-MM-dd") */
    batchNumber: string | null;
    expiryDate: string | null;
    isRead: boolean;
    createdAtUtc: string;
}

export type ListNotificationsResponse = PageResult<ListNotificationsQueryDto>;

export interface UnreadNotificationsCountDto {
    count: number;
}
