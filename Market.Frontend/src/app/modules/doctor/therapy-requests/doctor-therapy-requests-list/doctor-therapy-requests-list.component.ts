import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import {
  ListTherapyRequestsQueryDto,
  ListTherapyRequestsRequest,
  TherapyRequestStatus
} from '../../../../api-services/therapy-requests/therapy-requests-api.model';
import { TherapyRequestsApiService } from '../../../../api-services/therapy-requests/therapy-requests-api.service';
import { BaseListPagedComponent } from '../../../../core/components/base-classes/base-list-paged-component';
import { getErrorMessage } from '../../../../core/interceptors/error-logging-interceptor.service';
import { THERAPY_REQUEST_STATUS_CLASSES, THERAPY_REQUEST_STATUSES } from '../../../shared/therapy-request-status';

/**
 * Zahtjevi poslani prijavljenom doktoru (/doctor/therapy-requests), najnoviji prvi.
 * Lista se otvara s filterom "Pending" - to doktor treba obraditi.
 */
@Component({
  selector: 'app-doctor-therapy-requests-list',
  standalone: false,
  templateUrl: './doctor-therapy-requests-list.component.html',
  styleUrl: './doctor-therapy-requests-list.component.scss',
})
export class DoctorTherapyRequestsListComponent
  extends BaseListPagedComponent<ListTherapyRequestsQueryDto, ListTherapyRequestsRequest>
  implements OnInit {

  private api = inject(TherapyRequestsApiService);
  private destroyRef = inject(DestroyRef);

  readonly displayedColumns = ['patient', 'medicine', 'note', 'createdAt', 'status', 'actions'];
  readonly statuses = THERAPY_REQUEST_STATUSES;

  constructor() {
    super();
    this.request = new ListTherapyRequestsRequest();
    this.request.status = 'Pending';
  }

  ngOnInit(): void {
    this.initList();
  }

  statusClassOf(item: ListTherapyRequestsQueryDto): string {
    return THERAPY_REQUEST_STATUS_CLASSES[item.status];
  }

  onStatusChange(status: TherapyRequestStatus | null): void {
    this.request.status = status;
    this.request.paging.page = 1;
    this.loadPagedData();
  }

  protected loadPagedData(): void {
    this.startLoading();

    this.api
      .list(this.request)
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
