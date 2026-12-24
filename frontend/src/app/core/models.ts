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
  categoryId: number;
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

export interface ShoppingListItem {
  itemId: number;
  name: string;
  unit: string;
  quantity: number;
  /** Null when no store sells the item at this pincode. */
  lowestPrice: number | null;
  cheapestStores: string[];
}

export interface OrderLine {
  itemId: number;
  name: string;
  unit: string;
  quantity: number;
  amount: number;
}

export interface StoreOrder {
  storeId: number;
  storeName: string;
  lines: OrderLine[];
  subtotal: number;
  deliveryFee: number;
  smallCartFee: number;
  total: number;
  missingItems: string[];
}

export interface SplitOrder {
  orders: StoreOrder[];
  total: number;
  /** Null when no single store sells the whole list, so there is nothing to compare with. */
  savings: number | null;
}

export interface ShoppingList {
  items: ShoppingListItem[];
  storeOptions: StoreOrder[];
  bestSingleStore: StoreOrder | null;
  bestSplit: SplitOrder | null;
}

export interface PricePoint {
  /** A day without a time, such as "2026-01-15". */
  date: string;
  amount: number;
}

export interface StoreHistory {
  storeId: number;
  storeName: string;
  points: PricePoint[];
}

export interface Item {
  id: number;
  name: string;
  unit: string;
  categoryId: number;
  categoryName: string;
}

export interface PriceAlert {
  id: number;
  itemId: number;
  itemName: string;
  itemUnit: string;
  pincode: string;
  targetPrice: number;
}

export interface AppNotification {
  id: number;
  message: string;
  isRead: boolean;
  createdAt: string;
}
