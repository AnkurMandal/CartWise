import { CurrencyPipe } from '@angular/common';
import { Component, DestroyRef, OnInit, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatDialog } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { EMPTY, Subject, catchError, debounceTime, forkJoin, switchMap } from 'rxjs';
import { getErrorMessage } from '../../core/api-error';
import { CatalogService } from '../../core/catalog.service';
import { LocationService } from '../../core/location.service';
import { Category, ItemComparison, PagedResult, Store } from '../../core/models';
import { PriceService } from '../../core/price.service';
import { PincodeSelectComponent } from '../../shared/pincode-select.component';
import { ItemDialogComponent, ItemDialogData } from './item-dialog.component';

@Component({
  selector: 'app-admin',
  standalone: true,
  imports: [
    CurrencyPipe,
    ReactiveFormsModule,
    MatButtonModule,
    MatFormFieldModule,
    MatInputModule,
    MatPaginatorModule,
    MatProgressBarModule,
    PincodeSelectComponent,
  ],
  templateUrl: './admin.component.html',
  styleUrl: './admin.component.scss',
})
export class AdminComponent implements OnInit {
  private readonly catalogService = inject(CatalogService);
  private readonly priceService = inject(PriceService);
  private readonly location = inject(LocationService);
  private readonly dialog = inject(MatDialog);
  private readonly destroyRef = inject(DestroyRef);

  readonly search = new FormControl('', { nonNullable: true });
  readonly pageSize = 10;
  pageIndex = 0;

  readonly stores = signal<Store[]>([]);
  readonly categories = signal<Category[]>([]);
  readonly result = signal<PagedResult<ItemComparison> | null>(null);
  readonly loading = signal(true);
  readonly error = signal('');

  private readonly load$ = new Subject<void>();

  ngOnInit() {
    this.search.valueChanges
      .pipe(debounceTime(300), takeUntilDestroyed(this.destroyRef))
      .subscribe(() => {
        this.pageIndex = 0;
        this.load();
      });

    this.load$
      .pipe(
        switchMap(() => {
          this.loading.set(true);
          return this.fetch().pipe(
            catchError((error) => {
              this.error.set(getErrorMessage(error));
              this.loading.set(false);
              return EMPTY;
            }),
          );
        }),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe(({ stores, categories, result }) => {
        this.stores.set(stores);
        this.categories.set(categories);
        this.result.set(result);
        this.error.set('');
        this.loading.set(false);
      });

    this.load();
  }

  load() {
    this.load$.next();
  }

  changePage(event: PageEvent) {
    this.pageIndex = event.pageIndex;
    this.load();
  }

  /** Opens the form. Without an item, it adds a new one. */
  openDialog(item: ItemComparison | null) {
    const data: ItemDialogData = {
      item,
      stores: this.stores(),
      categories: this.categories(),
      pincode: this.location.pincode(),
    };

    this.dialog
      .open(ItemDialogComponent, { data, width: '480px' })
      .afterClosed()
      .subscribe(() => this.load());
  }

  private fetch() {
    return forkJoin({
      stores: this.catalogService.getStores(),
      categories: this.catalogService.getCategories(),
      result: this.priceService.compare({
        search: this.search.value.trim(),
        categoryId: null,
        pincode: this.location.pincode(),
        page: this.pageIndex + 1,
        pageSize: this.pageSize,
      }),
    });
  }
}
