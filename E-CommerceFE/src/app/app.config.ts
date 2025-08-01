import { ApplicationConfig, provideBrowserGlobalErrorListeners, provideZoneChangeDetection } from '@angular/core';
import { provideRouter } from '@angular/router';
import { routes } from './app.routes';
import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { AuthService } from './services/auth/auth.service';
import { LoginGuard } from './guards/Login/login-guard';
import { AuthGaurd } from './guards/Auth/auth-guard';
import { authInterceptor } from './interceptors/auth-interceptor';
import { CategoryService } from './services/category/category';
import { NewsService } from './services/news/news-service';
import { ProductService } from './services/product/product-service';

export const appConfig: ApplicationConfig = {
  providers: [
    provideBrowserGlobalErrorListeners(),
    provideZoneChangeDetection({ eventCoalescing: true }),
    provideRouter(routes),
    provideHttpClient(
      withInterceptors([authInterceptor])
    ),
    AuthService,
    LoginGuard,
    AuthGaurd,
    CategoryService,
    NewsService,
    ProductService
  ]
};
