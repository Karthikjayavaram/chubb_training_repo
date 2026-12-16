import { HttpInterceptorFn, HttpResponse } from '@angular/common/http';
import { tap } from 'rxjs/internal/operators/tap';

export const perfmonInterceptor: HttpInterceptorFn = (req, next) => {
  const startTime = Date.now();
    const urlPath = new URL(req.url, window.location.origin).pathname;
  return next(req).pipe(
        tap(
           event => {

            if(event instanceof HttpResponse) {
              const endTime = Date.now();
              const duration = endTime - startTime;
              console.log(`${req.method} ${urlPath} completed in  ${duration} ms`);
            }
           }
        )
  );
};
