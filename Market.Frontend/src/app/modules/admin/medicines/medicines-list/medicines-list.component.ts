import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { BaseListPagedComponent } from '../../../../core/components/base-classes/base-list-paged-component';
import { ListMedicinesQueryDto, ListMedicinesRequest } from '../../../../api-services/medicines/medicines-api.model';
import { MedicinesApiService } from '../../../../api-services/medicines/medicines-api.service';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { getErrorMessage } from '../../../../core/interceptors/error-logging-interceptor.service';
import { FormControl } from '@angular/forms';
import { debounceTime, distinctUntilChanged, filter, switchMap, tap } from 'rxjs';
import { Sort } from '@angular/material/sort';
import { TranslateService } from '@ngx-translate/core';
import { ToasterService } from '../../../../core/services/toaster.service';
import { DialogHelperService } from '../../../shared/services/dialog-helper.service';
import { DialogButton } from '../../../shared/models/dialog-config.model';

@Component({
  selector: 'app-medicines-list',
  standalone: false,
  templateUrl: './medicines-list.component.html',
  styleUrl: './medicines-list.component.scss',
})

export class MedicinesListComponent
  extends BaseListPagedComponent<ListMedicinesQueryDto, ListMedicinesRequest>
  implements OnInit {
  
  private api = inject(MedicinesApiService);
  private destroyRef = inject(DestroyRef);
  private dialogHelper = inject(DialogHelperService);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);

  readonly displayedColumns = ['name', 'atcCode', 'form', 'manufacturer', 'isOnList', 'packageSize', 'price', 'participationAmount', 'actions'];
  readonly searchControl = new FormControl<string>('', { nonNullable: true });

  constructor() {
    super();
    this.request = new ListMedicinesRequest();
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

  onSortChange(sort: Sort) : void {
    if (sort.direction) {
      this.request.sortBy = sort.active;
    } else { this.request.sortBy = null; }

    this.request.sortDescending = sort.direction === 'desc';
    this.request.paging.page = 1;
    this.loadPagedData();
  }

  /**
   * Brisanje uz potvrdu: DELETE ide na backend tek kad admin klikne "Da".
   * Backend radi soft delete (IsDeleted), pa lijek nestaje iz liste, ali ostaje u bazi.
   */
  onDelete(medicine: ListMedicinesQueryDto): void {
    this.dialogHelper
      .confirm('MEDICINES.DELETE_TITLE', 'MEDICINES.DELETE_MESSAGE', { name: medicine.name })
      .pipe(
        // "Ne" / zatvaranje dijaloga → lanac staje, ništa se ne briše
        filter((result) => result?.button === DialogButton.YES),
        tap(() => this.startLoading()),
        switchMap(() => this.api.delete(medicine.id)),
        takeUntilDestroyed(this.destroyRef)
      )
      .subscribe({
        next: () => {
          this.toaster.success(this.translate.instant('MEDICINES.DELETED'));
          // osvježi tabelu; ako je obrisan zadnji red zadnje stranice,
          // handlePageResult (bazna klasa) sam prebaci na prethodnu stranicu
          this.loadPagedData();
        },
        error: (err) => {
          this.stopLoading();
          this.toaster.error(getErrorMessage(err));
        }
      });
  }
}
