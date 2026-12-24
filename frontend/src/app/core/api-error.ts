import { HttpErrorResponse } from '@angular/common/http';

/** Turns an API error into one sentence that can be shown to the user. */
export function getErrorMessage(error: unknown): string {
  if (!(error instanceof HttpErrorResponse)) {
    return 'Something went wrong. Please try again.';
  }

  if (error.status === 0) {
    return 'Cannot reach the server. Check that the API is running, then try again.';
  }

  // Validation errors look like { errors: { Email: ['...'] } }. Other errors only have a title.
  const validationMessages = Object.values(error.error?.errors ?? {}).flat() as string[];
  return validationMessages[0] ?? error.error?.title ?? 'Something went wrong. Please try again.';
}
