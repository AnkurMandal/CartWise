import { Component, inject, signal } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { forkJoin, of, switchMap, tap } from 'rxjs';
import { getErrorMessage } from '../../core/api-error';
import { ItemService } from '../../core/item.service';
import { Category, ItemComparison, Store } from '../../core/models';
import { PriceService } from '../../core/price.service';

export interface ItemDialogData {
  /** Null when adding a new item. */
  item: ItemComparison | null;
  stores: Store[];
  categories: Category[];
  pincode: string;
}

/** Form to add or edit an item and its price in every store, for one pincode. */
@Component({
  selector: 'app-item-dialog',
  standalone: true,
  imports: [
    ReactiveFormsModule,
    MatButtonModule,
    MatDialogModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
  ],
  templateUrl: './item-dialog.component.html',
  styleUrl: './item-dialog.component.scss',
})
export class ItemDialogComponent {
  private readonly itemService = inject(ItemService);
  private readonly priceService = inject(PriceService);
  private readonly dialogRef = inject(MatDialogRef<ItemDialogComponent>);
  private readonly fb = inject(NonNullableFormBuilder);

  readonly data = inject<ItemDialogData>(MAT_DIALOG_DATA);
  readonly saving = signal(false);
  readonly error = signal('');

  private itemId = this.data.item?.itemId ?? null;

  readonly form = this.fb.group({
    name: [this.data.item?.name ?? '', [Validators.required, Validators.pattern(/\S/)]],
    unit: [this.data.item?.unit ?? '', [Validators.required, Validators.pattern(/\S/)]],
    categoryId: [this.data.item?.categoryId ?? this.data.categories[0].id],
    // One price per store, in the same order as data.stores. Empty means "not sold here".
    prices: this.fb.array(
      this.data.stores.map((store) => {
        const current = this.getCurrentPrice(store.id);
        const validators = [Validators.min(0.01), Validators.max(100_000)];
        // The API can change a price but not delete it, so an existing price cannot be emptied.
        return this.fb.control<number | null>(current, current === null ? validators : [Validators.required, ...validators]);
      }),
    ),
  });

  save() {
    if (this.form.invalid || this.saving()) {
      return;
    }

    const { name, unit, categoryId, prices } = this.form.getRawValue();
    const request = { name, unit, categoryId };
    this.saving.set(true);
    this.error.set('');

    const saveItem = this.itemId === null
      ? this.itemService.create(request)
      : this.itemService.update(this.itemId, request);

    saveItem
      .pipe(
        // Remember the new id. If saving a price fails, the next try updates this item
        // instead of adding it twice.
        tap((item) => (this.itemId = item.id)),
        switchMap((item) => this.savePrices(item.id, prices)),
      )
      .subscribe({
        next: () => this.dialogRef.close(),
        error: (error) => {
          this.error.set(getErrorMessage(error));
          this.saving.set(false);
        },
      });
  }

  /** Sends only the prices that were changed. */
  private savePrices(itemId: number, prices: (number | null)[]) {
    const requests = this.data.stores
      .map((store, index) => ({ storeId: store.id, amount: prices[index] }))
      .filter(({ storeId, amount }) => amount !== null && amount !== this.getCurrentPrice(storeId))
      .map(({ storeId, amount }) => this.priceService.setPrice(itemId, storeId, this.data.pincode, amount!));

    // forkJoin never emits for an empty list, so handle "no changes" separately.
    return requests.length > 0 ? forkJoin(requests) : of([]);
  }

  private getCurrentPrice(storeId: number) {
    return this.data.item?.prices.find((price) => price.storeId === storeId)?.amount ?? null;
  }
}
