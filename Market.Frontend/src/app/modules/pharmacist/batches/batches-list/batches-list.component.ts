import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormControl } from '@angular/forms';
import { Sort } from '@angular/material/sort';
import { ActivatedRoute, Router } from '@angular/router';
import { BaseListPagedComponent } from '../../../../core/components/base-classes/base-list-paged-component';
import {
  ExpiryStatus,
  ListStockBatchesQueryDto,
  ListStockBatchesRequest,
  ListStockMedicinesQueryDto,
  ListStockMedicinesRequest
} from '../../../../api-services/stock/stock-api.model';
import { StockApiService } from '../../../../api-services/stock/stock-api.service';
import { getErrorMessage } from '../../../../core/interceptors/error-logging-interceptor.service';
import { displayMedicine, MedicineSearch, parseMedicineId } from '../../medicine-search';

/**
 * Lista serija (filter po lijeku i roku, samo dostupne, sortiranje, paging).
 *
 * Filter po lijeku zivi u URL-u (?medicineId=5): odabir lijeka samo promijeni URL, a
 * lista se ucita kad se URL promijeni. Zato rade i F5, "nazad" i dolazak iz stanja lagera.
 */
@Component({
  selector: 'app-batches-list',
  standalone: false,
  templateUrl: './batches-list.component.html',
  styleUrl: './batches-list.component.scss',
})
export class BatchesListComponent
  extends BaseListPagedComponent<ListStockBatchesQueryDto, ListStockBatchesRequest>
  implements OnInit {

  private api = inject(StockApiService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private destroyRef = inject(DestroyRef);

  readonly displayedColumns = ['medicineName', 'batchNumber', 'expiryDate', 'quantityReceived', 'quantityAvailable'];
  readonly expiryStatuses: ExpiryStatus[] = ['All', 'Expiring', 'Expired'];

  readonly medicineSearch = new MedicineSearch(this.api);
  readonly displayMedicine = displayMedicine;
  readonly medicineControl = new FormControl<ListStockMedicinesQueryDto | null>(null);
  readonly onlyAvailableControl = new FormControl<boolean>(true, { nonNullable: true });

  constructor() {
    super();
    this.request = new ListStockBatchesRequest();
    this.request.expiryStatus = 'All';
    this.request.onlyAvailable = true;
  }

  ngOnInit(): void {
    // URL -> lista (prvi put odmah, pa na svaku promjenu ?medicineId=)
    this.route.queryParamMap
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe((params) => {
        this.request.medicineId = parseMedicineId(params.get('medicineId'));
        this.syncMedicineControl();
        this.reloadFromFirstPage();
      });

    // Odabir lijeka -> URL (null = polje je ispraznjeno -> svi lijekovi)
    this.medicineControl.valueChanges
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe((medicine) => this.setMedicineInUrl(medicine?.medicineId ?? null));

    this.onlyAvailableControl.valueChanges
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe((value) => {
        this.request.onlyAvailable = value;
        this.reloadFromFirstPage();
      });
  }

  onExpiryStatusChange(status: ExpiryStatus): void {
    this.request.expiryStatus = status;
    this.reloadFromFirstPage();
  }

  clearMedicine(): void {
    this.medicineControl.setValue(null);
    this.medicineSearch.search('');
  }

  // Naziv kolone (matColumnDef) = SortBy na backendu (medicineName, expiryDate, quantityAvailable)
  onSortChange(sort: Sort): void {
    this.request.sortBy = sort.direction ? sort.active : null;
    this.request.sortDescending = sort.direction === 'desc';
    this.reloadFromFirstPage();
  }

  protected loadPagedData(): void {
    this.startLoading();

    this.api
      .listBatches(this.request)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (response) => {
          this.handlePageResult(response);
          this.stopLoading();
        },
        error: (err) => this.stopLoading(getErrorMessage(err))
      });
  }

  private reloadFromFirstPage(): void {
    this.request.paging.page = 1;
    this.loadPagedData();
  }

  private setMedicineInUrl(medicineId: number | null): void {
    this.router.navigate([], { relativeTo: this.route, queryParams: { medicineId } });
  }

  /** U URL-u je samo Id, a polje treba naziv -> ucitaj lijek ako u polju nije vec taj. */
  private syncMedicineControl(): void {
    const id = this.request.medicineId ?? null;
    if (id === (this.medicineControl.value?.medicineId ?? null)) {
      return;
    }
    if (id === null) {
      // emitEvent: false -> ne salji nazad u URL (inace bi se vrtjelo u krug)
      this.medicineControl.setValue(null, { emitEvent: false });
      return;
    }

    const request = new ListStockMedicinesRequest();
    request.medicineId = id;
    this.api
      .listMedicines(request)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe((page) => {
        if (this.request.medicineId === id) {
          this.medicineControl.setValue(page.items[0] ?? null, { emitEvent: false });
        }
      });
  }
}
