import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormControl } from '@angular/forms';
import { Sort } from '@angular/material/sort';
import { debounceTime, distinctUntilChanged } from 'rxjs';
import { BaseListPagedComponent } from '../../../../core/components/base-classes/base-list-paged-component';
import { ListPatientsQueryDto, ListPatientsRequest } from '../../../../api-services/patients/patients-api.model';
import { PatientsApiService } from '../../../../api-services/patients/patients-api.service';
import { getErrorMessage } from '../../../../core/interceptors/error-logging-interceptor.service';

/**
 * Lista pacijenata prijavljenog doktora (pretraga, sortiranje, paging).
 * Filtriranje po doktoru radi backend (DoctorId iz tokena) - ovdje se nista ne filtrira.
 */
@Component({
  selector: 'app-patients-list',
  standalone: false,
  templateUrl: './patients-list.component.html',
  styleUrl: './patients-list.component.scss',
})
export class PatientsListComponent
  extends BaseListPagedComponent<ListPatientsQueryDto, ListPatientsRequest>
  implements OnInit {

  private api = inject(PatientsApiService);
  private destroyRef = inject(DestroyRef);

  readonly displayedColumns = ['lastName', 'firstName', 'jmbg', 'dateOfBirth', 'phone', 'city', 'actions'];
  readonly searchControl = new FormControl<string>('', { nonNullable: true });

  constructor() {
    super();
    this.request = new ListPatientsRequest();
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

  // Naziv kolone (matColumnDef) = SortBy na backendu (lastName, firstName, jmbg, dateOfBirth, city)
  onSortChange(sort: Sort): void {
    this.request.sortBy = sort.direction ? sort.active : null;
    this.request.sortDescending = sort.direction === 'desc';
    this.request.paging.page = 1;
    this.loadPagedData();
  }
}
