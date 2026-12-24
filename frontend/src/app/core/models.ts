// These match the DTOs returned by the API.

export interface Store {
  id: number;
  name: string;
  deliveryFee: number;
  smallCartFee: number;
  minimumOrderValue: number;
}

export interface Category {
  id: number;
  name: string;
}

export interface StorePrice {
  storeId: number;
  storeName: string;
  /** Null when the store does not sell the item. */
  amount: number | null;
  isCheapest: boolean;
  updatedAt: string | null;
}

export interface ItemComparison {
  itemId: number;
  name: string;
  unit: string;
  categoryName: string;
  lowestPrice: number | null;
  prices: StorePrice[];
}

export interface PagedResult<T> {
  items: T[];
  page: number;
  pageSize: number;
  totalCount: number;
}

export interface CompareQuery {
  search: string;
  categoryId: number | null;
  pincode: string;
  page: number;
  pageSize: number;
}

export interface User {
  id: number;
  name: string;
  email: string;
  role: 'User' | 'Admin';
}

export interface AuthResponse {
  token: string;
  expiresAt: string;
  user: User;
}
