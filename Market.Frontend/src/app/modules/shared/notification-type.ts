import { NotificationType } from '../../api-services/notifications/notifications-api.model';

/** Vrsta obavijesti -> ikona, boja ikone i stranica koju obavijest otvara. */
export const NOTIFICATION_TYPES: Record<NotificationType, { icon: string; color: string; link: string }> = {
  TherapyRequestApproved: { icon: 'check_circle', color: 'success', link: '/client/therapy-requests' },
  TherapyRequestRejected: { icon: 'cancel', color: 'danger', link: '/client/therapy-requests' },
  TherapyPrescribed: { icon: 'medication', color: 'info', link: '/client/therapies' }
};
