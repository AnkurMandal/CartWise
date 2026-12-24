import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { environment } from '../../environments/environment';
import { Category, Store } from './models';

@Injectable({ providedIn: 'root' })
export class CatalogService {
  private readonly http = inject(HttpClient);

  getStores() {
    return this.http.get<Store[]>(`${environment.apiUrl}/stores`);
  }

  getCategories() {
    return this.http.get<Category[]>(`${environment.apiUrl}/categories`);
  }
}
