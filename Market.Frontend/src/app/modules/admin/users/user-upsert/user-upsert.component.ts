import { Component, inject, OnInit } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { Observable } from 'rxjs';
import {
  CreateUserCommand,
  GetUserByIdQueryDto,
  UpdateUserCommand,
  UserRole
} from '../../../../api-services/users/users-api.model';
import { UsersApiService } from '../../../../api-services/users/users-api.service';
import { BaseFormComponent } from '../../../../core/components/base-classes/base-form-component';
import { applyServerErrors } from '../../../../core/forms/server-errors';
import { AppValidators, PASSWORD_MIN_LENGTH } from '../../../../core/forms/validators';
import { getErrorMessage } from '../../../../core/interceptors/error-logging-interceptor.service';
import { ToasterService } from '../../../../core/services/toaster.service';
import { USER_CONSTRAINTS } from '../../../account/user-constraints';

interface UserForm {
  firstname: FormControl<string>;
  lastname: FormControl<string>;
  email: FormControl<string>;
  role: FormControl<UserRole>;
  address: FormControl<string>;
  city: FormControl<string>;
  // "?" = kontrola postoji samo kod dodavanja (izmjena ne mijenja lozinku)
  password?: FormControl<string>;
}

@Component({
  selector: 'app-user-upsert',
  standalone: false,
  templateUrl: './user-upsert.component.html',
  styleUrl: './user-upsert.component.scss',
})
export class UserUpsertComponent
  extends BaseFormComponent<GetUserByIdQueryDto, FormGroup<UserForm>> implements OnInit {
  private api = inject(UsersApiService);
  private router = inject(Router);
  private route = inject(ActivatedRoute);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);
  private id: number | null = null;

  protected readonly roles: UserRole[] = ['Admin', 'Doctor', 'Pharmacist', 'Patient'];
  protected readonly passwordMinLength = PASSWORD_MIN_LENGTH;
  private readonly limits = USER_CONSTRAINTS;

  ngOnInit(): void {
    const idParam = this.route.snapshot.paramMap.get('id');
    this.id = idParam ? Number(idParam) : null;

    this.form = new FormGroup<UserForm>({
      firstname: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.maxLength(this.limits.firstnameMaxLength)] }),
      lastname: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.maxLength(this.limits.lastnameMaxLength)] }),
      email: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.email, Validators.maxLength(this.limits.emailMaxLength)] }),
      // default Patient - kao na backendu (CreateUserCommand.Role = Patient)
      role: new FormControl<UserRole>('Patient', { nonNullable: true, validators: [Validators.required] }),
      address: new FormControl('', { nonNullable: true, validators: [Validators.maxLength(this.limits.addressMaxLength)] }),
      city: new FormControl('', { nonNullable: true, validators: [Validators.maxLength(this.limits.cityMaxLength)] })
    });

    // Lozinka samo kod dodavanja. Kontrolu NE pravimo u edit modu (a ne samo sakrijemo u HTML-u):
    // sakrivena, a required kontrola bi form učinila nevalidnom i blokirala snimanje.
    if (this.id === null) {
      this.form.addControl('password', new FormControl('', {
        nonNullable: true,
        validators: [Validators.required, AppValidators.password]
      }));
    }

    this.initForm(this.id !== null);
  }

  protected loadData(): void {
    this.startLoading();
    this.api.getById(this.id!).subscribe({
      next: (user) => {
        this.model = user;
        this.form.reset({
          firstname: user.firstname,
          lastname: user.lastname,
          email: user.email,
          role: user.role,
          address: user.address ?? '',
          city: user.city ?? ''
        });
        this.stopLoading();
      },
      error: (err) => this.stopLoading(getErrorMessage(err))
    });
  }

  protected save(): void {
    const value = this.form.getRawValue();
    // prazan tekst -> null (backend ima Address/City kao nullable)
    const data: UpdateUserCommand = {
      firstname: value.firstname,
      lastname: value.lastname,
      email: value.email,
      role: value.role,
      address: value.address.trim() || null,
      city: value.city.trim() || null
    };

    this.startLoading();
    const request$: Observable<unknown> = this.isEditMode
      ? this.api.update(this.id!, data)
      : this.api.create({ ...data, password: value.password! } as CreateUserCommand);

    request$.subscribe({
      next: () => {
        this.toaster.success(this.translate.instant(this.isEditMode ? 'USERS.UPDATED' : 'USERS.CREATED'));
        this.router.navigate(['/admin/users']);
      },
      // 400 -> greške uz polja; 409 (email zauzet, sam sebi uloga, doktor s pacijentima) -> banner
      error: (err) => this.stopLoading(applyServerErrors(this.form, err))
    });
  }
}
