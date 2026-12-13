import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { BaseListPagedComponent } from '../../../../core/components/base-classes/base-list-paged-component';
import { ListMedicinesQueryDto, ListMedicinesRequest } from '../../../../api-services/medicines/medicines-api.model';
import { MedicinesApiService } from '../../../../api-services/medicines/medicines-api.service';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { getErrorMessage } from '../../../../core/interceptors/error-logging-interceptor.service';

@Component({
  selector: 'app-medicines-list',
  standalone: false,
  templateUrl: './medicines-list.component.html',
  styleUrl: './medicines-list.component.scss',
})

export class MedicinesListComponent 
  extends BaseListPagedComponent<ListMedicinesQueryDto, ListMedicinesRequest> 
  implements OnInit 
{
  private api = inject(MedicinesApiService);
  private destroyRef = inject(DestroyRef);

  readonly displayedColumns = ['name', 'atcCode', 'form', 'manufacturer', 'isOnList', 'packageSize', 'price', 'participationAmount'];

  constructor() {
    super();
    this.request = new ListMedicinesRequest();
  }

  ngOnInit(): void {
    this.initList();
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
}
