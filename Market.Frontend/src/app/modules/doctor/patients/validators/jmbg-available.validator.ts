import { AbstractControl, AsyncValidatorFn, ValidationErrors } from '@angular/forms';
import { catchError, map, Observable, of, switchMap, timer } from 'rxjs';
import { PatientsApiService } from '../../../../api-services/patients/patients-api.service';

/**
 * ASYNC VALIDATOR – JMBG ne smije već postojati u bazi (pita server: GET /Patients/jmbg-available).
 *
 *   jmbg: new FormControl('', {
 *     validators: [Validators.required, AppValidators.jmbg],
 *     asyncValidators: [jmbgAvailableValidator(api, patientId)]
 *   })
 *
 * Kako radi:
 * - Angular ga pokreće tek kad SVI sinhroni validatori prođu: neispravan JMBG ne ide na server.
 * - Dok čeka odgovor, kontrola je PENDING → template prikazuje "Provjera JMBG-a…",
 *   a onSubmit (BaseFormComponent) ne snima dok je forma pending.
 * - Kad se vrijednost promijeni, Angular OTKAŽE prethodni poziv. Zato timer(400) prije
 *   HTTP poziva radi kao debounce: dok korisnik kuca, zahtjev se ni ne pošalje.
 * - Greška: { jmbgTaken: true }.
 *
 * Server je i dalje izvor istine: create/update ponovo provjeravaju JMBG (409), jer neko
 * drugi može dodati pacijenta s istim JMBG-om između provjere i snimanja.
 *
 * @param excludeId kod izmjene: id pacijenta koji se uređuje (sam sebi nije duplikat)
 */
export function jmbgAvailableValidator(
  api: PatientsApiService,
  excludeId?: number | null
): AsyncValidatorFn {
  return (control: AbstractControl): Observable<ValidationErrors | null> => {
    const jmbg = String(control.value ?? '').trim();

    // nepromijenjen JMBG (npr. odmah po učitavanju forme za izmjenu) → nema poziva
    if (!jmbg || control.pristine) {
      return of(null);
    }

    return timer(400).pipe(
      switchMap(() => api.isJmbgAvailable(jmbg, excludeId)),
      map((response) => (response.available ? null : { jmbgTaken: true })),
      // provjera nije uspjela (mreža, server) → ne blokiraj formu; server provjerava pri snimanju
      catchError(() => of(null))
    );
  };
}
