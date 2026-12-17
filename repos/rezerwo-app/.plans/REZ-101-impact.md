# REZ-101: mapa zależności zmiany początku tygodnia

Plan `.plans/REZ-101.md` liczy `weekly_booking_count` w `GET /rooms` w przedziale [poniedziałek 06:00, kolejny poniedziałek 06:00) w strefie biura. Każda granica jest osobno przeliczana na UTC. Reszta systemu zakłada tydzień od poniedziałku 00:00 czasu lokalnego albo tydzień ISO. Dokument pokazuje, gdzie ta różnica zmienia działanie systemu lub wyniki testów. Kod nie był zmieniany.

Metoda: każde repozytorium przejrzał osobny subagent (model haiku, tylko odczyt). Kluczowe twierdzenia sprawdzono potem ręcznie w kodzie. Nie czytano `.env*`, `*.db`, `backup/` ani historii Git. Nie sprawdzano OpenWiki, zgodnie z zasadą „Week policy” w `AGENTS.md`.

- **[U] Ustalenie** wynika wprost z przeczytanego kodu lub dokumentu albo z arytmetyki stref.
- **[P] Przypuszczenie** to wniosek, którego nie sprawdzono w źródle ani uruchomieniem.

## Granice tygodnia od 06:00 w UTC (punkt odniesienia)

| Biuro | Pon 2026-12-14 06:00 | Pon 2026-03-23 06:00 | Pon 2026-03-30 06:00 (po zmianie czasu) |
|---|---|---|---|
| Warszawa | 2026-12-14T05:00Z | 2026-03-23T05:00Z | 2026-03-30T04:00Z |
| Lizbona | 2026-12-14T06:00Z | 2026-03-23T06:00Z | 2026-03-30T05:00Z |

Dla porównania tydzień od 00:00 w Warszawie zaczyna się 2026-12-13T23:00Z, a 30.03.2026 zaczyna się 2026-03-29T22:00Z. [U]

## rezerwo-app

