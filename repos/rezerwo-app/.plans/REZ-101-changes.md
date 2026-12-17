# REZ-101: Zatwierdzona lista zmian

1. `RoomsController.cs`, metoda `List`. Pobierz strefę czasową biura razem z danymi sal. Oblicz granice raz dla każdego wybranego biura. Nie traktuj `FinanceWeek.LocalDay` jako `DateTime` w UTC. Metoda zwraca `DateOnly`. Nie używaj `FollowingMidnightUtc` jako końca tygodnia. Przelicz poniedziałek 06:00 i kolejny poniedziałek 06:00 na UTC osobno. Zgrupuj liczby potwierdzonych rezerwacji według sali. W SQLite porównuj chwile odpowiadające zapisanym datom, nie ich zapis tekstowy. Ustaw `weekly_booking_count` tylko w `Room` zwracanym przez `List`.
2. `RoomModels.cs`. Dodaj licznik tylko do odpowiedzi z publicznej listy sal. Nie zmieniaj `RoomRequest`. Nie zmieniaj kształtu odpowiedzi `Availability`.
3. `BookingWeek.cs`. Wyznacz początek i koniec tygodnia lokalnie, potem przelicz każdą granicę na UTC.
4. `RoomsWeeklyBookingCountTests.cs`. Sprawdź kryteria akceptacji z planu, w tym osobne przeliczenie obu granic na UTC, różne formaty zapisanych dat i brak pola poza `GET /rooms`.
5. Uzupełnij test kontraktu `GET /rooms` i odwzoruj `weekly_booking_count` jako `weeklyBookingCount` w kliencie webowym.

Nie zmieniaj innych zachowań API.
