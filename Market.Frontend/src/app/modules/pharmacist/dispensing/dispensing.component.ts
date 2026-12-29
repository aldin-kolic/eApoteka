import { HttpErrorResponse } from '@angular/common/http';
import { AfterViewInit, Component, DestroyRef, ElementRef, inject, viewChild } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormControl, FormGroup, FormGroupDirective, Validators } from '@angular/forms';
import { Subscription } from 'rxjs';
import { LookupTherapiesResponse } from '../../../api-services/therapies/therapies-api.model';
import { TherapiesApiService } from '../../../api-services/therapies/therapies-api.service';
import { BaseComponent } from '../../../core/components/base-classes/base-component';
import { AppValidators } from '../../../core/forms/validators';
import { getErrorMessage } from '../../../core/interceptors/error-logging-interceptor.service';

/**
 * Izdavanje u apoteci (/pharmacist/dispensing): pronalazak pacijenta po JMBG-u ili QR kodu terapije.
 * Terapije i samo izdavanje su u DispensingFormComponent.
 * Rucni skener radi kao tastatura: upise kod u polje i pritisne Enter, pa mu ne treba poseban kod.
 */
@Component({
  selector: 'app-dispensing',
  standalone: false,
  templateUrl: './dispensing.component.html',
  styleUrl: './dispensing.component.scss',
})
export class DispensingComponent extends BaseComponent implements AfterViewInit {
  private api = inject(TherapiesApiService);
  private destroyRef = inject(DestroyRef);
  private codeInput = viewChild.required<ElementRef<HTMLInputElement>>('codeInput');
  private formDirective = viewChild.required(FormGroupDirective);
  private lookup?: Subscription;

  readonly form = new FormGroup({
    code: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, AppValidators.therapyCode],
    }),
  });

  result: LookupTherapiesResponse | null = null;
  notFound = false;
  /** Kod prikazanog pacijenta; tekst u polju se u medjuvremenu mogao promijeniti. */
  protected lastCode = '';

  ngAfterViewInit(): void {
    this.focusCode();
  }

  onSubmit(): void {
    this.clear();

    if (this.form.invalid) {
      this.focusCode();
      return;
    }

    const code = this.form.controls.code.value.trim();
    // Forma opet nije "poslana", pa se greska ne pokazuje dok se kuca sljedeci kod
    this.formDirective().resetForm({ code });
    this.search(code);
  }

  /** Trazi pacijenta; poziva se i poslije izdavanja ili storna, da se vide nove preostale kutije i lager. */
  protected search(code: string): void {
    this.clear();
    this.lastCode = code;
    this.focusCode();

    this.startLoading();
    this.lookup = this.api
      .lookup({ code })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (response) => {
          this.result = response;
          this.stopLoading();
        },
        error: (err: HttpErrorResponse) => {
          this.notFound = err.status === 404;
          this.stopLoading(this.notFound ? undefined : getErrorMessage(err));
        },
      });
  }

  /**
   * Prethodni pacijent se sklanja odmah, i kad je novi kod neispravan: ne smije ostati uz tudji kod.
   * Prekida se i pretraga u toku, da njen odgovor ne stigne poslije novog.
   */
  private clear(): void {
    this.lookup?.unsubscribe();
    this.stopLoading();
    this.errorMessage = null;
    this.result = null;
    this.notFound = false;
  }

  /** Fokus i oznacen tekst: sljedece skeniranje zamijeni stari kod umjesto da se doda na njega. */
  private focusCode(): void {
    const input = this.codeInput().nativeElement;
    input.focus();
    input.select();
  }
}
