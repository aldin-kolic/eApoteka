import { HttpErrorResponse } from '@angular/common/http';
import { Component, DestroyRef, inject, input, OnInit, output } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { MatDialog } from '@angular/material/dialog';
import { TranslateService } from '@ngx-translate/core';
import { ListDispensingsQueryDto, ListDispensingsRequest } from '../../../../api-services/dispensings/dispensings-api.model';
import { DispensingsApiService } from '../../../../api-services/dispensings/dispensings-api.service';
import { BaseListPagedComponent } from '../../../../core/components/base-classes/base-list-paged-component';
import { getErrorMessage } from '../../../../core/interceptors/error-logging-interceptor.service';
import { ToasterService } from '../../../../core/services/toaster.service';
import { DispensingCancelDialogComponent } from '../dispensing-cancel-dialog/dispensing-cancel-dialog.component';

/** Dosadasnja izdavanja pronadjenog pacijenta, najnovije prvo, i storno izdavanja. */
@Component({
  selector: 'app-patient-dispensings',
  standalone: false,
  templateUrl: './patient-dispensings.component.html',
  styleUrl: './patient-dispensings.component.scss',
})
export class PatientDispensingsComponent
  extends BaseListPagedComponent<ListDispensingsQueryDto, ListDispensingsRequest>
  implements OnInit {

  private api = inject(DispensingsApiService);
  private dialog = inject(MatDialog);
  private translate = inject(TranslateService);
  private toaster = inject(ToasterService);
  private destroyRef = inject(DestroyRef);

  readonly patientId = input.required<number>();
  /** Lager i preostale kutije su se promijenili: stranica ponovo ucita pacijenta. */
  readonly refresh = output<void>();

  protected isCancelling = false;
  protected cancelError: string | null = null;
  private destroyed = false;

  constructor() {
    super();
    this.request = new ListDispensingsRequest();
    this.destroyRef.onDestroy(() => (this.destroyed = true));
  }

  ngOnInit(): void {
    this.request.patientId = this.patientId();
    this.initList();
  }

  protected openCancel(dispensing: ListDispensingsQueryDto): void {
    this.dialog
      .open<DispensingCancelDialogComponent, ListDispensingsQueryDto, string>(DispensingCancelDialogComponent, {
        data: dispensing,
        width: '480px',
      })
      .afterClosed()
      .subscribe((reason) => {
        if (reason) {
          this.cancel(dispensing.id, reason);
        }
      });
  }

  private cancel(id: number, reason: string): void {
    this.isCancelling = true;
    this.cancelError = null;

    // Bez takeUntilDestroyed: storno se ne prekida, a poruka mora stici i ako je skeniran sljedeci pacijent
    this.api.cancel(id, { reason }).subscribe({
      next: () => {
        this.isCancelling = false;
        this.toaster.success(this.translate.instant('DISPENSING.CANCEL.SAVED'));
        if (!this.destroyed) {
          this.refresh.emit();
        }
      },
      error: (err: HttpErrorResponse) => {
        this.isCancelling = false;
        this.cancelError = getErrorMessage(err);
        if (this.destroyed) {
          this.toaster.error(this.cancelError);
        }
      },
    });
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
        error: (err) => this.stopLoading(getErrorMessage(err)),
      });
  }
}
