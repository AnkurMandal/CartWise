import { HttpClient } from '@angular/common/http';
import { Injectable, computed, inject, signal } from '@angular/core';
import { toObservable } from '@angular/core/rxjs-interop';
import { EMPTY, catchError, exhaustMap, of, switchMap, timer } from 'rxjs';
import { environment } from '../../environments/environment';
import { AuthService } from './auth.service';
import { AppNotification } from './models';

const CHECK_EVERY_MS = 30_000;

/** Asks the API for new notifications every 30 seconds while someone is logged in. */
@Injectable({ providedIn: 'root' })
export class NotificationService {
  private readonly http = inject(HttpClient);
  private readonly url = `${environment.apiUrl}/notifications`;

  readonly notifications = signal<AppNotification[]>([]); // newest first
  readonly unreadCount = computed(() => this.notifications().filter((n) => !n.isRead).length);
  readonly latestId = computed(() => this.notifications()[0]?.id ?? 0);

  constructor() {
    // switchMap stops the old timer when the user logs out or another user logs in.
    toObservable(inject(AuthService).user)
      .pipe(switchMap((user) => (user ? this.checkRegularly() : of([]))))
      .subscribe((notifications) => this.notifications.set(notifications));
  }

  markAllRead() {
    if (this.unreadCount() === 0) {
      return;
    }

    this.http.post<void>(`${this.url}/mark-read`, { lastSeenId: this.latestId() }).subscribe({
      next: () => this.notifications.update((list) => list.map((n) => ({ ...n, isRead: true }))),
      error: () => {}, // not important enough to show an error; they simply stay unread
    });
  }

  private checkRegularly() {
    return timer(0, CHECK_EVERY_MS).pipe(
      // A failed check is ignored, because the next one runs in 30 seconds anyway.
      exhaustMap(() => this.http.get<AppNotification[]>(this.url).pipe(catchError(() => EMPTY))),
    );
  }
}
