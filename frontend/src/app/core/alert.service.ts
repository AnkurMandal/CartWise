import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { environment } from '../../environments/environment';
import { PriceAlert } from './models';

@Injectable({ providedIn: 'root' })
export class AlertService {
  private readonly http = inject(HttpClient);
  private readonly url = `${environment.apiUrl}/alerts`;

  getAll() {
    return this.http.get<PriceAlert[]>(this.url);
  }

  save(itemId: number, pincode: string, targetPrice: number) {
    return this.http.post<void>(this.url, { itemId, pincode, targetPrice });
  }

  delete(id: number) {
    return this.http.delete<void>(`${this.url}/${id}`);
  }
}
