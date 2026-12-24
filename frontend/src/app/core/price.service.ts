import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { environment } from '../../environments/environment';
import { CompareQuery, ItemComparison, PagedResult, StoreHistory } from './models';

@Injectable({ providedIn: 'root' })
export class PriceService {
  private readonly http = inject(HttpClient);
  private readonly url = `${environment.apiUrl}/prices`;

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

    return this.http.get<PagedResult<ItemComparison>>(`${this.url}/compare`, { params });
  }

  compareItem(itemId: number, pincode: string) {
    return this.http.get<ItemComparison>(`${this.url}/compare/${itemId}`, { params: { pincode } });
  }

  /** Daily prices for the last 30 days. */
  getHistory(itemId: number, pincode: string) {
    return this.http.get<StoreHistory[]>(`${this.url}/history/${itemId}`, { params: { pincode, days: 30 } });
  }

  setPrice(itemId: number, storeId: number, pincode: string, amount: number) {
    return this.http.put<void>(this.url, { itemId, storeId, pincode, amount });
  }
}