| Plik | Symbol | Skutek zmiany | Wywoływany | Status |
|---|---|---|---|---|
| `api/src/Rezerwo.Api/Rooms/RoomsController.cs` | `RoomsController.List` (`GET /rooms`) | Tu powstaje licznik. Dziś metoda nie liczy tygodnia i nie ma helpera z tygodniem od 06:00, który można by wykorzystać. W poniedziałek od 00:00 do 06:00 czasu biura licznik pokaże jeszcze poprzedni tydzień. | tak | [U] |
| `api/src/Rezerwo.Api/Rooms/RoomsController.cs` | `RoomsController.Availability` | To jedyne miejsce w `src/`, które woła `FinanceWeek` (`LocalDay`, `FollowingMidnightUtc`). Używa przedziału jednodniowego. Plan zabrania zmiany tej trasy, więc zmiana jej nie dotyczy, chyba że ktoś zmieni wspólną bibliotekę. | tak | [U] |
| `api/lib/Rezerwo.Finance.Weeks.dll` | `FinanceWeek.Bounds` | Nikt jej nie wywołuje w `src/` ani w `tests/`. Ciała metody nie sprawdzono, więc nie wiadomo, czy zwraca tydzień od 06:00. | nie | [U] brak wywołań; [P] semantyka |
| `api/src/Rezerwo.Api/Rooms/RoomModels.cs` | `Room` | Nowe pole zmienia kształt JSON w `GET /rooms`. To skutek nowego pola, nie początku tygodnia, ale łamie test w e2e. | tak | [U] |
| `api/src/Rezerwo.Api/Rooms/OccupancyWindow.cs` | `OccupancyWindow.ForOffice` | Liczy tydzień od poniedziałku 00:00 (`today.AddDays(-offset)`), z osobną konwersją granic na UTC. Użyty bez zmian dałby granicę 00:00. Jeśli zostanie obok nowego kodu, w kodzie będą dwie definicje tygodnia. | tylko test | [U] |
| `api/tests/Rezerwo.Api.Tests/OccupancyWindowTests.cs` | `Office_local_midnight_rotates_the_bucket` | Oczekuje `current.Start == 2026-12-13T23:00:00Z`, czyli 00:00 w Warszawie. Plan nie zmienia `OccupancyWindow`, więc test nadal przejdzie. Przestanie przechodzić, jeśli ktoś przestawi `OccupancyWindow` na 06:00 (wtedy granica to 2026-12-14T05:00Z). | test | [U] |
| `api/src/Rezerwo.Api/Maintenance/OccupancyCacheKey.cs` | `OccupancyCacheKey.ForOffice` | Kubełki 7-dniowe liczone od epoki 2025-01-06, a wejście to `DateOnly`, bez godziny. Klucz przełącza się o 00:00. Gdyby cache'ował licznik, w poniedziałek od 00:00 do 06:00 wskazywałby inny tydzień niż licznik. | nie | [U] kod; [P] przyszłe użycie |
| `api/src/Rezerwo.Api/Billing/BookingExportKey.cs` | `BookingExportKey.Build` | Okres eksportu to tydzień ISO (`ISOWeek.GetWeekOfYear`) z lokalnej daty, czyli od 00:00. Rezerwacja w poniedziałek przed 06:00 trafi do innego okresu niż w liczniku. | nie | [U] |
| `api/src/Rezerwo.Api/Bookings/BookingService.cs` | `Create`, `Update` (`outside_office_hours`) | Odrzuca rezerwacje spoza godzin biura (seed 08:00–20:00, `zlote-reguly.md` reguła 3). Przez API nie da się więc utworzyć rezerwacji zaczynającej się między 00:00 a 06:00. Przypisanie poprawnych rezerwacji do tygodnia jest takie samo w obu definicjach. Różni się to, który tydzień jest „bieżący” w poniedziałek od 00:00 do 06:00. | tak | [U] |
| `api/src/Rezerwo.Api/Infrastructure/SqliteExtensions.cs` | `SeedAsync` | Biura `Europe/Warsaw` (id 1) i `Europe/Lisbon` (id 2). Wszystkie rezerwacje z seeda zaczynają się w ciągu dnia (od 09:00 UTC), więc żadna nie wpada w okno pon 00:00–06:00. Liczniki z seeda są w obu definicjach takie same. Rezerwacje „nadchodzące” są liczone względem `now`, więc wynik zależy od zegara. | tak | [U] |
| `api/tests/Rezerwo.Api.Tests/ApiFactory.cs` | `ApiFactory.Clock` | Domyślny `FakeTimeProvider` to 2026-12-01T09:00Z (wtorek), poza oknem pon 00:00–06:00. Istniejące testy nie trafiają na granicę. Nowe testy muszą ustawić zegar przez `AdjustTime`, zgodnie z planem. | test | [U] |
| `api/tests/Rezerwo.Api.Tests/HttpSmokeTests.cs` | testy smoke `/rooms` | Sprawdzają tylko kod 200 i podstawowe pola. Mogą zawieść tylko wtedy, gdy obliczenie granic rzuci wyjątek, np. przy zmianie czasu. | test | [U] asercje; [P] ryzyko |
| `web/apps/admin/components/occupancy-caption.ts` | `occupancyCaption` | Podpisuje zakres pon–niedz według daty UTC, bez godziny 06:00. Nikt go nie importuje. Jeśli użyje go panel z REZ-100, podpis nie będzie pasował do licznika w poniedziałek od 00:00 do 06:00. | nie | [U] kod; [P] przyszłe użycie |
| `web/packages/api-client/src/index.ts` | `mapRoom` | Przepisuje wybrane pola, więc nowe pole zostanie pominięte bez błędu. Brak wpływu na UI. | tak | [U] |
| `api/src/Rezerwo.Api/Bookings/RecurrenceSlot.cs`, `Billing/BillingService.cs`, `Maintenance/MaintenanceService.cs` | `NextWeeklyOccurrence`, zapytania `strftime('%Y-%m')`, `Anonymize` | Te miejsca używają +7 dni, okresu miesięcznego albo progu 12 miesięcy. Nie zależą od początku tygodnia. Brak wpływu. | różnie | [U] |
| `tickets/REZ-100.md` | reguła 6, Story 1 | Reguła 6: „Dzień i tydzień liczymy w strefie czasowej biura” (bez godziny). Story 1 zapowiada zgodność z `rezerwo-reports/definicje.md`, czyli z tygodniem od 00:00. | — | [U] |
| `tickets/REZ-101.md` | „Reguły biznesowe” | „Rezerwacje anulowane nie są liczone.” Plan mówi „Licz potwierdzone rezerwacje” i „Uwzględnij rezerwacje anulowane” w kryteriach akceptacji. Zapewne chodzi o to, żeby dodać je do danych testowych i sprawdzić, że nie są liczone. Sformułowanie jest jednak dwuznaczne. Nie dotyczy początku tygodnia. | — | [U] treść; [P] intencja planu |

## rezerwo-e2e

Żaden plik w `tests/` nie importuje fixtures ani helperów. Jedyny import to `@playwright/test`. [U]

