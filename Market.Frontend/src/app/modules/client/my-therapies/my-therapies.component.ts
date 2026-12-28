import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { MatDialog } from '@angular/material/dialog';
import { ListMyTherapiesQueryDto, ListMyTherapiesRequest } from '../../../api-services/therapies/therapies-api.model';
import { TherapiesApiService } from '../../../api-services/therapies/therapies-api.service';
import { BaseListPagedComponent } from '../../../core/components/base-classes/base-list-paged-component';
import { getErrorMessage } from '../../../core/interceptors/error-logging-interceptor.service';
import { TherapyPdfService } from '../../shared/services/therapy-pdf.service';
import { THERAPY_STATUS_CLASSES, therapyStatusOf } from '../../shared/therapy-status';
import { TherapyQrDialogComponent } from './therapy-qr-dialog/therapy-qr-dialog.component';

/** Terapije prijavljenog pacijenta (/client/therapies), najnovija prva. */
@Component({
  selector: 'app-my-therapies',
  standalone: false,
  templateUrl: './my-therapies.component.html',
  styleUrl: './my-therapies.component.scss',
})
export class MyTherapiesComponent
  extends BaseListPagedComponent<ListMyTherapiesQueryDto, ListMyTherapiesRequest>
  implements OnInit {

  private api = inject(TherapiesApiService);
  private dialog = inject(MatDialog);
  private destroyRef = inject(DestroyRef);

  readonly pdf = inject(TherapyPdfService);
  readonly statusClasses = THERAPY_STATUS_CLASSES;
  readonly statusOf = therapyStatusOf;

  constructor() {
    super();
    this.request = new ListMyTherapiesRequest();
  }

  ngOnInit(): void {
    this.initList();
  }

  showQr(therapy: ListMyTherapiesQueryDto): void {
    this.dialog.open(TherapyQrDialogComponent, { data: therapy });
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
