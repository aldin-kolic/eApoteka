import { Component, DestroyRef, inject, Input, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { ListFindingsQueryDto, ListFindingsRequest } from '../../../../api-services/findings/findings-api.model';
import { FindingsApiService } from '../../../../api-services/findings/findings-api.service';
import { BaseListPagedComponent } from '../../../../core/components/base-classes/base-list-paged-component';
import { getErrorMessage } from '../../../../core/interceptors/error-logging-interceptor.service';

/**
 * Kartica s nalazima specijalista jednog pacijenta (najnoviji prvi, paging).
 * Koristi se u kartonu pacijenta i na stranici zahtjeva za terapiju.
 */
@Component({
  selector: 'app-patient-findings',
  standalone: false,
  templateUrl: './patient-findings.component.html',
  styleUrl: './patient-findings.component.scss',
})
export class PatientFindingsComponent
  extends BaseListPagedComponent<ListFindingsQueryDto, ListFindingsRequest>
  implements OnInit {

  private findingsApi = inject(FindingsApiService);
  private destroyRef = inject(DestroyRef);

  @Input({ required: true }) patientId!: number;

  // Napomena (description) nije posebna kolona - prikazuje se ispod dijagnoze (dug tekst)
  readonly displayedColumns = ['findingDate', 'specialty', 'specialistName', 'diagnosis'];

  constructor() {
    super();
    this.request = new ListFindingsRequest();
  }

  ngOnInit(): void {
    this.initList();
  }

  protected loadPagedData(): void {
    this.startLoading();

    this.findingsApi
      .list(this.patientId, this.request)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (response) => {
          this.handlePageResult(response);
          this.stopLoading();
        },
        error: (err) => this.stopLoading(getErrorMessage(err))
      });
  }
}
