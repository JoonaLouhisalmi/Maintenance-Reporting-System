import {
  inject,
  Injectable
} from '@angular/core';

import {
  HttpClient
} from '@angular/common/http';

import {
  from,
  Observable,
  switchMap
} from 'rxjs';

export interface AttachmentData {
  id: number;
  originalFileName: string;
  contentType: string;
  filePath: string;
}

export interface CommentData {
  id: number;
  text: string;
  createdAt: string;

  authorUserId?:
    number | null;

  authorName?:
    string | null;
}

export interface StatusHistoryData {
  id: number;
  status: string;
  changedAt: string;

  changedByUserId?:
    number | null;

  changedByName?:
    string | null;
}

export interface IssueData {
  id: number;
  description: string;
  reporterName: string;
  status: string;
  createdAt: string;

  completedAt:
    string | null;

  resolutionDescription:
    string | null;

  cancelledAt:
    string | null;

  cancellationReason:
    string | null;

  assignedToUserId:
    number | null;

  assignedToName:
    string | null;

  attachments:
    AttachmentData[];

  comments?:
    CommentData[];

  statusHistory?:
    StatusHistoryData[];
}

export interface CreateIssueResponse
  extends IssueData {

  receivedFiles: number;
}

export interface IssueStateResponse {
  id: number;
  description: string;
  reporterName: string;
  status: string;
  createdAt: string;

  completedAt:
    string | null;

  resolutionDescription:
    string | null;

  cancelledAt:
    string | null;

  cancellationReason:
    string | null;

  assignedToUserId:
    number | null;

  assignedToName:
    string | null;
}

@Injectable({
  providedIn: 'root'
})
export class IssueService {
  private readonly http =
    inject(HttpClient);

  private readonly apiUrl =
    '/api/issues';

  createIssue(
    description: string,
    reporterName: string,
    files: File[]
  ): Observable<CreateIssueResponse> {

    const prepareFiles =
      Promise.all(
        files.map(
          async file => {

            const bytes =
              await file.arrayBuffer();

            const blob =
              new Blob(
                [bytes],
                {
                  type:
                    file.type ||
                    'application/octet-stream'
                }
              );

            return {
              blob,
              fileName:
                file.name
            };
          }
        )
      );

    return from(
      prepareFiles
    ).pipe(
      switchMap(
        preparedFiles => {

          const formData =
            new FormData();

          formData.append(
            'description',
            description
          );

          formData.append(
            'reporterName',
            reporterName
          );

          for (
            const file of
            preparedFiles
          ) {
            formData.append(
              'files',
              file.blob,
              file.fileName
            );
          }

          return this.http
            .post<CreateIssueResponse>(
              this.apiUrl,
              formData
            );
        }
      )
    );
  }

  getIssues():
    Observable<IssueData[]> {

    return this.http
      .get<IssueData[]>(
        this.apiUrl
      );
  }

  getIssue(
    id: number
  ): Observable<IssueData> {

    return this.http
      .get<IssueData>(
        `${this.apiUrl}/${id}`
      );
  }

  getHistory():
    Observable<IssueData[]> {

    return this.http
      .get<IssueData[]>(
        `${this.apiUrl}/history`
      );
  }

  startIssue(
    id: number
  ): Observable<IssueStateResponse> {

    return this.http
      .post<IssueStateResponse>(
        `${this.apiUrl}/${id}/start`,
        {}
      );
  }

  completeIssue(
    id: number,
    resolutionDescription: string
  ): Observable<IssueStateResponse> {

    return this.http
      .post<IssueStateResponse>(
        `${this.apiUrl}/${id}/complete`,
        {
          resolutionDescription
        }
      );
  }

  cancelIssue(
    id: number,
    cancellationReason: string
  ): Observable<IssueStateResponse> {

    return this.http
      .post<IssueStateResponse>(
        `${this.apiUrl}/${id}/cancel`,
        {
          cancellationReason
        }
      );
  }

  addComment(
    issueId: number,
    text: string
  ): Observable<CommentData> {

    return this.http
      .post<CommentData>(
        `${this.apiUrl}/${issueId}/comments`,
        {
          text
        }
      );
  }

  deleteAttachment(
    issueId: number,
    attachmentId: number
  ): Observable<void> {

    return this.http.delete<void>(
      `${this.apiUrl}/${issueId}/attachments/${attachmentId}`
    );
  }

  fileUrl(
    filePath: string
  ): string {

    return filePath;
  }
}
