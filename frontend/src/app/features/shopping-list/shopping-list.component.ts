import { CurrencyPipe } from '@angular/common';
import { Component, DestroyRef, OnInit, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { MatSnackBar } from '@angular/material/snack-bar';
import { RouterLink } from '@angular/router';
import { EMPTY, Observable, Subject, catchError, switchMap } from 'rxjs';
import { getErrorMessage } from '../../core/api-error';
import { LocationService } from '../../core/location.service';
import { ShoppingList, ShoppingListItem } from '../../core/models';
import { ShoppingListService } from '../../core/shopping-list.service';
import { PincodeSelectComponent } from '../../shared/pincode-select.component';
import { OrderCardComponent } from './order-card.component';

@Component({
  selector: 'app-shopping-list',
  standalone: true,
  imports: [
    CurrencyPipe,
    RouterLink,
    MatButtonModule,
    MatIconModule,
    MatProgressBarModule,
    OrderCardComponent,
    PincodeSelectComponent,
  ],
  templateUrl: './shopping-list.component.html',
  styleUrl: './shopping-list.component.scss',
})
export class ShoppingListComponent implements OnInit {
  private readonly shoppingListService = inject(ShoppingListService);
  private readonly snackBar = inject(MatSnackBar);
  private readonly location = inject(LocationService);
  private readonly destroyRef = inject(DestroyRef);

  readonly maxQuantity = 99;

  readonly list = signal<ShoppingList | null>(null);
  readonly loading = signal(true);
  readonly error = signal('');

  /** Emits every time the list should be loaded again. */
  private readonly load$ = new Subject<void>();

  ngOnInit() {
    this.load$
      .pipe(
        switchMap(() => {
          this.loading.set(true);
          return this.shoppingListService.get(this.location.pincode()).pipe(
            catchError((error) => {
              this.error.set(getErrorMessage(error));
              this.loading.set(false);
              return EMPTY;
            }),
          );
        }),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe((list) => {
        this.list.set(list);
        this.error.set('');
        this.loading.set(false);
      });

    this.load();
  }

  load() {
    this.load$.next();
  }

  changeQuantity(item: ShoppingListItem, change: number) {
    this.save(this.shoppingListService.setQuantity(item.itemId, item.quantity + change));
  }

  remove(item: ShoppingListItem) {
    this.save(this.shoppingListService.remove(item.itemId));
  }

  /** Saves a change, then reloads the list so the API works out the cheapest options again. */
  private save(request: Observable<void>) {
    this.loading.set(true); // also disables the buttons, so changes are saved one at a time
    request.subscribe({
      next: () => this.load(),
      error: (error) => {
        this.snackBar.open(getErrorMessage(error), 'Close', { duration: 5000 });
        this.load();
      },
    });
  }
}
