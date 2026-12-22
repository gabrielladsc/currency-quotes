import { InjectionToken } from '@angular/core';
import { HttpTransportType, HubConnection, HubConnectionBuilder } from '@microsoft/signalr';
import { retryDelayMs } from './retry-delay';

/** The part of the SignalR connection that the application uses. */
export type QuotesHub = Pick<
  HubConnection,
  'start' | 'on' | 'onreconnecting' | 'onreconnected' | 'onclose'
>;

export const QUOTES_HUB = new InjectionToken<QuotesHub>('QUOTES_HUB', {
  providedIn: 'root',
  factory: () =>
    new HubConnectionBuilder()
      // WebSockets without negotiation, so that no sticky session is needed between API instances.
      .withUrl('/hubs/quotes', {
        transport: HttpTransportType.WebSockets,
        skipNegotiation: true,
      })
      .withAutomaticReconnect({
        nextRetryDelayInMilliseconds: (context) => retryDelayMs(context.previousRetryCount),
      })
      .build(),
});
