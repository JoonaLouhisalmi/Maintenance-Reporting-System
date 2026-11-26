import {
  Component,
  computed,
  DestroyRef,
  inject,
  OnInit,
  signal
} from '@angular/core';

import {
  DatePipe
} from '@angular/common';

import {
  RouterLink
} from '@angular/router';

import {
  interval,
  finalize
} from 'rxjs';

import {
  takeUntilDestroyed
} from '@angular/core/rxjs-interop';

import {
  IssueData,
  IssueService
} from '../../services/issue';

import {
  getHttpErrorMessage
} from '../../shared/http-error-message';

@Component({
  selector: 'app-maintenance',

  imports: [
    DatePipe,
    RouterLink
  ],

  templateUrl:
    './maintenance.html',

  styleUrl:
    './maintenance.css'
})
export class Maintenance
  implements OnInit {

  readonly issueService =
    inject(IssueService);

  private readonly destroyRef =
    inject(DestroyRef);

  issues =
    signal<IssueData[]>([]);

  loading =
    signal(true);

  errorMessage =
    signal('');

  actionIssueId =
    signal<number | null>(
      null
    );

  newIssues =
    computed(() =>
      this.issues().filter(
        issue =>
          issue.status === 'NEW'
      )
    );

  inProgressIssues =
    computed(() =>
      this.issues().filter(
        issue =>
          issue.status ===
          'IN_PROGRESS'
      )
    );

  ngOnInit(): void {
    this.loadIssues(true);

    interval(30_000)
      .pipe(
        takeUntilDestroyed(
          this.destroyRef
        )
      )
      .subscribe(() => {

        if (
          this.actionIssueId() ===
          null
        ) {
          this.loadIssues(false);
        }

      });
  }

  loadIssues(
    showLoading = false
  ): void {

    if (showLoading) {
      this.loading.set(
        true
      );
    }

    this.issueService
      .getIssues()
      .pipe(
        finalize(() => {

          if (showLoading) {
            this.loading.set(
              false
            );
          }

        })
      )
      .subscribe({
        next: issues => {

          this.issues.set(
            issues
          );

          this.errorMessage.set(
            ''
          );
        },

        error: error => {

          console.error(
            error
          );

          this.errorMessage.set(
            getHttpErrorMessage(
              error,
              'Vikailmoitusten lataaminen epäonnistui.'
            )
          );
        }
      });
  }

  startIssue(
    id: number
  ): void {

    if (
      this.actionIssueId() !==
      null
    ) {
      return;
    }

    this.errorMessage.set(
      ''
    );

    this.actionIssueId.set(
      id
    );

    this.issueService
      .startIssue(id)
      .pipe(
        finalize(() =>
          this.actionIssueId.set(
            null
          )
        )
      )
      .subscribe({
        next: () => {
          this.loadIssues();
        },

        error: error => {

          console.error(
            error
          );

          this.errorMessage.set(
            getHttpErrorMessage(
              error,
              'Vian ottaminen työn alle epäonnistui.'
            )
          );
        }
      });
  }

  completeIssue(
    id: number
  ): void {

    if (
      this.actionIssueId() !==
      null
    ) {
      return;
    }

    const resolutionDescription =
      window.prompt(
        'Kirjoita korjauskuvaus:'
      );

    if (
      !resolutionDescription ||
      !resolutionDescription.trim()
    ) {
      return;
    }

    this.actionIssueId.set(
      id
    );

    this.issueService
      .completeIssue(
        id,
        resolutionDescription.trim()
      )
      .pipe(
        finalize(() =>
          this.actionIssueId.set(
            null
          )
        )
      )
      .subscribe({
        next: () => {
          this.loadIssues();
        },

        error: error => {

          console.error(
            error
          );

          this.errorMessage.set(
            getHttpErrorMessage(
              error,
              'Vian merkitseminen valmiiksi epäonnistui.'
            )
          );
        }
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