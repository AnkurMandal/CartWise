import { CurrencyPipe } from '@angular/common';
import { Component, DestroyRef, OnInit, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { NonNullableFormBuilder, ReactiveFormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { MatSelectModule } from '@angular/material/select';
import { MatSnackBar } from '@angular/material/snack-bar';
import { Router, RouterLink } from '@angular/router';
import { EMPTY, Subject, catchError, debounceTime, forkJoin, switchMap } from 'rxjs';
import { getErrorMessage } from '../../core/api-error';
import { AuthService } from '../../core/auth.service';
import { CatalogService } from '../../core/catalog.service';
import { LocationService } from '../../core/location.service';
import { Category, ItemComparison, PagedResult, Store } from '../../core/models';
import { PINCODES } from '../../core/pincodes';
import { PriceService } from '../../core/price.service';
import { ShoppingListService } from '../../core/shopping-list.service';

@Component({
  selector: 'app-compare',
  standalone: true,
  imports: [
    CurrencyPipe,
    ReactiveFormsModule,
    RouterLink,
    MatButtonModule,
    MatFormFieldModule,
    MatIconModule,
    MatInputModule,
    MatPaginatorModule,
    MatProgressBarModule,
    MatSelectModule,
  ],
  templateUrl: './compare.component.html',
  styleUrl: './compare.component.scss',
})
export class CompareComponent implements OnInit {
  private readonly catalogService = inject(CatalogService);
  private readonly priceService = inject(PriceService);
  private readonly shoppingListService = inject(ShoppingListService);
  private readonly location = inject(LocationService);
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);
  private readonly snackBar = inject(MatSnackBar);
  private readonly destroyRef = inject(DestroyRef);
  private readonly fb = inject(NonNullableFormBuilder);

  readonly pincodes = PINCODES;
  readonly filters = this.fb.group({
    search: '',
    categoryId: 0, // 0 means all categories
    pincode: this.location.pincode(),
  });

  readonly stores = signal<Store[]>([]);
  readonly categories = signal<Category[]>([]);
  readonly result = signal<PagedResult<ItemComparison> | null>(null);
  readonly loading = signal(true);
  readonly error = signal('');
  /** The item being added to the list right now, so its button can be disabled. */
  readonly addingItemId = signal<number | null>(null);

  pageIndex = 0;
  pageSize = 10;

  /** Emits every time the prices should be loaded again. */
  private readonly loadPrices$ = new Subject<void>();

  ngOnInit() {
    // Wait until the user stops typing for 300 ms, so we do not call the API on every key press.
    this.filters.valueChanges
      .pipe(debounceTime(300), takeUntilDestroyed(this.destroyRef))
      .subscribe(() => {
        this.location.pincode.set(this.filters.getRawValue().pincode);
        this.pageIndex = 0;
        // If the first load failed, the stores are still missing, so load everything again.
        if (this.stores().length === 0) {
          this.loadPage();
        } else {
          this.loadPrices$.next();
        }
      });

    // switchMap cancels the previous request, so a slow old response cannot replace a newer one.
    this.loadPrices$
      .pipe(
        switchMap(() => {
          this.loading.set(true);
          return this.fetchPrices().pipe(
            catchError((error) => {
              this.showError(error);
              return EMPTY;
            }),
          );
        }),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe((result) => {
        this.result.set(result);
        this.error.set('');
        this.loading.set(false);
      });

    this.loadPage();
  }

  /** Loads the stores and categories first, then the prices. Also used by "Try again". */
  loadPage() {
    this.loading.set(true);
    this.error.set('');

    forkJoin({
      stores: this.catalogService.getStores(),
      categories: this.catalogService.getCategories(),
    })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: ({ stores, categories }) => {
          this.stores.set(stores);
          this.categories.set(categories);
          this.loadPrices$.next();
        },
        error: (error) => this.showError(error),
      });
  }

  changePage(event: PageEvent) {
    this.pageIndex = event.pageIndex;
    this.pageSize = event.pageSize;
    this.loadPrices$.next();
  }

  clearFilters() {
    this.filters.patchValue({ search: '', categoryId: 0 });
  }

  addToList(item: ItemComparison) {
    if (!this.auth.user()) {
      this.router.navigate(['/login']);
      return;
    }

    this.addingItemId.set(item.itemId);
    this.shoppingListService.add(item.itemId).subscribe({
      next: () => {
        this.addingItemId.set(null);
        this.snackBar
          .open(`${item.name} added to your list`, 'View list', { duration: 4000 })
          .onAction()
          .subscribe(() => this.router.navigate(['/shopping-list']));
      },
      error: (error) => {
        this.addingItemId.set(null);
        this.snackBar.open(getErrorMessage(error), 'Close', { duration: 5000 });
      },
    });
  }

  private fetchPrices() {
    const { search, categoryId, pincode } = this.filters.getRawValue();
    return this.priceService.compare({
      search: search.trim(),
      categoryId: categoryId || null,
      pincode,
      page: this.pageIndex + 1, // the paginator counts from 0, the API from 1
      pageSize: this.pageSize,
    });
  }

  private showError(error: unknown) {
    this.error.set(getErrorMessage(error));
    this.loading.set(false);
  }
}
