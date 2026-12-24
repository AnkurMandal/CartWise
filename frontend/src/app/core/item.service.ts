import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { environment } from '../../environments/environment';
import { Item } from './models';

export interface SaveItemRequest {
  name: string;
  unit: string;
  categoryId: number;
}

/** Adding and updating items. Only admins are allowed to do this. */
@Injectable({ providedIn: 'root' })
export class ItemService {
  private readonly http = inject(HttpClient);
  private readonly url = `${environment.apiUrl}/items`;

  create(request: SaveItemRequest) {
    return this.http.post<Item>(this.url, request);
  }

  update(id: number, request: SaveItemRequest) {
    return this.http.put<Item>(`${this.url}/${id}`, request);
  }
}
