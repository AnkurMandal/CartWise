import { CurrencyPipe, DatePipe } from '@angular/common';
import { Component, effect, inject, signal, untracked } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { RouterLink } from '@angular/router';
import { AlertService } from '../../core/alert.service';
import { getErrorMessage } from '../../core/api-error';
import { PriceAlert } from '../../core/models';
import { NotificationService } from '../../core/notification.service';
import { LocationService } from '../../core/location.service';
import { PINCODES } from '../../core/pincodes';

@Component({
  selector: 'app-alerts',
  standalone: true,
  imports: [CurrencyPipe, DatePipe, RouterLink, MatButtonModule],
  templateUrl: './alerts.component.html',
  styleUrl: './alerts.component.scss',
})
export class AlertsComponent {
  private readonly alertService = inject(AlertService);
  private readonly notificationService = inject(NotificationService);
  readonly location = inject(LocationService);

  readonly notifications = this.notificationService.notifications;
  /** Null until the first load is done. */
  readonly alerts = signal<PriceAlert[] | null>(null);
  readonly error = signal('');

  constructor() {
    // Runs when the page opens and again when a new notification arrives.
    effect(() => {
      this.notificationService.latestId();

      // untracked: only a new notification should run this again, not the changes made here.
      untracked(() => {
        this.notificationService.markAllRead();
        this.loadAlerts(); // an alert that fired is no longer active
      });
    });
  }

  remove(alert: PriceAlert) {
    this.alertService.delete(alert.id).subscribe({
      next: () => this.loadAlerts(),
      error: (error) => this.error.set(getErrorMessage(error)),
    });
  }

  getCity(pincode: string) {
    return PINCODES.find((p) => p.code === pincode)?.city ?? pincode;
  }

  private loadAlerts() {
    this.alertService.getAll().subscribe({
      next: (alerts) => {
        this.alerts.set(alerts);
        this.error.set('');
      },
      error: (error) => this.error.set(getErrorMessage(error)),
    });
  }
}
