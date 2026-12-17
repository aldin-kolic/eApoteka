import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { BaseListPagedComponent } from '../../../../core/components/base-classes/base-list-paged-component';
import { ListUsersQueryDto, ListUsersRequest, UserRole } from '../../../../api-services/users/users-api.model';
import { UsersApiService } from '../../../../api-services/users/users-api.service';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { getErrorMessage } from '../../../../core/interceptors/error-logging-interceptor.service';
import { FormControl } from '@angular/forms';
import { debounceTime, distinctUntilChanged } from 'rxjs';
import { Sort } from '@angular/material/sort';

@Component({
  selector: 'app-users-list',
  standalone: false,
  templateUrl: './users-list.component.html',
  styleUrl: './users-list.component.scss',
})
export class UsersListComponent
  extends BaseListPagedComponent<ListUsersQueryDto, ListUsersRequest>
  implements OnInit {

  private api = inject(UsersApiService);
  private destroyRef = inject(DestroyRef);

  // matColumnDef se salje backendu kao sortBy -> sortirati se moze samo po
  // kolonama koje backend poznaje (lastname, email, isenabled)
  readonly displayedColumns = ['lastname', 'email', 'role', 'city', 'isEnabled', 'actions'];
  readonly roles: UserRole[] = ['Admin', 'Doctor', 'Pharmacist', 'Patient'];
  readonly searchControl = new FormControl<string>('', { nonNullable: true });

  constructor() {
    super();
    this.request = new ListUsersRequest();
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

  /** null = sve uloge (filter se ne salje backendu) */
  onRoleChange(role: UserRole | null): void {
    this.request.role = role;
    this.request.paging.page = 1;
    this.loadPagedData();
  }

  /** null = svi, true = aktivni, false = ukinut pristup */
  onStatusChange(isEnabled: boolean | null): void {
    this.request.isEnabled = isEnabled;
    this.request.paging.page = 1;
    this.loadPagedData();
  }

  onSortChange(sort: Sort): void {
    if (sort.direction) {
      this.request.sortBy = sort.active;
    } else { this.request.sortBy = null; }

    this.request.sortDescending = sort.direction === 'desc';
    this.request.paging.page = 1;
    this.loadPagedData();
  }
}
