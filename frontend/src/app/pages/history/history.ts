import {
  Component,
  computed,
  inject,
  OnInit,
  signal
} from '@angular/core';

import {
  DatePipe
} from '@angular/common';

import {
  FormsModule
} from '@angular/forms';

import {
  RouterLink
} from '@angular/router';

import {
  IssueData,
  IssueService
} from '../../services/issue';

import {
  issueStatusLabel
} from '../../shared/issue-status';

@Component({
  selector: 'app-history',

  imports: [
    DatePipe,
    FormsModule,
    RouterLink
  ],

  templateUrl:
    './history.html',

  styleUrl:
    './history.css'
})
export class History
  implements OnInit {

  private readonly issueService =
    inject(IssueService);

  issues =
    signal<IssueData[]>([]);

  loading =
    signal(true);

  errorMessage =
    signal('');

  searchText =
    signal('');

  fromDate =
    signal('');

  toDate =
    signal('');

  readonly statusLabel =
    issueStatusLabel;

  filteredIssues =
    computed(() => {

      const search =
        this.searchText()
          .trim()
          .toLowerCase();

      const from =
        this.fromDate();

      const to =
        this.toDate();

      return this.issues()
        .filter(issue => {

          const matchesSearch =
            !search ||
            issue.description
              .toLowerCase()
              .includes(search) ||
            issue.reporterName
              .toLowerCase()
              .includes(search);

          if (!matchesSearch) {
            return false;
          }

          const closedAtValue =
            issue.completedAt ??
            issue.cancelledAt;

          if (!closedAtValue) {
            return false;
          }

          const closedAt =
            new Date(
              closedAtValue
            );

          if (from) {
            const fromDate =
              new Date(
                `${from}T00:00:00`
              );

            if (
              closedAt <
              fromDate
            ) {
              return false;
            }
          }

          if (to) {
            const toDate =
              new Date(
                `${to}T23:59:59`
              );

            if (
              closedAt >
              toDate
            ) {
              return false;
            }
          }

          return true;
        });
    });

  ngOnInit(): void {
    this.loadHistory();
  }

  loadHistory(): void {
    this.loading.set(
      true
    );

    this.errorMessage.set(
      ''
    );

    this.issueService
      .getHistory()
      .subscribe({
        next: issues => {
          this.issues.set(
            issues
          );

          this.loading.set(
            false
          );
        },

        error: error => {
          console.error(
            error
          );

          this.errorMessage.set(
            'Historian lataaminen epäonnistui.'
          );

          this.loading.set(
            false
          );
        }
      });
  }

  updateSearch(
    value: string
  ): void {
    this.searchText.set(
      value
    );
  }

  updateFromDate(
    value: string
  ): void {
    this.fromDate.set(
      value
    );
  }

  updateToDate(
    value: string
  ): void {
    this.toDate.set(
      value
    );
  }

  clearFilters(): void {
    this.searchText.set(
      ''
    );

    this.fromDate.set(
      ''
    );

    this.toDate.set(
      ''
    );
  }

  closedAt(
    issue: IssueData
  ): string | null {

    return (
      issue.completedAt ??
      issue.cancelledAt
    );
  }
}