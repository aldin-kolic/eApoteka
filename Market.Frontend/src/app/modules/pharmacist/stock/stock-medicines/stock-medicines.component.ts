import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormControl } from '@angular/forms';
import { Sort } from '@angular/material/sort';
import { debounceTime, distinctUntilChanged } from 'rxjs';
import { BaseListPagedComponent } from '../../../../core/components/base-classes/base-list-paged-component';
import { ListStockMedicinesQueryDto, ListStockMedicinesRequest } from '../../../../api-services/stock/stock-api.model';
import { StockApiService } from '../../../../api-services/stock/stock-api.service';
import { getErrorMessage } from '../../../../core/interceptors/error-logging-interceptor.service';

/**
 * Stanje lagera po lijeku (i lijekovi bez ijedne serije - ukupno 0).
 * Oznake (ispod minimuma, istice uskoro) racuna backend - ovdje se samo boje.
 */
@Component({
  selector: 'app-stock-medicines',
  standalone: false,
  templateUrl: './stock-medicines.component.html',
  styleUrl: './stock-medicines.component.scss',
})
export class StockMedicinesComponent
  extends BaseListPagedComponent<ListStockMedicinesQueryDto, ListStockMedicinesRequest>
  implements OnInit {

  private api = inject(StockApiService);
  private destroyRef = inject(DestroyRef);

  readonly displayedColumns = ['name', 'atcCode', 'totalAvailable', 'minStockLevel', 'nearestExpiry', 'labels', 'actions'];
  readonly searchControl = new FormControl<string>('', { nonNullable: true });
  readonly onlyBelowMinimumControl = new FormControl<boolean>(false, { nonNullable: true });

  constructor() {
    super();
    this.request = new ListStockMedicinesRequest();
  }

  ngOnInit(): void {
    this.initList();

    this.searchControl.valueChanges
      .pipe(
        debounceTime(300),
        distinctUntilChanged(),
        takeUntilDestroyed(this.destroyRef)
      )
      .subscribe((value) => {
        this.request.search = value;
        this.request.paging.page = 1;
        this.loadPagedData();
      });

    this.onlyBelowMinimumControl.valueChanges
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe((value) => {
        this.request.onlyBelowMinimum = value;
        this.request.paging.page = 1;
        this.loadPagedData();
      });
  }

  protected loadPagedData(): void {
    this.startLoading();

    this.api
      .listMedicines(this.request)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (response) => {
          this.handlePageResult(response);
          this.stopLoading();
        },
        error: (err) => this.stopLoading(getErrorMessage(err))
      });
  }

  // Naziv kolone (matColumnDef) = SortBy na backendu (name, totalAvailable, nearestExpiry)
  onSortChange(sort: Sort): void {
    this.request.sortBy = sort.direction ? sort.active : null;
    this.request.sortDescending = sort.direction === 'desc';
    this.request.paging.page = 1;
    this.loadPagedData();
  }
}
