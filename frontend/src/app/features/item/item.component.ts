import { CurrencyPipe } from '@angular/common';
import { Component, DestroyRef, OnInit, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { MatButtonModule } from '@angular/material/button';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { EMPTY, Subject, catchError, forkJoin, switchMap } from 'rxjs';
import { getErrorMessage } from '../../core/api-error';
import { AuthService } from '../../core/auth.service';
import { LocationService } from '../../core/location.service';
import { ItemComparison, StoreHistory } from '../../core/models';
import { PriceService } from '../../core/price.service';
import { PincodeSelectComponent } from '../../shared/pincode-select.component';
import { AlertFormComponent } from './alert-form.component';
import { PriceChartComponent } from './price-chart.component';
import { getStoreColor } from './store-colors';

@Component({
  selector: 'app-item',
  standalone: true,
  imports: [
    CurrencyPipe,
    RouterLink,
    MatButtonModule,
    MatProgressBarModule,
    PincodeSelectComponent,
    AlertFormComponent,
    PriceChartComponent,
  ],
  templateUrl: './item.component.html',
  styleUrl: './item.component.scss',
})
export class ItemComponent implements OnInit {
  private readonly priceService = inject(PriceService);
  private readonly destroyRef = inject(DestroyRef);
  private readonly itemId = Number(inject(ActivatedRoute).snapshot.paramMap.get('id'));

  readonly auth = inject(AuthService);
  readonly location = inject(LocationService);
  readonly getStoreColor = getStoreColor;

  readonly item = signal<ItemComparison | null>(null);
  readonly history = signal<StoreHistory[]>([]);
  readonly loading = signal(true);
  readonly error = signal('');

  private readonly load$ = new Subject<void>();

  ngOnInit() {
    this.load$
      .pipe(
        switchMap(() => {
          this.loading.set(true);
          const pincode = this.location.pincode();
          return forkJoin({
            item: this.priceService.compareItem(this.itemId, pincode),
            history: this.priceService.getHistory(this.itemId, pincode),
          }).pipe(
            catchError((error) => {
              this.error.set(getErrorMessage(error));
              this.loading.set(false);
              return EMPTY;
            }),
          );
        }),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe(({ item, history }) => {
        this.item.set(item);
        this.history.set(history);
        this.error.set('');
        this.loading.set(false);
      });

    this.load();
  }

  load() {
    this.load$.next();
  }
}
