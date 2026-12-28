import { Component, DestroyRef, inject, Input, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { ListTherapiesQueryDto, ListTherapiesRequest } from '../../../../api-services/therapies/therapies-api.model';
import { TherapiesApiService } from '../../../../api-services/therapies/therapies-api.service';
import { BaseListPagedComponent } from '../../../../core/components/base-classes/base-list-paged-component';
import { getErrorMessage } from '../../../../core/interceptors/error-logging-interceptor.service';
import { TherapyPdfService } from '../../../shared/services/therapy-pdf.service';
import { THERAPY_STATUS_CLASSES, therapyStatusOf } from '../../../shared/therapy-status';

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

  readonly displayedColumns = ['period', 'diagnosis', 'medicines', 'status', 'actions'];
  readonly pdf = inject(TherapyPdfService);
  readonly statusClasses = THERAPY_STATUS_CLASSES;
  readonly statusOf = therapyStatusOf;

  constructor() {
    super();
    this.request = new ListTherapiesRequest();
  }

  ngOnInit(): void {
    this.initList();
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