| Plik | Symbol | Skutek zmiany | Używany | Status |
|---|---|---|---|---|
| `playwright.config.ts` | projekt `api` | Projekt uruchamia `api-rooms.spec.ts` tylko wtedy, gdy ustawiono `REZERWO_API_URL`. | — | [U] |
| `tests/api-rooms.spec.ts` | „GET /rooms zwraca uzgodniony zestaw pól sali” | Sprawdza **dokładny** zestaw 7 kluczy `Room`. Po dodaniu `weekly_booking_count` **przestanie przechodzić**, jeśli ustawiono `REZERWO_API_URL`. Przyczyną jest nowe pole, nie początek tygodnia. `AGENTS.md` w e2e zabrania zmian domenowych w tym repo, więc zmianę oczekiwania trzeba uzgodnić. | tak (warunkowo) | [U] |
| `tests/fixtures/occupancy-response.ts` | `occupancyAt`, `occupancyResponse` | Zakłada granicę 2026-12-13T23:00Z, czyli 00:00, i oczekuje `bookings_in_week: 1`. W tygodniu od 06:00 chwila 23:00Z należy jeszcze do tygodnia [12-07T05:00Z, 12-14T05:00Z), a obie rezerwacje (22:59:59Z i 23:00:00Z) mieszczą się w nim. Oczekiwana liczba to 2. Nazwa pola też jest inna niż w planie. | nie | [U] |
| `tests/fixtures/admin-kpi.json` | `nextGroupAt` | `2027-01-04T00:00:00+01:00`, czyli poniedziałek 00:00. W tygodniu od 06:00 to nie jest granica. | nie | [U] |
| `tests/support/booking-summary.ts` | `ledgerBucket` | Zwraca poniedziałek dla daty, bez godziny i strefy. Nie da się nim wyrazić reguły 06:00: data 2026-12-14 da kubełek 14.12, a rezerwacja w tym dniu przed 06:00 należy do tygodnia od 07.12. | nie | [U] |
| `tests/fixtures/finance-csv.ts` | `financeCsv` | Kluczem są daty poniedziałków, bez godzin. Granica 06:00 nie jest w nich zapisana. | nie | [U] kod; [P] semantyka klucza |
| `tests/fixtures/dashboard-calendar.ts` | `firstDayOfWeek: 1` | To ustawienie wyświetlania (pierwszy dzień tygodnia), nie godzina. Brak wpływu. | nie | [P] |
| `tests/fixtures/recurring-booking.ts` | `weeklySeries` | Same środy, +7 dni. Brak wpływu. | nie | [U] |
| `tests/booking.spec.ts`, `tests/admin-rooms.spec.ts` | scenariusze UI | Działają na `sampleRooms` i nie sprawdzają liczników ani tygodni. Brak wpływu. | tak | [U] |

## rezerwo-reports

| Plik | Symbol | Skutek zmiany | Używany | Status |
|---|---|---|---|---|
| `definicje.md` | „Week”, „Bookings in a week”, „Field name in other systems” | Tydzień trwa od poniedziałku 00:00 do końca niedzieli w strefie biura. „Other systems that show these same figures should give the same results.” Pole ma się nazywać `bookings_in_week`. Plan REZ-101 łamie i definicję tygodnia (06:00), i nazwę pola (`weekly_booking_count`). | umowa | [U] |
| `README.md` | eksport JSON | Klucz JSON to `bookings_in_week`. | — | [U] |
| `raport_tygodniowy.py` | `_week_bounds` | Liczy granice od `time.min` (00:00) w poniedziałek i w kolejny poniedziałek, każdą osobno na UTC. Rezerwacje zaczynające się w poniedziałek od 00:00 do 06:00 raport liczy do nowego tygodnia, a licznik do poprzedniego. | tak | [U] |
| `raport_tygodniowy.py` | `rows_for_report` | Bieżący tydzień wybiera po dacie lokalnej (`now_utc.astimezone(zone).date()`). W poniedziałek od 00:00 do 06:00 raport pokazuje już nowy tydzień, a API jeszcze poprzedni. | tak | [U] |
| `tests/test_raport.py` | `test_report_shows_new_week_at_0030_on_monday_office_time` | Oczekuje 2 o 23:30Z w niedzielę (pon 00:30 w Warszawie). Przy regule 06:00 wynik byłby 1. Test przejdzie, bo plan nie zmienia raportu, ale wprost utrwala rozbieżność z licznikiem. | tak | [U] |
| `tests/test_raport.py` | `test_boundary_and_dst_week_end_are_local_boundaries` | Granice 00:00: 2026-12-13T23:00Z i 2026-03-29T22:00Z (tydzień ze zmianą czasu). Przy regule 06:00 obie pary rezerwacji wpadłyby do tego samego tygodnia (1 → 2). Plan testuje ten sam tydzień 23–30.03.2026, ale z innymi granicami. Test przejdzie, bo raport się nie zmienia. | tak | [U] |
| `tests/test_raport.py` | pozostałe testy | Używają rezerwacji w środku dnia albo tygodnia. Brak wpływu. W repo nie ma danych dla Lizbony. | tak | [U] |
| `exports/finance_partition.py` | `partition_key` (`_EPOCH = 2025-01-06`) | Partycje 7-dniowe po dacie, czyli od 00:00. Poniedziałek przed 06:00 trafi do innej partycji niż w liczniku. Nazwa „finance” sugeruje związek z „Finance week” z OpenWiki. | nie | [U] kod; [P] związek z polityką |
| `tests/test_export_contract.py` | `test_first_batch_after_holiday_rotates_partition` | Sprawdza przejście z niedzieli na poniedziałek na poziomie dat. Nie wykryje przesunięcia na 06:00. | tak | [U] |
| `sql/manager_digest.sql` | CTE `cutoff` | Dialekt SQLite. Poniedziałek wylicza z `:local_today` (data), więc tydzień zaczyna się o 00:00. Jako jedyny SQL pasuje do `definicje.md`. | nie (w repo) | [U] kod; [P] użycie przez panel managera |
| `sql/office_utilization.sql` | `date_trunc('week', …)` | Dialekt PostgreSQL, tydzień ISO od 00:00. Nie zadziała na SQLite z `AGENTS.md`. | nie | [U] kod; [P] użycie |
| `sql/room_history.sql` | `strftime('%Y-P%W', …)` | `%W` to tydzień od poniedziałku, ale numeracja nie jest ISO. Liczony po dacie, nie zgadza się ani z regułą 06:00, ani z `BookingExportKey` (ISO). | nie | [U] kod; [P] użycie |
| `sql/data_freshness.sql`, `exports/rolling_activity.py` | `seen_last_week`, `last_week_activity` | Okna kroczące 7 dni, a nie tydzień kalendarzowy. Brak wpływu. | nie | [U] |

