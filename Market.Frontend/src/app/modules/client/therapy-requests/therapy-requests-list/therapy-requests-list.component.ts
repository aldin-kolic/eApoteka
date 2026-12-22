import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import {
  ListMyTherapyRequestsQueryDto,
  ListMyTherapyRequestsRequest,
  TherapyRequestStatus
} from '../../../../api-services/therapy-requests/therapy-requests-api.model';
import { TherapyRequestsApiService } from '../../../../api-services/therapy-requests/therapy-requests-api.service';
import { BaseListPagedComponent } from '../../../../core/components/base-classes/base-list-paged-component';
import { getErrorMessage } from '../../../../core/interceptors/error-logging-interceptor.service';

/** Zahtjevi prijavljenog pacijenta (/client/therapy-requests), najnoviji prvi. */
@Component({
  selector: 'app-therapy-requests-list',
  standalone: false,
  templateUrl: './therapy-requests-list.component.html',
  styleUrl: './therapy-requests-list.component.scss',
})
export class TherapyRequestsListComponent
  extends BaseListPagedComponent<ListMyTherapyRequestsQueryDto, ListMyTherapyRequestsRequest>
  implements OnInit {

  private api = inject(TherapyRequestsApiService);
  private destroyRef = inject(DestroyRef);

  readonly displayedColumns = ['medicine', 'note', 'createdAt', 'status'];
  readonly statuses: TherapyRequestStatus[] = ['Pending', 'Approved', 'Rejected'];

  /** Status -> boja oznake (_labels.scss). */
  private readonly statusClasses: Record<TherapyRequestStatus, string> = {
    Pending: 'warning',
    Approved: 'success',
    Rejected: 'danger'
  };

  constructor() {
    super();
    this.request = new ListMyTherapyRequestsRequest();
    this.request.status = null;
  }

  ngOnInit(): void {
    this.initList();
  }

  statusClassOf(item: ListMyTherapyRequestsQueryDto): string {
    return this.statusClasses[item.status];
  }

  onStatusChange(status: TherapyRequestStatus | null): void {
    this.request.status = status;
    this.request.paging.page = 1;
    this.loadPagedData();
  }

  protected loadPagedData(): void {
    this.startLoading();

    this.api
      .listMy(this.request)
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
