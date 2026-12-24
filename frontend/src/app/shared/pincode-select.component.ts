import { Component, EventEmitter, Output, inject } from '@angular/core';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatSelectModule } from '@angular/material/select';
import { LocationService } from '../core/location.service';
import { PINCODES } from '../core/pincodes';

/** The location dropdown. It changes the location for the whole app. */
@Component({
  selector: 'app-pincode-select',
  standalone: true,
  imports: [MatFormFieldModule, MatSelectModule],
  template: `
    <mat-form-field appearance="outline" subscriptSizing="dynamic">
      <mat-label>Location</mat-label>
      <mat-select [value]="location.pincode()" (selectionChange)="change($event.value)">
        @for (pincode of pincodes; track pincode.code) {
          <mat-option [value]="pincode.code">{{ pincode.city }} {{ pincode.code }}</mat-option>
        }
      </mat-select>
    </mat-form-field>
  `,
  styles: `
    mat-form-field {
      width: 100%;
    }
  `,
})
export class PincodeSelectComponent {
  readonly location = inject(LocationService);
  readonly pincodes = PINCODES;

  @Output() readonly changed = new EventEmitter<void>();

  change(pincode: string) {
    this.location.pincode.set(pincode);
    this.changed.emit();
  }
}
