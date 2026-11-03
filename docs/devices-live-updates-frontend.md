# Devices live updates — wymagania po stronie frontendu

## Cel

Backend publikuje przez SignalR **invalidacje cache**, a nie aktualny stan Device. Po odebraniu komunikatu frontend ma odświeżyć właściwy zasób przez REST. Nie należy scalać payloadu SignalR bezpośrednio z danymi w cache.

Hub pozostaje dostępny pod `signalr/liveupdates/live` i wywołuje metodę:

```ts
connection.on("Update", (updateType: string, data: unknown) => { /* ... */ });
```

## Kontrakt do obsłużenia

Wszystkie pola JSON są w `camelCase`.

| `updateType` | Payload | Reakcja frontendu |
| --- | --- | --- |
| `devicesTopologyUpdate` | `{ eventId, homeId, deviceId, change, occurredAtUtc }` | Odśwież listy Devices dla `homeId` oraz widoki zależne od topologii Home/Room. |
| `deviceMetadataUpdate` | `{ eventId, deviceId, occurredAtUtc }` | Odśwież szczegół Device i wszystkie cache’e list zawierające jego dane. |
| `deviceOperationsConfigurationUpdate` | `{ eventId, deviceId, operationId?, change, occurredAtUtc }` | Odśwież listę oraz szczegół Operations dla Device; odśwież Device, gdy UI pokazuje tile/presence zależne od Operation. |
| `deviceWidgetsConfigurationUpdate` | `{ eventId, deviceId, widgetId?, change, occurredAtUtc }` | Odśwież listę Widgets oraz dashboardy/renderowane widgety Device. |
| `deviceDashboardsConfigurationUpdate` | `{ eventId, deviceId, dashboardId?, change, occurredAtUtc }` | Odśwież listę i szczegół Dashboard; odśwież Widgets, jeśli dashboard pokazuje ich układ. |
| `devicePermissionsUpdate` | `{ eventId, deviceId, occurredAtUtc }` | Odśwież Device oraz dane uprawnień/sharingów; UI musi ponownie obliczyć dostępność akcji, np. `canManage`. |

`change` ma wartość `Created`, `Updated` albo `Deleted`. Jest informacją pomocniczą, np. do usunięcia szczegółowego cache’u usuniętego zasobu; nie zastępuje refetchu.

Pola routingu (`userId`, `actorUserId`, grupy SignalR, listy odbiorców i identyfikatory połączeń) **nie występują** w payloadzie i frontend nie powinien od nich zależeć.

## Endpointy do odświeżania

Należy zachować obecne klucze cache i invalidować wszystkie ich warianty (paginacja, `homeId`, `roomId`, filtry). W szczególności:

- listy/szczegóły Devices: `GET /api/v2/devices/display`, `GET /api/v2/devices/{deviceId}`;
- Operations: `GET /api/v1/devices/operations/display`, opcjonalnie `GET /api/v1/devices/operations/{operationId}`;
- Widgets: listy i szczegóły Widgets używane przez Device;
- Dashboards: listy i szczegóły Dashboardów używane przez Device;
- permissions: `GET /api/v1/devices/sharings` oraz szczegół Device.

Gdy event dotyczy usuniętego zasobu, można od razu usunąć jego szczegółowy wpis cache, ale lista nadal musi zostać pobrana ponownie przez REST.

## Deduplikacja i kolejność

`eventId` jest stabilny dla jednej invalidacji. Frontend powinien przechowywać ograniczony zbiór ostatnio obsłużonych identyfikatorów (np. LRU/TTL) i ignorować duplikat.

```ts
if (seenEventIds.has(data.eventId)) return;
rememberEventId(data.eventId);
await invalidateForDeviceUpdate(updateType, data);
```

Nie należy zakładać gwarantowanej kolejności ani dostawy. `occurredAtUtc` służy do diagnostyki i ewentualnego uporządkowania UX, nie do zastąpienia danych REST.

## Inicjalizacja i reconnect

Po połączeniu oraz po każdym reconnect:

1. Ustal aktualnie wybrany `homeId`.
2. Wywołaj `Initialize(homeId)` na hubie.
3. Po udanej inicjalizacji odśwież podstawowy stan aktualnego Home: listę Devices i dane potrzebne dla bieżącego widoku.

Nie ma replayu pominiętych eventów. Refetch po reconnect jest obowiązkowy.

Przy zmianie aktywnego Home należy ponownie wywołać `Initialize(newHomeId)`; backend aktualizuje wtedy subskrypcję połączenia na właściwe grupy Devices.

## Eventy, których nie należy zmieniać

Poniższe eventy runtime mają dotychczasowe znaczenie i nie są częścią invalidacji konfiguracji:

- `deviceTileActionUpdate`
- `devicePresenceUpdate`
- `widgetsActionUpdate`
- `homeAccessRevoked`

Ich obecna obsługa powinna pozostać bez zmian.

## Zalecana kolejność implementacji

1. Dodać typy TypeScript dla sześciu nowych payloadów oraz type guardy dla `Update`.
2. Dodać centralne mapowanie `updateType` → invalidacja kluczy React Query/SWR.
3. Dodać deduplikację po `eventId`.
4. Dodać obsługę `onreconnected`: `Initialize(activeHomeId)` i refetch.
5. Dodać testy integracji frontendu dla każdego `updateType`, duplikatu `eventId` i reconnectu.
