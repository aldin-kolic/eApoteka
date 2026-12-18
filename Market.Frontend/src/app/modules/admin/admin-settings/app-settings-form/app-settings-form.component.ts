import { Component, inject, OnInit } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { TranslateService } from '@ngx-translate/core';
import { GetAppSettingsQueryDto, UpdateAppSettingsCommand } from '../../../../api-services/settings/settings-api.model';
import { SettingsApiService } from '../../../../api-services/settings/settings-api.service';
import { BaseFormComponent } from '../../../../core/components/base-classes/base-form-component';
import { applyServerErrors } from '../../../../core/forms/server-errors';
import { AppValidators } from '../../../../core/forms/validators';
import { getErrorMessage } from '../../../../core/interceptors/error-logging-interceptor.service';
import { ToasterService } from '../../../../core/services/toaster.service';

interface AppSettingsForm {
  // number | null: prazno polje type="number" daje null
  expiryWarningDays: FormControl<number | null>;
  defaultMinStockLevel: FormControl<number | null>;
}

// Isti opsezi kao UpdateAppSettingsCommandValidator na backendu
const APP_SETTINGS_LIMITS = {
  expiryWarningDaysMin: 1,
  expiryWarningDaysMax: 365,
  defaultMinStockLevelMin: 0,
  defaultMinStockLevelMax: 10000,
} as const;

/**
 * Forma "Postavke aplikacije" na stranici /admin/settings.
 * Jedan red u bazi -> uvijek edit mode, nakon snimanja ostaje na stranici.
 */
@Component({
  selector: 'app-app-settings-form',
  standalone: false,
  templateUrl: './app-settings-form.component.html',
  styleUrl: './app-settings-form.component.scss',
})
export class AppSettingsFormComponent
  extends BaseFormComponent<GetAppSettingsQueryDto, FormGroup<AppSettingsForm>> implements OnInit {
  private api = inject(SettingsApiService);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);
  protected readonly limits = APP_SETTINGS_LIMITS;

  ngOnInit(): void {
    this.form = new FormGroup<AppSettingsForm>({
      expiryWarningDays: new FormControl<number | null>(null, {
        validators: [
          Validators.required,
          Validators.min(this.limits.expiryWarningDaysMin),
          Validators.max(this.limits.expiryWarningDaysMax),
          AppValidators.integer
        ]
      }),
      defaultMinStockLevel: new FormControl<number | null>(null, {
        validators: [
          Validators.required,
          Validators.min(this.limits.defaultMinStockLevelMin),
          Validators.max(this.limits.defaultMinStockLevelMax),
          AppValidators.integer
        ]
      })
    });

    this.initForm(true);
  }

  protected loadData(): void {
    this.startLoading();
    this.api.get().subscribe({
      next: (settings) => {
        this.model = settings;
        this.form.reset({
          expiryWarningDays: settings.expiryWarningDays,
          defaultMinStockLevel: settings.defaultMinStockLevel
        });
        this.stopLoading();
      },
      error: (err) => this.stopLoading(getErrorMessage(err))
    });
  }

  protected save(): void {
    const value = this.form.getRawValue();
    // required validator garantuje da vrijednosti nisu null kad dodjemo do save()
    const data: UpdateAppSettingsCommand = {
      expiryWarningDays: value.expiryWarningDays!,
      defaultMinStockLevel: value.defaultMinStockLevel!
    };

    this.startLoading();
    this.api.update(data).subscribe({
      next: () => {
        this.toaster.success(this.translate.instant('APP_SETTINGS.UPDATED'));
        this.form.markAsPristine();
        this.stopLoading();
      },
      error: (err) => this.stopLoading(applyServerErrors(this.form, err))
    });
  }
}
