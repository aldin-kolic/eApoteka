import { catchError, debounceTime, distinctUntilChanged, map, Observable, of, startWith, Subject, switchMap } from 'rxjs';
import { ListStockMedicinesQueryDto, ListStockMedicinesRequest } from '../../api-services/stock/stock-api.model';
import { StockApiService } from '../../api-services/stock/stock-api.service';

/** Tekst koji autocomplete prikaze u polju kad je lijek odabran ([displayWith]). */
export function displayMedicine(medicine: ListStockMedicinesQueryDto | null): string {
  return medicine ? `${medicine.name} (${medicine.form})` : '';
}

/**
 * Prijedlozi za mat-autocomplete "Lijek" (serije i izdavanje van liste).
 * Template na svako slovo zove search(tekst), a options$ daje do 10 lijekova sa servera.
 */
export class MedicineSearch {
  private readonly text$ = new Subject<string>();

  readonly options$: Observable<ListStockMedicinesQueryDto[]> = this.text$.pipe(
    startWith(''),              // prvi prijedlozi odmah, prije kucanja
    debounceTime(300),          // cekaj 300 ms pauze u kucanju
    distinctUntilChanged(),     // isti tekst -> ne pitaj ponovo
    switchMap((text) => {       // novi zahtjev otkazuje prethodni
      const request = new ListStockMedicinesRequest();
      request.search = text;
      request.isOnList = this.isOnList;
      return this.api.listMedicines(request).pipe(
        map((page) => page.items),
        catchError(() => of([]))  // greska -> nema prijedloga, ali pretraga radi dalje
      );
    })
  );

  /** isOnList: false = nudi samo lijekove van liste; bez vrijednosti = sve. */
  constructor(private readonly api: StockApiService, private readonly isOnList?: boolean) { }

  search(text: string): void {
    this.text$.next(text);
  }
}

export { parseMedicineId } from '../shared/medicine-lookup';
