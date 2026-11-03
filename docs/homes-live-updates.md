# Homes — live updates V1

## Cel i zasada działania

Backend udostępnia wersjonowane invalidacje SignalR dla zasobów modułu Homes.
Nie są to modele domenowe ani częściowe odpowiedzi REST: komunikat oznacza, że klient
powinien odświeżyć wskazany zasób przez istniejące API REST. REST pozostaje źródłem prawdy.

Backend publikuje invalidacje dopiero po udanym zapisie do bazy. Dostawa SignalR jest
best-effort: nie ma replayu, outboxa ani gwarancji kolejności między połączeniami.

## Co zostało wdrożone w backendzie

- Kontrakt `HomesLiveEventNames` oraz wewnętrzne eventy MassTransit z `eventId`,
  czasem zdarzenia, rodzajem zmiany i odbiorcami.
- Konsument MassTransit oraz serwis SignalR z logowaniem, metrykami i aktywnościami
  OpenTelemetry, zgodne ze wzorcem używanym przez Data Sources.
- Publikacja po zapisie dla:
  - tworzenia i usuwania Home;
  - zmiany nazwy, ikony lub lokalizacji Home;
  - tworzenia, zmiany i usuwania Room;
  - tworzenia, akceptacji i wygaśnięcia zaproszenia do Home;
  - dodania, usunięcia i opuszczenia sharingu;
  - przypięcia i odpięcia Data Source od Home.
- Obsługa grupy aktywnego Home: `Initialize(homeId)` dodaje połączenie do
  `senswave-homes-{homeId}` oraz odłącza je od grup poprzedniego Home.
- Po utracie dostępu lub usunięciu Home backend usuwa wszystkie subskrypcje Home dla
  dotkniętych połączeń i nadal wysyła istniejący komunikat `homeAccessRevoked`.
- `HomeDataSourceTopologyChangedEvent` zawiera teraz `eventId`, `occurredAtUtc` i typ
  zmiany. Nadal aktualizuje grupy Data Source i istniejącą invalidację Devices, a dodatkowo
  emituje `homeDataSourceUpdate`.

## Połączenie SignalR

- Hub: `signalr/liveupdates/live`
- Autoryzacja: token Bearer, tak jak dla pozostałych połączeń Live Updates.
- Metoda inicjalizacji: `Initialize(homeId: string)`.
- Metody wywoływane przez serwer:
  - `Initialized()` — aktywny Home został poprawnie zasubskrybowany;
  - `FailedToInitialize(reason: string)` — niepoprawne ID, brak dostępu lub błąd pobrania
    konfiguracji;
  - `Update(updateType: string, data: object)` — wszystkie invalidacje.

Każde uwierzytelnione połączenie jest w prywatnej grupie użytkownika przez całe życie
połączenia. Nie wymaga więc `Initialize`, aby dostać listę Homes, sharing lub zaproszenie.
Tylko aktualizacje zawartości aktywnego Home wymagają wcześniejszego `Initialize`.

## Kontrakt `Update`

Wszystkie pola JSON mają camelCase. `change` może być wyłącznie `Created`, `Updated` albo
`Deleted`. Czasy są UTC w standardzie JSON/.NET.

| `updateType` | Payload | Kiedy jest emitowany | Odbiorcy |
| --- | --- | --- | --- |
| `homesTopologyUpdate` | `eventId`, `homeId`, `change`, `occurredAtUtc` | Home utworzony/usunięty; użytkownik dostał/stracił Home po zaakceptowaniu, usunięciu lub opuszczeniu sharingu | tylko użytkownicy, których lista Homes się zmienia |
| `homeMetadataUpdate` | `eventId`, `homeId`, `occurredAtUtc` | zmiana nazwy, ikony lub lokalizacji | połączenia aktywne na tym Home |
| `homeRoomsUpdate` | `eventId`, `homeId`, `roomId`, `change`, `occurredAtUtc` | utworzenie, zmiana lub usunięcie Room | połączenia aktywne na tym Home |
| `homeSharingsUpdate` | `eventId`, `homeId`, `sharingId`, `change`, `occurredAtUtc` | utworzenie lub usunięcie sharingu | właściciel oraz użytkownik, którego dotyczy sharing |
| `homeSharingInvitationsUpdate` | `eventId`, `homeId`, `invitationId`, `change`, `occurredAtUtc` | utworzenie, akceptacja albo wygaśnięcie zaproszenia | właściciel oraz zaproszony użytkownik |
| `homeDataSourceUpdate` | `eventId`, `homeId`, `dataSourceId` (`null` możliwe), `change`, `occurredAtUtc` | przypięcie lub odpięcie Data Source | połączenia aktywne na tym Home |

