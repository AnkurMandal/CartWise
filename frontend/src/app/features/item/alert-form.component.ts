import { CurrencyPipe } from '@angular/common';
import { Component, Input, OnChanges, inject, signal } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { AlertService } from '../../core/alert.service';
import { getErrorMessage } from '../../core/api-error';
import { PriceAlert } from '../../core/models';

/** Lets the user set, change or remove the target price of one item. */
@Component({
  selector: 'app-alert-form',
  standalone: true,
  imports: [CurrencyPipe, ReactiveFormsModule, MatButtonModule, MatFormFieldModule, MatInputModule],
  templateUrl: './alert-form.component.html',
  styles: `
    form {
      display: grid;
      gap: 12px;
      justify-items: start;
    }
  `,
})
export class AlertFormComponent implements OnChanges {
  private readonly alertService = inject(AlertService);

  @Input({ required: true }) itemId!: number;
  @Input({ required: true }) pincode!: string;
  @Input({ required: true }) lowestPrice!: number | null;

  readonly form = new FormGroup({
    target: new FormControl<number | null>(null, [
      Validators.required,
      Validators.min(0.01),
      Validators.max(100_000),
    ]),
  });
  readonly alert = signal<PriceAlert | null>(null);
  readonly saving = signal(false);
  readonly error = signal('');

  ngOnChanges() {
    this.form.reset({ target: this.lowestPrice });
    this.loadAlert();
  }

  save() {
    if (this.form.invalid || this.saving()) {
      return;
    }
    this.run(this.alertService.save(this.itemId, this.pincode, this.form.value.target!));
  }

  remove(alert: PriceAlert) {
    this.run(this.alertService.delete(alert.id));
  }

  private run(request: ReturnType<AlertService['save']>) {
    this.saving.set(true);
    this.error.set('');
    request.subscribe({
      next: () => this.loadAlert(),
      error: (error) => this.showError(error),
    });
  }

  private loadAlert() {
    this.alertService.getAll().subscribe({
      next: (alerts) => {
        this.alert.set(alerts.find((a) => a.itemId === this.itemId && a.pincode === this.pincode) ?? null);
        this.saving.set(false);
      },
      error: (error) => this.showError(error),
    });
  }

  private showError(error: unknown) {
    this.error.set(getErrorMessage(error));
    this.saving.set(false);
  }
}
