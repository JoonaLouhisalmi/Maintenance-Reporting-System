import {
  ApplicationRef,
  inject,
  Injectable
} from '@angular/core';

import {
  SwUpdate,
  VersionReadyEvent
} from '@angular/service-worker';

import {
  concat,
  filter,
  first,
  interval
} from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class AppUpdateService {

  private readonly appRef =
    inject(ApplicationRef);

  private readonly swUpdate =
    inject(SwUpdate);

  private started =
    false;

  start(): void {

    if (
      this.started ||
      !this.swUpdate.isEnabled
    ) {
      return;
    }

    this.started =
      true;

    this.swUpdate
      .versionUpdates
      .pipe(
        filter(
          (
            event
          ): event is VersionReadyEvent =>
            event.type ===
            'VERSION_READY'
        )
      )
      .subscribe(
        () => {

          const reload =
            window.confirm(
              'Sovelluksesta on saatavilla uusi versio. Ladataanko se nyt?'
            );

          if (reload) {
            window.location.reload();
          }
        }
      );

    this.swUpdate
      .unrecoverable
      .subscribe(
        () => {
          window.location.reload();
        }
      );

    const appIsStable =
      this.appRef
        .isStable
        .pipe(
          first(
            stable =>
              stable === true
          )
        );

    const checkEveryThirtyMinutes =
      interval(
        30 * 60 * 1000
      );

    concat(
      appIsStable,
      checkEveryThirtyMinutes
    )
      .subscribe(
        () => {
          void this.checkForUpdate();
        }
      );
  }

  private async checkForUpdate():
    Promise<void> {

    try {
      await this.swUpdate
        .checkForUpdate();
    }
    catch (error) {
      console.error(
        'Sovelluksen päivityksen tarkistus epäonnistui.',
        error
      );
    }
  }
}