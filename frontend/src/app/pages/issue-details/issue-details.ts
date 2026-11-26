import {
  Component,
  inject,
  OnInit,
  signal
} from '@angular/core';

import {
  DatePipe
} from '@angular/common';

import {
  FormControl,
  ReactiveFormsModule,
  Validators
} from '@angular/forms';

import {
  ActivatedRoute,
  RouterLink
} from '@angular/router';

import {
  finalize
} from 'rxjs';

import {
  IssueData,
  IssueService
} from '../../services/issue';

import {
  issueStatusLabel
} from '../../shared/issue-status';

import {
  getHttpErrorMessage
} from '../../shared/http-error-message';

@Component({
  selector: 'app-issue-details',

  imports: [
    DatePipe,
    ReactiveFormsModule,
    RouterLink
  ],

  templateUrl:
    './issue-details.html',

  styleUrl:
    './issue-details.css'
})
export class IssueDetails
  implements OnInit {

  private readonly route =
    inject(ActivatedRoute);

  private readonly issueService =
    inject(IssueService);

  issue =
    signal<IssueData | null>(
      null
    );

  loading =
    signal(true);

  actionLoading =
    signal(false);

  deletingAttachmentId =
    signal<number | null>(
      null
    );

  errorMessage =
    signal('');

  comment =
    new FormControl(
      '',
      {
        nonNullable: true,
        validators: [
          Validators.required
        ]
      }
    );

  resolutionDescription =
    new FormControl(
      '',
      {
        nonNullable: true,
        validators: [
          Validators.required
        ]
      }
    );

  cancellationReason =
    new FormControl(
      '',
      {
        nonNullable: true,
        validators: [
          Validators.required
        ]
      }
    );

  readonly statusLabel =
    issueStatusLabel;

  ngOnInit(): void {
    this.loadIssue();
  }

  loadIssue(): void {

    const id =
      Number(
        this.route.snapshot
          .paramMap
          .get('id')
      );

    if (!Number.isFinite(id)) {
      this.errorMessage.set(
        'Virheellinen vikailmoituksen tunnus.'
      );

      this.loading.set(
        false
      );

      return;
    }

    this.loading.set(
      true
    );

    this.issueService
      .getIssue(id)
      .pipe(
        finalize(() =>
          this.loading.set(
            false
          )
        )
      )
      .subscribe({
        next: issue => {

          this.issue.set(
            issue
          );

          this.errorMessage.set(
            ''
          );
        },

        error: error => {

          this.errorMessage.set(
            getHttpErrorMessage(
              error,
              'Vikailmoituksen lataaminen epäonnistui.'
            )
          );
        }
      });
  }

  deleteAttachment(
    attachmentId: number
  ): void {

    const issue =
      this.issue();

    if (!issue) {
      return;
    }

    const confirmed =
      window.confirm(
        'Poistetaanko tämä liite pysyvästi?'
      );

    if (!confirmed) {
      return;
    }

    this.deletingAttachmentId.set(
      attachmentId
    );

    this.issueService
      .deleteAttachment(
        issue.id,
        attachmentId
      )
      .pipe(
        finalize(() =>
          this.deletingAttachmentId.set(
            null
          )
        )
      )
      .subscribe({
        next: () => {
          this.loadIssue();
        },

        error: error => {

          this.errorMessage.set(
            getHttpErrorMessage(
              error,
              'Liitteen poistaminen epäonnistui.'
            )
          );
        }
      });
  }

  startIssue(): void {

    const issue =
      this.issue();

    if (
      !issue ||
      this.actionLoading()
    ) {
      return;
    }

    this.actionLoading.set(
      true
    );

    this.issueService
      .startIssue(
        issue.id
      )
      .pipe(
        finalize(() =>
          this.actionLoading.set(
            false
          )
        )
      )
      .subscribe({
        next: () =>
          this.loadIssue(),

        error: error =>
          this.errorMessage.set(
            getHttpErrorMessage(
              error,
              'Vian ottaminen työn alle epäonnistui.'
            )
          )
      });
  }

  completeIssue(): void {

    const issue =
      this.issue();

    if (!issue) {
      return;
    }

    this.resolutionDescription
      .markAsTouched();

    const description =
      this.resolutionDescription
        .value
        .trim();

    if (!description) {
      return;
    }

    this.actionLoading.set(
      true
    );

    this.issueService
      .completeIssue(
        issue.id,
        description
      )
      .pipe(
        finalize(() =>
          this.actionLoading.set(
            false
          )
        )
      )
      .subscribe({
        next: () => {

          this.resolutionDescription
            .reset('');

          this.loadIssue();
        },

        error: error =>
          this.errorMessage.set(
            getHttpErrorMessage(
              error,
              'Vian merkitseminen valmiiksi epäonnistui.'
            )
          )
      });
  }

  cancelIssue(): void {

    const issue =
      this.issue();

    if (!issue) {
      return;
    }

    this.cancellationReason
      .markAsTouched();

    const reason =
      this.cancellationReason
        .value
        .trim();

    if (!reason) {
      return;
    }

    this.actionLoading.set(
      true
    );

    this.issueService
      .cancelIssue(
        issue.id,
        reason
      )
      .pipe(
        finalize(() =>
          this.actionLoading.set(
            false
          )
        )
      )
      .subscribe({
        next: () => {

          this.cancellationReason
            .reset('');

          this.loadIssue();
        },

        error: error =>
          this.errorMessage.set(
            getHttpErrorMessage(
              error,
              'Vikailmoituksen peruuttaminen epäonnistui.'
            )
          )
      });
  }

  addComment(): void {

    const issue =
      this.issue();

    if (!issue) {
      return;
    }

    const text =
      this.comment
        .value
        .trim();

    if (!text) {
      this.comment
        .markAsTouched();

      return;
    }

    this.actionLoading.set(
      true
    );

    this.issueService
      .addComment(
        issue.id,
        text
      )
      .pipe(
        finalize(() =>
          this.actionLoading.set(
            false
          )
        )
      )
      .subscribe({
        next: () => {

          this.comment.reset(
            ''
          );

          this.loadIssue();
        },

        error: error =>
          this.errorMessage.set(
            getHttpErrorMessage(
              error,
              'Kommentin lisääminen epäonnistui.'
            )
          )
      });
  }

  fileUrl(
    filePath: string
  ): string {

    return this.issueService
      .fileUrl(filePath);
  }

  isImage(
    contentType: string
  ): boolean {

    return contentType
      .startsWith('image/');
  }

  isVideo(
    contentType: string
  ): boolean {

    return contentType
      .startsWith('video/');
  }
}