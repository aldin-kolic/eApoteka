/**
 * Kalendarski datum (bez vremena) između mat-datepickera i API-ja.
 *
 * mat-datepicker vraća Date u LOKALNOJ ponoći odabranog dana, a API radi sa UTC vremenom
 * ("...Z"). Da isti dan ne "pobjegne" za jedan dan zbog vremenske zone, datum šaljemo kao
 * UTC ponoć tog kalendarskog dana:
 *
 *   odabrano 15.10.2026. → "2026-10-15T00:00:00.000Z"
 *
 * i obrnuto, "2026-10-15T00:00:00Z" sa servera → Date za 15.10.2026. u datepickeru.
 * Za prikaz takvih datuma koristi DatePipe sa zonom 'UTC': {{ d | date: 'dd.MM.yyyy' : 'UTC' }}
 */

/** Date iz datepickera → ISO string (UTC ponoć istog kalendarskog dana). null ostaje null. */
export function toUtcDateIso(date: Date | null | undefined): string | null {
  if (!date) {
    return null;
  }
  return new Date(Date.UTC(date.getFullYear(), date.getMonth(), date.getDate())).toISOString();
}

/** ISO string sa servera → Date (lokalna ponoć istog UTC kalendarskog dana) za datepicker. */
export function fromUtcDateIso(iso: string | null | undefined): Date | null {
  if (!iso) {
    return null;
  }
  const utc = new Date(iso);
  if (Number.isNaN(utc.getTime())) {
    return null;
  }
  return new Date(utc.getUTCFullYear(), utc.getUTCMonth(), utc.getUTCDate());
}

/**
 * DATUM BEZ VREMENA (DateOnly na backendu, npr. datum rođenja) putuje kao "yyyy-MM-dd".
 *
 * Ne koristi date.toISOString(): datepicker daje lokalnu ponoć, a toISOString je pretvara u UTC.
 * U Sarajevu (UTC+1/+2) 12.04.1988. 00:00 postaje "1988-04-11T22:00:00.000Z" → dan ranije!
 * Zato "yyyy-MM-dd" slažemo iz lokalnih dijelova datuma (getFullYear/getMonth/getDate).
 */

/** Date iz datepickera → "yyyy-MM-dd". null ostaje null. */
export function toDateOnlyString(date: Date | null | undefined): string | null {
  if (!date) {
    return null;
  }
  const month = String(date.getMonth() + 1).padStart(2, '0');
  const day = String(date.getDate()).padStart(2, '0');
  return `${date.getFullYear()}-${month}-${day}`;
}

/** "yyyy-MM-dd" sa servera → Date (lokalna ponoć tog dana) za datepicker. */
export function fromDateOnlyString(value: string | null | undefined): Date | null {
  const match = value ? /^(\d{4})-(\d{2})-(\d{2})$/.exec(value) : null;
  if (!match) {
    return null;
  }
  return new Date(Number(match[1]), Number(match[2]) - 1, Number(match[3]));
}
