import { toDateOnlyString } from '../../core/forms/utc-date';

export type TherapyStatus = 'ACTIVE' | 'UPCOMING' | 'FINISHED';

/** Status -> boja oznake (pharmacist/_labels.scss). */
export const THERAPY_STATUS_CLASSES: Record<TherapyStatus, string> = {
  ACTIVE: 'success',
  UPCOMING: 'warning',
  FINISHED: 'muted',
};

/** Neaktivna terapija je zavrsena ili jos nije pocela (pocetak moze biti u buducnosti). */
export function therapyStatusOf(therapy: { isActive: boolean; startDate: string }): TherapyStatus {
  if (therapy.isActive) {
    return 'ACTIVE';
  }
  // "yyyy-MM-dd" se kao tekst poredi isto kao datum
  return therapy.startDate > toDateOnlyString(new Date())! ? 'UPCOMING' : 'FINISHED';
}
