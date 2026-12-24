import { CurrencyPipe } from '@angular/common';
import { Component, Input } from '@angular/core';
import { StoreOrder } from '../../core/models';

/** Shows one order like a receipt: the items, the fees and the total. */
@Component({
  selector: 'app-order-card',
  standalone: true,
  imports: [CurrencyPipe],
  templateUrl: './order-card.component.html',
  styleUrl: './order-card.component.scss',
})
export class OrderCardComponent {
  @Input({ required: true }) order!: StoreOrder;
}
