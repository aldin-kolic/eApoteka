import { catchError, debounceTime, distinctUntilChanged, map, Observable, of, startWith, Subject, switchMap } from 'rxjs';
import { LookupMedicinesQueryDto, LookupMedicinesRequest } from '../../api-services/medicines/medicines-api.model';
import { MedicinesApiService } from '../../api-services/medicines/medicines-api.service';

/** Tekst koji autocomplete prikaze u polju kad je lijek odabran ([displayWith]). */
export function displayLookupMedicine(medicine: LookupMedicinesQueryDto | null): string {
  return medicine ? `${medicine.name} (${medicine.form})` : '';
}

/**
 * Prijedlozi za mat-autocomplete "Lijek" preko /Medicines/lookup (smije svaki prijavljeni).
 * Farmaceut ima svoju pretragu nad lagerom: pharmacist/medicine-search.ts.
 */
export class MedicineLookup {
  private readonly text$ = new Subject<string>();

  readonly options$: Observable<LookupMedicinesQueryDto[]> = this.text$.pipe(
    startWith(''),
    debounceTime(300),
    distinctUntilChanged(),
    switchMap((text) => {
      const request = new LookupMedicinesRequest();
      request.search = text;
      return this.api.lookup(request).pipe(
        map((page) => page.items),
        catchError(() => of([]))
      );
    })
  );

  constructor(private readonly api: MedicinesApiService) { }

  search(text: string): void {
    this.text$.next(text);
  }
}

/** ?medicineId=5 -> 5; bez parametra ili besmislen -> null. */
export function parseMedicineId(value: string | null): number | null {
  const id = Number(value);
  return Number.isInteger(id) && id > 0 ? id : null;
}
