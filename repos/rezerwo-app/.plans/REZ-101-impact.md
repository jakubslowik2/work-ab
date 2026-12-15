# REZ-101: Mapa zależności od początku tygodnia

Badana zmiana: tydzień zaczyna się w poniedziałek o 06:00 czasu lokalnego biura, a nie o 00:00.

Źródło reguły: OpenWiki, wiki `workshop`, strona `openwiki/week-policy.md`, sekcja `finance-week`.

Ścieżki są podane względem `repos/`. Kod nie został zmieniony.

## Wnioski

1. Samo REZ-101 nie zmienia wyniku żadnego istniejącego testu. Dodaje nowe obliczenie w `GET /rooms`, a żaden działający kod aplikacji nie liczy dziś tygodnia.
2. Jedyny działający kod z tygodniem od 00:00 to `raport_tygodniowy.py`. Po REZ-101 raport i API mogą pokazać różne liczby.
3. Pełne przeniesienie reguły 06:00 do istniejącego kodu zepsuje trzy testy: jeden w `rezerwo-app` i dwa w `rezerwo-reports`. Zmiana samych granic w raporcie zepsuje tylko jeden z tych dwóch. Drugi przejdzie, choć raport wybierze zły tydzień.
4. Kilka innych miejsc też liczy tydzień od północy, ale nic ich w tym repozytorium nie wywołuje.
5. Rooms CI nie wykryje żadnej z tych rozbieżności. Uruchamia tylko Vitest i Playwright, bez testów .NET i pytest.

## Ustalenia

### rezerwo-app

| Plik | Symbol | Skutek zmiany | Używany? |
|---|---|---|---|
| `rezerwo-app/api/src/Rezerwo.Api/Rooms/RoomsController.cs:14` | `RoomsController.List` | Tu powstanie licznik `bookings_in_week` z granicami o 06:00. Dziś metoda nie liczy tygodnia. | Tak, `GET /rooms` |
| `rezerwo-app/api/lib/Rezerwo.Finance.Weeks.dll` | `FinanceWeek.Bounds` | Zwraca już poniedziałek 06:00. Przyjmuje samą datę, więc dla poniedziałku przed 06:00 zwraca nowy tydzień zamiast trwającego. Plan opisuje potrzebne cofnięcie o dzień. | Jeszcze nie |
| `rezerwo-app/api/src/Rezerwo.Api/Rooms/OccupancyWindow.cs:5` | `OccupancyWindow.ForOffice` | Liczy tydzień od 00:00. Użycie go w `List` dałoby błędny tydzień w poniedziałek od 00:00 do 06:00. | Tylko w teście |
| `rezerwo-app/api/tests/Rezerwo.Api.Tests/OccupancyWindowTests.cs:10` | `Office_local_midnight_rotates_the_bucket` | Nie przejdzie, jeśli `ForOffice` dostanie regułę 06:00. Test wymaga zmiany tygodnia o północy. | Tak, `check.sh api` |
| `rezerwo-app/api/src/Rezerwo.Api/Maintenance/OccupancyCacheKey.cs:7` | `OccupancyCacheKey.ForOffice` | Klucz zmienia się w poniedziałek o 00:00. Parametr `DateOnly` nie zawiera godziny, więc metoda nie rozpozna granicy 06:00. | Nie |
| `rezerwo-app/api/src/Rezerwo.Api/Billing/BookingExportKey.cs:7` | `BookingExportKey.Build` | Używa tygodnia ISO od 00:00. Rezerwacja z poniedziałku przed 06:00 dostaje klucz nowego tygodnia, np. 2027-01-04 o 05:59 daje `2027/P01` zamiast `2026/P53`. | Nie |
| `rezerwo-app/web/apps/admin/components/occupancy-caption.ts:7` | `occupancyCaption` | Podpis obejmuje dni od poniedziałku do niedzieli i nie uwzględnia godziny. W poniedziałek przed 06:00 pokaże nowy tydzień, jeśli dostanie bieżącą datę. | Nie |

### rezerwo-e2e

| Plik | Symbol | Skutek zmiany | Używany? |
|---|---|---|---|
| `rezerwo-e2e/tests/api-rooms.spec.ts:3` | `GET /rooms zwraca uzgodniony zestaw pól sali` | Początek tygodnia nie wpływa na wynik. Test sprawdza pola, a nie liczby. Wysyła żądanie jako pracownik, więc przejdzie, jeśli API pominie `bookings_in_week`. Nie przejdzie, jeśli pole się pojawi, także jako `null`. | Tylko z `REZERWO_API_URL`, poza CI |
| `rezerwo-e2e/tests/fixtures/occupancy-response.ts:2` | `occupancyResponse` | Dane zakładają północ i licznik 1. Przy 06:00 obie rezerwacje należą do tego samego tygodnia, więc poprawny licznik to 2. Aby dane sprawdzały granicę 06:00, trzeba przesunąć `occupancyAt` i godziny rezerwacji. | Nie |
| `rezerwo-e2e/tests/fixtures/admin-kpi.json:7` | `nextGroupAt` | Zmiana grupy przypada na poniedziałek 2027-01-04 o 00:00. Jeśli grupy oznaczają tygodnie finansowe, powinna przypadać o 06:00. Plik tego nie określa. | Nie |
| `rezerwo-e2e/tests/support/booking-summary.ts:1` | `ledgerBucket` | Przypisuje datę do poniedziałku bez godziny. Nie rozpozna granicy 06:00. | Nie |

