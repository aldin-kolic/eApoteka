import { Component, DestroyRef, inject, Input, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { ListTherapiesQueryDto, ListTherapiesRequest } from '../../../../api-services/therapies/therapies-api.model';
import { TherapiesApiService } from '../../../../api-services/therapies/therapies-api.service';
import { BaseListPagedComponent } from '../../../../core/components/base-classes/base-list-paged-component';
import { toDateOnlyString } from '../../../../core/forms/utc-date';
import { getErrorMessage } from '../../../../core/interceptors/error-logging-interceptor.service';

type TherapyStatus = 'ACTIVE' | 'UPCOMING' | 'FINISHED';

/** Status -> boja oznake (pharmacist/_labels.scss). */
const STATUS_CLASSES: Record<TherapyStatus, string> = {
  ACTIVE: 'success',
  UPCOMING: 'warning',
  FINISHED: 'muted',
};

/** Kartica s terapijama jednog pacijenta u kartonu (najnovija prva, paging). */
@Component({
  selector: 'app-patient-therapies',
  standalone: false,
  templateUrl: './patient-therapies.component.html',
  styleUrl: './patient-therapies.component.scss',
})
export class PatientTherapiesComponent
  extends BaseListPagedComponent<ListTherapiesQueryDto, ListTherapiesRequest>
  implements OnInit {

  private therapiesApi = inject(TherapiesApiService);
  private destroyRef = inject(DestroyRef);

  @Input({ required: true }) patientId!: number;

  readonly displayedColumns = ['period', 'diagnosis', 'medicines', 'status'];
  readonly statusClasses = STATUS_CLASSES;

  constructor() {
    super();
    this.request = new ListTherapiesRequest();
  }

  ngOnInit(): void {
    this.initList();
  }

  /** Neaktivna terapija je zavrsena ili jos nije pocela (pocetak moze biti u buducnosti). */
  statusOf(therapy: ListTherapiesQueryDto): TherapyStatus {
    if (therapy.isActive) {
      return 'ACTIVE';
    }
    // "yyyy-MM-dd" se kao tekst poredi isto kao datum
    return therapy.startDate > toDateOnlyString(new Date())! ? 'UPCOMING' : 'FINISHED';
  }

  protected loadPagedData(): void {
    this.startLoading();

    this.therapiesApi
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
