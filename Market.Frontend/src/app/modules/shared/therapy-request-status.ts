import { TherapyRequestStatus } from '../../api-services/therapy-requests/therapy-requests-api.model';

/** Statusi za filter (redoslijed u padajucoj listi). */
export const THERAPY_REQUEST_STATUSES: TherapyRequestStatus[] = ['Pending', 'Approved', 'Rejected'];

/** Status -> boja oznake (pharmacist/_labels.scss). */
export const THERAPY_REQUEST_STATUS_CLASSES: Record<TherapyRequestStatus, string> = {
  Pending: 'warning',
  Approved: 'success',
  Rejected: 'danger'
};
