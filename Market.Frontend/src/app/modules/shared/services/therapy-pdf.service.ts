import { inject, Injectable, signal } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';
import { finalize } from 'rxjs';
import { TherapiesApiService } from '../../../api-services/therapies/therapies-api.service';
import { saveFile } from '../../../core/files/save-file';
import { ToasterService } from '../../../core/services/toaster.service';

/** Preuzimanje PDF-a terapije; isto za doktora (karton) i pacijenta ("Moje terapije"). */
@Injectable({
  providedIn: 'root'
})
export class TherapyPdfService {
  private api = inject(TherapiesApiService);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);

  private readonly downloading = signal(false);
  readonly isDownloading = this.downloading.asReadonly();

  download(therapyId: number): void {
    this.downloading.set(true);

    this.api
      .downloadPdf(therapyId)
      .pipe(finalize(() => this.downloading.set(false)))
      .subscribe({
        next: (pdf) => saveFile(pdf, `terapija-${therapyId}.pdf`),
        // Bez getErrorMessage: uz responseType 'blob' i greška stiže kao Blob, pa se poruka ne može pročitati
        error: () => this.toaster.error(this.translate.instant('THERAPIES.DOWNLOAD_PDF_FAILED'))
      });
  }
}
