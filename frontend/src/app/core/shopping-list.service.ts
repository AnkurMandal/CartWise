import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { environment } from '../../environments/environment';
import { ShoppingList } from './models';

@Injectable({ providedIn: 'root' })
export class ShoppingListService {
  private readonly http = inject(HttpClient);
  private readonly url = `${environment.apiUrl}/shopping-list`;

  get(pincode: string) {
    return this.http.get<ShoppingList>(this.url, { params: { pincode } });
  }

  add(itemId: number) {
    return this.http.post<void>(this.url, { itemId, quantity: 1 });
  }

  setQuantity(itemId: number, quantity: number) {
    return this.http.put<void>(`${this.url}/${itemId}`, { quantity });
  }

  remove(itemId: number) {
    return this.http.delete<void>(`${this.url}/${itemId}`);
  }
}
