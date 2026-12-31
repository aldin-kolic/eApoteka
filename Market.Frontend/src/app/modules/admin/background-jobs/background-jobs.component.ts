import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { TranslateService } from '@ngx-translate/core';
import { finalize } from 'rxjs';
import {
  BackgroundJobRunDto,
  BackgroundJobStatus,
  DailyStockCheckStatusDto,
  ListBackgroundJobRunsRequest
} from '../../../api-services/background-jobs/background-jobs-api.model';
import { BackgroundJobsApiService } from '../../../api-services/background-jobs/background-jobs-api.service';
import { BaseListPagedComponent } from '../../../core/components/base-classes/base-list-paged-component';
import { getErrorMessage } from '../../../core/interceptors/error-logging-interceptor.service';
import { ToasterService } from '../../../core/services/toaster.service';

/** Dnevna provjera zaliha: stanje, ručno pokretanje i historija (/admin/background-jobs). */
@Component({
  selector: 'app-background-jobs',
  standalone: false,
  templateUrl: './background-jobs.component.html',
  styleUrl: './background-jobs.component.scss',
})
export class BackgroundJobsComponent
  extends BaseListPagedComponent<BackgroundJobRunDto, ListBackgroundJobRunsRequest>
  implements OnInit {

  private api = inject(BackgroundJobsApiService);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);
  private destroyRef = inject(DestroyRef);

  readonly displayedColumns = ['startedAt', 'finishedAt', 'trigger', 'status', 'createdCount', 'errorMessage'];
  readonly statuses: BackgroundJobStatus[] = ['Running', 'Succeeded', 'Failed'];

  /** Status -> boja oznake (pharmacist/_labels.scss). */
  private readonly statusClasses: Record<BackgroundJobStatus, string> = {
    Running: 'warning',
    Succeeded: 'success',
    Failed: 'danger',
  };

  jobStatus: DailyStockCheckStatusDto | null = null;
  jobStatusError: string | null = null;
  isStarting = false;

  constructor() {
    super();
    this.request = new ListBackgroundJobRunsRequest();
  }

  ngOnInit(): void {
    this.refresh();
  }

  /** Metoda, a ne indeksiranje u šablonu: red mat-table je tamo tipa any */
  statusClass(status: BackgroundJobStatus): string {
    return this.statusClasses[status];
  }

  refresh(): void {
    this.loadJobStatus();
    this.loadPagedData();
  }

  onStatusChange(status: BackgroundJobStatus | null): void {
    this.request.status = status;
    this.request.paging.page = 1;
    this.loadPagedData();
  }

  runNow(): void {
    this.isStarting = true;

    this.api
      .runDailyStockCheck()
      .pipe(
        // I poslije greške: 409 znači da je provjeru pokrenuo neko drugi, pa je prikazano stanje zastarjelo
        finalize(() => {
          this.isStarting = false;
          if (!this.destroyRef.destroyed) {
            this.request.paging.page = 1;
            this.refresh();
          }
        }),
        takeUntilDestroyed(this.destroyRef)
      )
      .subscribe({
        next: (run) => this.showResult(run),
        error: (err) => this.toaster.error(getErrorMessage(err))
      });
  }

  private showResult(run: BackgroundJobRunDto): void {
    if (run.status === 'Succeeded') {
      this.toaster.success(this.translate.instant('BACKGROUND_JOBS.RUN_SUCCEEDED', { count: run.createdCount }));
    } else {
      this.toaster.error(this.translate.instant('BACKGROUND_JOBS.RUN_FAILED', { message: run.errorMessage }));
    }
  }

  private loadJobStatus(): void {
    this.jobStatusError = null;

    this.api
      .getDailyStockCheckStatus()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (status) => (this.jobStatus = status),
        error: (err) => (this.jobStatusError = getErrorMessage(err))
      });
  }

  protected loadPagedData(): void {
    this.startLoading();

    this.api
      .listRuns(this.request)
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
