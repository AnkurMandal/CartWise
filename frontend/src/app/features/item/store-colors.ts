// These four stay distinguishable for people with colour blindness.
const COLORS = ['#257de0', '#f47230', '#00b894', '#f2a600'];

/** A store always has the same colour, even when another store is missing from the chart. */
export function getStoreColor(storeId: number) {
  return COLORS[(storeId - 1) % COLORS.length];
}
