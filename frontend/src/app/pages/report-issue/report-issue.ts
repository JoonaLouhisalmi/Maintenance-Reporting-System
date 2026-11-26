import {
  Component,
  inject,
  signal
} from '@angular/core';

import {
  FormControl,
  ReactiveFormsModule,
  Validators
} from '@angular/forms';

import {
  finalize
} from 'rxjs';

import {
  IssueService
} from '../../services/issue';

import {
  getHttpErrorMessage
} from '../../shared/http-error-message';

@Component({
  selector: 'app-report-issue',

  imports: [
    ReactiveFormsModule
  ],

  templateUrl:
    './report-issue.html',

  styleUrl:
    './report-issue.css'
})
export class ReportIssue {

  private static readonly MaxAttachmentCount = 5;

  private static readonly MaxImageSize =
    10 * 1024 * 1024;

  private static readonly MaxVideoSize =
    100 * 1024 * 1024;

  private static readonly MaxTotalSize =
    150 * 1024 * 1024;

  private readonly issueService =
    inject(IssueService);

  reporterName =
    new FormControl(
      localStorage.getItem(
        'reporterName'
      ) ?? '',
      {
        nonNullable: true,

        validators: [
          Validators.required
        ]
      }
    );

  description =
    new FormControl(
      '',
      {
        nonNullable: true,

        validators: [
          Validators.required
        ]
      }
    );

  selectedFiles =
    signal<File[]>([]);

  sending =
    signal(false);

  successMessage =
    signal('');

  errorMessage =
    signal('');

  onFilesSelected(
    event: Event
  ): void {

    const input =
      event.target as HTMLInputElement;

    const newFiles =
      Array.from(
        input.files ?? []
      );

    const files = [
      ...this.selectedFiles(),
      ...newFiles
    ];

    const validationError =
      this.validateFiles(
        files
      );

    if (validationError) {
      this.errorMessage.set(
        validationError
      );

      input.value = '';

      return;
    }

    this.errorMessage.set(
      ''
    );

    this.selectedFiles.set(
      files
    );

    input.value = '';
  }

  removeFile(
    index: number
  ): void {

    this.selectedFiles.update(
      files =>
        files.filter(
          (_, fileIndex) =>
            fileIndex !== index
        )
    );

    this.errorMessage.set(
      ''
    );
  }

  submitIssue(): void {

    this.reporterName
      .markAsTouched();

    this.description
      .markAsTouched();

    if (
      this.reporterName.invalid ||
      this.description.invalid ||
      this.sending()
    ) {
      return;
    }

    const validationError =
      this.validateFiles(
        this.selectedFiles()
      );

    if (validationError) {
      this.errorMessage.set(
        validationError
      );

      return;
    }

    const reporterName =
      this.reporterName
        .value
        .trim();

    const description =
      this.description
        .value
        .trim();

    if (
      !reporterName ||
      !description
    ) {
      return;
    }

    this.errorMessage.set(
      ''
    );

    this.successMessage.set(
      ''
    );

    this.sending.set(
      true
    );

    this.issueService
      .createIssue(
        description,
        reporterName,
        this.selectedFiles()
      )
      .pipe(
        finalize(() => {
          this.sending.set(
            false
          );
        })
      )
      .subscribe({
        next: response => {

          localStorage.setItem(
            'reporterName',
            reporterName
          );

          this.description.reset(
            ''
          );

          this.selectedFiles.set(
            []
          );

          this.successMessage.set(
            `Vikailmoitus #${response.id} lähetetty.`
          );
        },

        error: error => {

          console.error(
            error
          );

          this.errorMessage.set(
            getHttpErrorMessage(
              error,
              'Vikailmoituksen lähetys epäonnistui.'
            )
          );
        }
      });
  }

  private validateFiles(
    files: File[]
  ): string | null {

    if (
      files.length >
      ReportIssue.MaxAttachmentCount
    ) {
      return (
        'Voit liittää enintään ' +
        `${ReportIssue.MaxAttachmentCount} tiedostoa.`
      );
    }

    let totalSize = 0;

    for (const file of files) {

      totalSize +=
        file.size;

      if (
        totalSize >
        ReportIssue.MaxTotalSize
      ) {
        return (
          'Liitetiedostojen yhteiskoko ' +
          'saa olla enintään 150 Mt.'
        );
      }

      if (
        file.type.startsWith(
          'image/'
        ) &&
        file.size >
          ReportIssue.MaxImageSize
      ) {
        return (
          `Kuva ${file.name} on liian suuri. ` +
          'Kuvan enimmäiskoko on 10 Mt.'
        );
      }

      if (
        file.type.startsWith(
          'video/'
        ) &&
        file.size >
          ReportIssue.MaxVideoSize
      ) {
        return (
          `Video ${file.name} on liian suuri. ` +
          'Videon enimmäiskoko on 100 Mt.'
        );
      }
    }

    return null;
  }
}