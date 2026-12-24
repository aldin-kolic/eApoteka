import { catchError, debounceTime, distinctUntilChanged, map, Observable, of, startWith, Subject, switchMap } from 'rxjs';
import { ListPatientsQueryDto, ListPatientsRequest } from '../../../api-services/patients/patients-api.model';
import { PatientsApiService } from '../../../api-services/patients/patients-api.service';

/** Tekst koji autocomplete prikaze u polju kad je pacijent odabran ([displayWith]). */
export function displayLookupPatient(patient: ListPatientsQueryDto | null): string {
  return patient ? `${patient.firstName} ${patient.lastName} (${patient.jmbg})` : '';
}

/** Prijedlozi za mat-autocomplete "Pacijent"; backend vraca samo pacijente prijavljenog doktora. */
export class PatientLookup {
  private readonly text$ = new Subject<string>();

  readonly options$: Observable<ListPatientsQueryDto[]> = this.text$.pipe(
    startWith(''),
    debounceTime(300),
    distinctUntilChanged(),
    switchMap((text) => {
      const request = new ListPatientsRequest();
      request.search = text;
      return this.api.list(request).pipe(
        map((page) => page.items),
        catchError(() => of([]))
      );
    })
  );

  constructor(private readonly api: PatientsApiService) { }

  search(text: string): void {
    this.text$.next(text);
  }
}
