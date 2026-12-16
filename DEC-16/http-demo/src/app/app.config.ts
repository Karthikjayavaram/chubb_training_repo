import { ApplicationConfig, provideBrowserGlobalErrorListeners } from '@angular/core';
import { provideRouter } from '@angular/router';
import { routes } from './app.routes';
import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { loggingInterceptor } from './logging-interceptor';
import { headerInterceptor } from './header-interceptor';
import { errorInterceptor } from './error-interceptor';
import { perfmonInterceptor } from './perfmon-interceptor';


export const appConfig: ApplicationConfig = {
  providers: [
    provideBrowserGlobalErrorListeners(),
    provideRouter(routes),
    provideHttpClient(
        withInterceptors([loggingInterceptor,
          headerInterceptor,errorInterceptor,perfmonInterceptor
        ])
    )
  ]
};
