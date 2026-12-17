import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { BaseListPagedComponent } from '../../../../core/components/base-classes/base-list-paged-component';
import { ListUsersQueryDto, ListUsersRequest, UserRole } from '../../../../api-services/users/users-api.model';
import { UsersApiService } from '../../../../api-services/users/users-api.service';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { getErrorMessage } from '../../../../core/interceptors/error-logging-interceptor.service';
import { FormControl } from '@angular/forms';
import { debounceTime, distinctUntilChanged, filter, switchMap, tap } from 'rxjs';
import { Sort } from '@angular/material/sort';
import { TranslateService } from '@ngx-translate/core';
import { ToasterService } from '../../../../core/services/toaster.service';
import { CurrentUserService } from '../../../../core/services/auth/current-user.service';
import { DialogHelperService } from '../../../shared/services/dialog-helper.service';
import { DialogButton } from '../../../shared/models/dialog-config.model';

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
  private dialogHelper = inject(DialogHelperService);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);
  private currentUser = inject(CurrentUserService);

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

  /** Admin sebi ne moze ukinuti pristup (backend vraca 409) -> dugme se ni ne prikazuje */
  isCurrentUser(user: ListUsersQueryDto): boolean {
    return this.currentUser.currentUser()?.userId === user.id;
  }

  /** Ukidanje (aktivan korisnik) ili vracanje pristupa (ukinut), uz potvrdu */
  onToggleAccess(user: ListUsersQueryDto): void {
    const disable = user.isEnabled;
    const name = `${user.firstname} ${user.lastname}`;
    const keys = disable
      ? { title: 'USERS.DISABLE_TITLE', message: 'USERS.DISABLE_MESSAGE', done: 'USERS.DISABLED' }
      : { title: 'USERS.ENABLE_TITLE', message: 'USERS.ENABLE_MESSAGE', done: 'USERS.ENABLED' };

    this.dialogHelper
      .confirm(keys.title, keys.message, { name })
      .pipe(
        // "Ne" / zatvaranje dijaloga -> lanac staje, nista se ne salje
        filter((result) => result?.button === DialogButton.YES),
        tap(() => this.startLoading()),
        switchMap(() => disable ? this.api.disable(user.id) : this.api.enable(user.id)),
        takeUntilDestroyed(this.destroyRef)
      )
      .subscribe({
        next: () => {
          this.toaster.success(this.translate.instant(keys.done, { name }));
          this.loadPagedData();
        },
        error: (err) => {
          this.stopLoading();
          this.toaster.error(getErrorMessage(err));
        }
      });
  }
}
