# REZ-101: Lista zmian w plikach

Ścieżki są podane względem katalogu głównego klonu warsztatowego.

## Zmień `repos/rezerwo-app/api/src/Rezerwo.Api/Rooms/RoomsController.cs`

Wstrzyknij `TimeProvider` do `RoomsController`. Pobierz strefę czasową biura przez projekcję `RoomRow`. Wyznacz datę lokalną (`DateOnly`) przez `FinanceWeek.LocalDay(now, zone)` i przekaż ją do `FinanceWeek.Bounds(day, zone)`. W poniedziałek przed 06:00 czasu lokalnego użyj poprzedniego dnia. `Bounds` zwraca granice w czasie lokalnym biura, więc przelicz je na UTC przez `TimeZoneInfo.ConvertTimeToUtc`, zanim porównasz je z `starts_at_utc`. Przekaż granice do zapytania jako parametry `DateTime`.

Ustal dostęp do licznika na podstawie `User`: rola `admin` widzi wszystkie sale, a rola `office_manager` tylko sale z biura w claimie `office_id`. Dla pozostałych przypadków ustaw `bookings_in_week` na `null`. Nie dodawaj `[Authorize]` do `List`, bo trasa pozostaje publiczna. Zaktualizuj istniejący typ odpowiedzi `Room` zwracany przez `List`.

## Zmień `repos/rezerwo-app/api/src/Rezerwo.Api/Rooms/RoomModels.cs`

Dodaj do `Room` pole `int? bookings_in_week` z `[property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]`. Ustaw ten warunek tylko na nowym polu, bo `equipment: null` musi zostać w odpowiedzi. Nie zmieniaj typów używanych przez pozostałe trasy.

## Dodaj `repos/rezerwo-app/api/tests/Rezerwo.Api.Tests/WeeklyRoomCountTests.cs`

Użyj stałego zegara dla Warszawy i Lizbony. Usuń rezerwacje startowe i wstaw własne przez SQL z parametrami `DateTime`. Sprawdź:

- obie granice tygodnia, poniedziałek przed 06:00 i tydzień ze zmianą czasu,
- rezerwacje nachodzące na początek tygodnia, anulowane rezerwacje i liczniki zerowe,
- oba filtry sal,
- dostęp administratora, managerów obu biur, pracownika i osoby bez nagłówka `X-User-Id`,
- brak pola w JSON, a nie `null`, gdy pytający nie ma dostępu.

## Bez zmian

- `repos/rezerwo-e2e/tests/api-rooms.spec.ts`: wysyła żądanie jako pracownik, więc zestaw pól się nie zmienia. Uruchom go lokalnie z `REZERWO_API_URL`.
- `repos/rezerwo-reports/`: różnica w definicji tygodnia wymaga osobnego zadania.