Payloady celowo **nie** zawierają e-maili, haseł zaproszeń, uprawnień, modeli domenowych,
identyfikatorów odbiorców ani nazw grup.

## Zakres odświeżania po stronie frontu

| Event | Zalecana invalidacja / refetch |
| --- | --- |
| `homesTopologyUpdate` | lista Homes bieżącego użytkownika; gdy `Deleted` dotyczy aktywnego Home, wyjście z jego widoku |
| `homeMetadataUpdate` | szczegóły aktywnego Home oraz ewentualny nagłówek/nazwa Home w cache |
| `homeRoomsUpdate` | lista Rooms i szczegóły Room o `roomId`, jeśli są w cache |
| `homeSharingsUpdate` | lista sharingów Home, widok zarządzania dostępem i lista Homes użytkownika, jeśli to konieczne |
| `homeSharingInvitationsUpdate` | widok zaproszeń użytkownika oraz widok zaproszeń właściciela, jeśli frontend go udostępnia |
| `homeDataSourceUpdate` | szczegóły Home, konfiguracja Data Source w Home oraz dane zależne od aktywnego Data Source |

Nie należy nadpisywać cache payloadem eventu: może on być opóźniony, zdublowany albo starszy
od aktualnego stanu REST.

## Wymagania implementacyjne dla frontendu

1. Po zestawieniu połączenia zarejestrować jeden handler `Update(updateType, data)` i rozdzielić
   go po `updateType`.
2. Po otwarciu widoku Home oraz po każdej zmianie aktywnego Home wywołać
   `connection.invoke("Initialize", homeId)` i czekać na `Initialized` przed uznaniem
   subskrypcji za gotową.
3. Po reconnect pobrać ponownie krytyczny stan REST (co najmniej lista Homes i aktywny Home),
   następnie jeszcze raz wywołać `Initialize(activeHomeId)`. Automatyczny reconnect SignalR nie
   przywraca serwerowej migawki subskrypcji Home.
4. Deduplikować komunikaty po `eventId`. Wystarczy przechowywać ograniczony czasowo zbiór
   ostatnio przetworzonych identyfikatorów; nie trzeba utrwalać go na dysku.
5. Traktować `homeAccessRevoked` jako natychmiastowe odebranie dostępu: unieważnić cache tego
   Home, zatrzymać widok zależny od niego i przekierować użytkownika do listy Homes. Nie próbować
   ponawiać `Initialize` dla tego samego Home bez ponownego nadania dostępu.
6. Obsłużyć `FailedToInitialize`: zachować aktualny stan UI tylko wtedy, gdy nadal ma sens,
   a w przeciwnym razie wrócić do listy Homes i pokazać bezpieczny komunikat o braku dostępu.
7. Zakładać, że event może nadejść przed zakończeniem lokalnej mutacji HTTP. Po sukcesie mutacji
   nadal aktualizować UI normalną ścieżką REST; event służy również dla innych kart i urządzeń.

### Przykładowe typy TypeScript

```ts
type HomeChange = "Created" | "Updated" | "Deleted";

type HomeTopologyUpdate = {
  eventId: string;
  homeId: string;
  change: HomeChange;
  occurredAtUtc: string;
};

type HomeRoomsUpdate = HomeTopologyUpdate & { roomId: string };
type HomeSharingsUpdate = HomeTopologyUpdate & { sharingId: string };
type HomeInvitationUpdate = HomeTopologyUpdate & { invitationId: string };
type HomeDataSourceUpdate = HomeTopologyUpdate & { dataSourceId: string | null };
```

## Ograniczenia V1

- Brak transactional outboxa, replayu eventów i SignalR backplane'u.
- Subskrypcje aktywnego Home są lokalne dla instancji API; skalowanie horyzontalne będzie wymagało
  backplane'u oraz rozproszonej strategii subskrypcji.
- Klient musi być odporny na utracone, powtórzone i nieuporządkowane invalidacje.