`admin-rooms.spec.ts` i `booking.spec.ts` nie sprawdzają tygodnia. Działają na danych przykładowych, bez API. Ich wyniki się nie zmienią.

### rezerwo-reports

| Plik | Symbol | Skutek zmiany | Używany? |
|---|---|---|---|
| `rezerwo-reports/raport_tygodniowy.py:20` | `_week_bounds` | Obie granice przypadają o 00:00 (`time.min`). To bezpośrednie źródło rozbieżności z API. | Tak |
| `rezerwo-reports/raport_tygodniowy.py:63` | `rows_for_report`, `local_day` | Wybiera tydzień na podstawie daty. Sama zmiana `_week_bounds` nie wystarczy: w poniedziałek przed 06:00 trzeba też cofnąć się do poprzedniego tygodnia. | Tak |
| `rezerwo-reports/definicje.md:5` | `Week`, `Bookings in a week` | Definiuje tydzień od 00:00 i wymaga tych samych wyników w innych systemach. Jest sprzeczna z OpenWiki. | Tak, jako definicja |
| `rezerwo-reports/README.md:16` | Opis domyślnej daty | Mówi, że bez `--tydzien` raport bierze dzisiejszą datę lokalną. Po zmianie będzie to nieścisłe w poniedziałek przed 06:00. | Tak, jako dokumentacja |
| `rezerwo-reports/tests/test_raport.py:43` | `test_report_shows_new_week_at_0030_on_monday_office_time` | Nie przejdzie po pełnym wdrożeniu 06:00: wynik o 00:30 to 1 zamiast 2. Jeśli zmieni się tylko `_week_bounds`, test przejdzie i nie wykryje brakującego cofnięcia. | Tak, `pytest` |
| `rezerwo-reports/tests/test_raport.py:65` | `test_boundary_and_dst_week_end_are_local_boundaries` | Nie przejdzie: wynik to 2 zamiast 1, w tygodniu zwykłym i w tygodniu ze zmianą czasu. | Tak, `pytest` |
| `rezerwo-reports/exports/finance_partition.py:7` | `partition_key` | Numer okresu zmienia się z datą poniedziałku. Parametr `date` nie zawiera godziny. | Tylko w teście |
| `rezerwo-reports/tests/test_export_contract.py:6` | `test_first_batch_after_holiday_rotates_partition` | Utrwala zmianę okresu z datą 2025-01-13. Wynik się nie zmieni, dopóki funkcja przyjmuje samą datę. | Tak, `pytest` |
| `rezerwo-reports/sql/manager_digest.sql:2` | `cutoff.date_from` | Sumuje dane dzienne od poniedziałku. Z sum dziennych nie da się wydzielić godzin 00:00-06:00. | Nie |
| `rezerwo-reports/sql/office_utilization.sql:3` | `period_start` | `date_trunc('week', ...)` zaczyna tydzień o 00:00. Rezerwacje z poniedziałku przed 06:00 trafią do nowego tygodnia. Zapytanie ma godzinę rozpoczęcia, więc da się je dostosować. | Nie |
| `rezerwo-reports/sql/room_history.sql:3` | `period` | `%W` numeruje tygodnie od poniedziałku na danych dziennych. Ograniczenie jest takie samo jak w `manager_digest.sql`. | Nie |

Tabel `room_occupancy_day`, `booking_fact` i `room_source` z tych zapytań SQL nie ma w migracjach `rezerwo-app`.

### Kiedy API i raport się różnią

- **W poniedziałek od 00:00 do 06:00 czasu lokalnego** API liczy jeszcze poprzedni tydzień, a raport bez `--tydzien` już nowy. Liczby mogą się różnić nawet przy zwykłych rezerwacjach.
- **Przy rezerwacji zaczynającej się w poniedziałek od 00:00 do 06:00** API i raport przypiszą ją do różnych tygodni. Przy obecnych godzinach biur (08:00-20:00) `BookingService.Create` i `Update` odrzucają taki początek. Może powstać tylko przez bezpośredni zapis do bazy lub po zmianie godzin biura.

Poza tymi przypadkami początek tygodnia nie powoduje różnicy.

### Czego testy nie sprawdzają

- Testy raportu nie obejmują godziny 06:00 ani Lizbony.
- `BookingExportKey`, `OccupancyCacheKey`, `occupancyCaption` i `ledgerBucket` nie mają testów. Ich zmiana lub pominięcie nie da czerwonego wyniku.

