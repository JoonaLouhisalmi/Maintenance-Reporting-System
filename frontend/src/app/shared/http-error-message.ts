import {
  HttpErrorResponse
} from '@angular/common/http';

export function getHttpErrorMessage(
  error: unknown,
  fallback: string
): string {

  if (
    error instanceof
    HttpErrorResponse
  ) {
    if (error.status === 0) {
      return 'Palvelimeen ei saatu yhteyttä.';
    }

    if (error.status === 413) {
      return 'Lähetys on liian suuri.';
    }

    if (
      error.status === 401
    ) {
      return 'Kirjautuminen on vanhentunut. Kirjaudu uudelleen.';
    }

    if (
      error.status === 403
    ) {
      return 'Sinulla ei ole oikeutta tähän toimintoon.';
    }

    if (
      typeof error.error ===
        'string' &&
      error.error.trim()
    ) {
      return error.error.trim();
    }

    if (
      error.error &&
      typeof error.error ===
        'object'
    ) {
      const data =
        error.error as
        Record<string, unknown>;

      const message =
        data['message'] ??
        data['detail'] ??
        data['title'];

      if (
        typeof message ===
          'string' &&
        message.trim()
      ) {
        return message.trim();
      }
    }
  }

  return fallback;
}