import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { Router } from '@angular/router';
import {
  ListNotificationsQueryDto,
  ListNotificationsRequest
} from '../../../api-services/notifications/notifications-api.model';
import { NotificationsApiService } from '../../../api-services/notifications/notifications-api.service';
import { BaseListPagedComponent } from '../../../core/components/base-classes/base-list-paged-component';
import { getErrorMessage } from '../../../core/interceptors/error-logging-interceptor.service';
import { CurrentUserService } from '../../../core/services/auth/current-user.service';
import { ToasterService } from '../../../core/services/toaster.service';
import { NOTIFICATION_TYPES } from '../../shared/notification-type';
import { UnreadNotificationsService } from '../../shared/services/unread-notifications.service';

/** Obavijesti prijavljenog pacijenta ili farmaceuta, najnovija prva. */
@Component({
  selector: 'app-notifications',
  standalone: false,
  templateUrl: './notifications.component.html',
  styleUrl: './notifications.component.scss',
})
export class NotificationsComponent
  extends BaseListPagedComponent<ListNotificationsQueryDto, ListNotificationsRequest>
  implements OnInit {

  private api = inject(NotificationsApiService);
  private unread = inject(UnreadNotificationsService);
  private router = inject(Router);
  private toaster = inject(ToasterService);
  private destroyRef = inject(DestroyRef);

  readonly isPharmacist = inject(CurrentUserService).isPharmacist;
  readonly types = NOTIFICATION_TYPES;
  readonly unreadCount = this.unread.count;

  constructor() {
    super();
    this.request = new ListNotificationsRequest();
  }

  ngOnInit(): void {
    this.initList();
  }

  onFilterChange(unreadOnly: boolean): void {
    this.request.unreadOnly = unreadOnly;
    this.request.paging.page = 1;
    this.loadPagedData();
  }

  open(notification: ListNotificationsQueryDto): void {
    if (!notification.isRead) {
      // Bez takeUntilDestroyed: odlazak sa stranice bi prekinuo ovaj poziv.
      // Ako ne uspije, obavijest samo ostane nepročitana.
      this.api.markAsRead(notification.id).subscribe({
        next: () => this.unread.refresh(),
        error: () => {}
      });
    }

    // null (obavijest pacijentu) izostavi parametar iz adrese
    this.router.navigate([this.types[notification.type].link], {
      queryParams: { medicineId: notification.medicineId }
    });
  }

  markAllAsRead(): void {
    this.api
      .markAllAsRead()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.unread.refresh();
          this.loadPagedData();
        },
        error: (err) => this.toaster.error(getErrorMessage(err))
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
}
