import { Location } from '@angular/common';

export function takeOneTimeToken(token: string | undefined, location: Location): string | null {
  location.replaceState(location.path().split('?')[0]);
  return token && token.length <= 128 ? token : null;
}
