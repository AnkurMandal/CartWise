import { Injectable, signal } from '@angular/core';
import { PINCODES } from './pincodes';

/** Remembers the chosen pincode, so every page shows prices for the same place. */
@Injectable({ providedIn: 'root' })
export class LocationService {
  readonly pincode = signal(PINCODES[0].code);
}