### Sprawdzone, bez wpływu

| Plik | Symbol | Powód |
|---|---|---|
| `rezerwo-app/api/src/Rezerwo.Api/Rooms/RoomsController.cs:47` | `Availability` | Liczy dobę od północy do północy. Używa `FinanceWeek`, ale nie `Bounds`. |
| `rezerwo-app/api/src/Rezerwo.Api/Billing/BillingService.cs:14` | `BillingMgr` | Rozlicza miesiące. |
| `rezerwo-app/api/src/Rezerwo.Api/Bookings/RecurrenceSlot.cs:5` | `NextWeeklyOccurrence` | Dodaje 7 dni do daty. |
| `rezerwo-app/api/src/Rezerwo.Api/Maintenance/AuditRetention.cs:5` | `Retention` | Okres 28 dni liczony od chwili `now`. |
| `rezerwo-e2e/tests/fixtures/recurring-booking.ts:1` | `weeklySeries` | Powtarza datę co 7 dni. |
| `rezerwo-e2e/tests/fixtures/dashboard-calendar.ts:3` | `firstDayOfWeek` | Pierwszym dniem nadal jest poniedziałek. |
| `rezerwo-e2e/tests/fixtures/finance-csv.ts:7` | `financeCsv` | `requestedDate` to czwartek, więc przy obu granicach należy do tygodnia od 2026-12-07. Liczb rezerwacji nie da się przeliczyć, bo brakuje godzin. |
| `rezerwo-reports/exports/rolling_activity.py:4` | `last_week_activity` | Ostatnie 7 dni od chwili `now`. |
| `rezerwo-reports/sql/data_freshness.sql:3` | `seen_last_week` | Ostatnie 7 dni od chwili `now`. |

## Przypuszczenia

Tych punktów nie da się potwierdzić na podstawie repozytorium.

- Nieużywane symbole i zapytania SQL mogą być wywoływane spoza tego repozytorium, np. przez zadania cykliczne lub hurtownię danych. Wtedy ich wyniki też różniłyby się od API.
- `OccupancyCacheKey` wygląda na przygotowany dla licznika rezerwacji. Użyty bez zmian, w poniedziałek przed 06:00 zapisałby licznik starego tygodnia pod kluczem nowego.
- `occupancyCaption` może trafić do panelu razem z licznikiem. Podpis i liczba mogłyby wtedy dotyczyć różnych tygodni.
- `occupancyResponse` i `admin-kpi.json` mogą być przygotowane dla przyszłych testów panelu. Użyte bez zmian, utrwaliłyby granicę o północy.
- Daty poniedziałków w `financeCsv` oraz grupy `P52` i `P53` w `admin-kpi.json` prawdopodobnie oznaczają tygodnie. Nie wiadomo, czy finansowe.
- Nie wiadomo, jak powstaje `room_occupancy_day`. Jeśli doba jest tam liczona od 06:00, `room_history.sql` już stosuje właściwą granicę.
- Złota reguła 10 mówi o cotygodniowej anonimizacji. W repozytorium nie ma jej harmonogramu, więc nie wiadomo, od kiedy liczy tydzień.
- Nie wiadomo, czy klucze `BookingExportKey` i `partition_key` mają stosować tydzień finansowy. OpenWiki tego nie rozstrzyga.

## Do decyzji poza REZ-101

1. Czy raport i `definicje.md` mają przejść na 06:00? REZ-100 wymaga później zgodności licznika z raportem.
2. Co oznacza `--tydzien` z datą poniedziałku po zmianie: tydzień zaczynający się tego dnia o 06:00 czy poprzedni?
3. Czy podpis tygodnia w panelu ma pokazywać zakres od poniedziałku do niedzieli, czy koniec w poniedziałek o 06:00?
4. Czy nieużywany kod z tygodniem od północy dostosować, czy usunąć?

## Jak to sprawdzono

- Przeczytano kod trzech projektów i wyszukano odwołania do symboli w plikach śledzonych przez Git. „Nie” w kolumnie „Używany?” oznacza brak odwołań w tych plikach.
- Wywołano `FinanceWeek.Bounds` dla Warszawy i Lizbony w programie tymczasowym poza repozytorium.
- Skutki dla danych z `OccupancyWindowTests`, `occupancyResponse` i dwóch testów raportu przeliczono w takim samym programie dla 00:00 i 06:00. Dla 00:00 wyniki zgadzają się z obecnymi oczekiwaniami.
- Trzy subagenty niezależnie przejrzały po jednym projekcie, bez wglądu w tę mapę. Nie było sprzecznych ustaleń. Ich uwagi dopisano po porównaniu z kodem.
- Nie uruchomiono zestawów testów .NET, Vitest, Playwright ani pytest. Na tym komputerze nie ma Pythona.