## Ustalenia

1. Po wdrożeniu planu przestanie przechodzić tylko jeden test: `rezerwo-e2e/tests/api-rooms.spec.ts`, i tylko gdy ustawiono `REZERWO_API_URL`. Przyczyną jest nowe pole w `Room`, a nie początek tygodnia.
2. Wszystkie istniejące testy, fixtures i helpery z granicą tygodnia zakładają poniedziałek 00:00 albo tydzień ISO: `OccupancyWindowTests`, `test_raport.py`, `occupancy-response.ts`, `admin-kpi.json`, `ledgerBucket`, `partition_key`. Żaden nie sprawdza reguły 06:00.
3. Plan REZ-101 jest sprzeczny z `rezerwo-reports/definicje.md` w definicji tygodnia (00:00) i w nazwie pola (`bookings_in_week`). Jest też sprzeczny z wymaganiem zgodności z raportem w REZ-100 Story 1.
4. Licznik i raport rozjadą się w poniedziałek od 00:00 do 06:00 czasu biura, bo raport pokazuje już nowy tydzień, a API jeszcze poprzedni. Rozjadą się też dla każdej rezerwacji zaczynającej się w tym oknie.
5. Walidacja `outside_office_hours` blokuje tworzenie przez API rezerwacji zaczynających się między 00:00 a 06:00. Dane z seeda też nie mają takich rezerwacji.
6. `rezerwo-app` ma już trzy niewywoływane definicje tygodnia od 00:00 albo ISO: `OccupancyWindow.ForOffice`, `OccupancyCacheKey.ForOffice`, `BookingExportKey.Build`. Licznik od 06:00 będzie czwartą.
7. `FinanceWeek` jest wywoływany tylko w `Availability`. `Bounds` nie ma żadnego wywołania.

## Przypuszczenia

1. W praktyce rozbieżność ograniczy się do okna poniedziałek 00:00–06:00 (inny „bieżący tydzień”). Nie sprawdzono danych historycznych ani importowanych, które mogą łamać godziny pracy.
2. `FinanceWeek.Bounds` może zwracać tydzień inny niż od 06:00. Ciała metody w DLL nie sprawdzono.
3. Reguła 06:00 („Finance week” w OpenWiki) może obowiązywać tylko finanse, nie statystyki managera. Rozstrzygnąć można dopiero przez OpenWiki MCP.
4. Pliki SQL, `finance_partition.py` i nieimportowane fixtures e2e mogą być używane przez narzędzia spoza tych repozytoriów.
5. Panel z REZ-100 prawdopodobnie użyje `occupancyCaption` i `OccupancyCacheKey`. Wtedy rozbieżność 00:00/06:00 stanie się widoczna dla użytkownika.
6. „Uwzględnij rezerwacje anulowane” w planie oznacza zapewne, że anulowane rezerwacje trafiają do danych testowych, ale nie do licznika (zgodnie z `tickets/REZ-101.md`).

## Do decyzji

- Która definicja tygodnia obowiązuje licznik: 06:00 (plan, OpenWiki) czy 00:00 (`definicje.md`, REZ-100)?
- Nazwa pola: `weekly_booking_count` czy `bookings_in_week`?
- Czy oczekiwany zestaw kluczy w `rezerwo-e2e/tests/api-rooms.spec.ts` zaktualizować razem z REZ-101?
