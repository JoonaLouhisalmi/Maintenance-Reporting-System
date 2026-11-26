import {
  ApplicationConfig,
  inject,
  isDevMode,
  provideAppInitializer,
  provideBrowserGlobalErrorListeners
} from '@angular/core';

import {
  provideRouter
} from '@angular/router';

import {
  provideHttpClient,
  withInterceptors
} from '@angular/common/http';

import {
  provideServiceWorker
} from '@angular/service-worker';

import {
  routes
} from './app.routes';

import {
  credentialsInterceptor
} from './auth/credentials.interceptor';

import {
  AppUpdateService
} from './services/app-update.service';

export const appConfig:
  ApplicationConfig = {

  providers: [
    provideBrowserGlobalErrorListeners(),

    provideRouter(routes),

    provideHttpClient(
      withInterceptors([
        credentialsInterceptor
      ])
    ),

    provideServiceWorker(
      'ngsw-worker.js',
      {
        enabled: !isDevMode(),

        registrationStrategy:
          'registerWhenStable:30000'
      }
    ),

    provideAppInitializer(
      () => {
        inject(
          AppUpdateService
        ).start();
      }
    )
  ]
};