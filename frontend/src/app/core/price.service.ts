import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { environment } from '../../environments/environment';
import { CompareQuery, ItemComparison, PagedResult } from './models';

@Injectable({ providedIn: 'root' })
export class PriceService {
  private readonly http = inject(HttpClient);

  compare(query: CompareQuery) {
    let params = new HttpParams()
      .set('pincode', query.pincode)
      .set('page', query.page)
      .set('pageSize', query.pageSize);

    if (query.search) {
      params = params.set('search', query.search);
    }
    if (query.categoryId !== null) {
      params = params.set('categoryId', query.categoryId);
    }

    return this.http.get<PagedResult<ItemComparison>>(`${environment.apiUrl}/prices/compare`, { params });
  }
}
