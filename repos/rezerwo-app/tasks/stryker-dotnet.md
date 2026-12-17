# Stryker .NET | Czy test wykryje błąd na liście sal?

**Windows na ARM:** sprawdź `dotnet --info`. Jeśli Stryker nie znajduje hosta `X64`, wybierz zainstalowany SDK .NET 10 x64 lub przejdź do [wariantu JS](stryker-js.md).

1. Poproś Claude o ocenę [testów sal](../api/tests/Rezerwo.Api.Tests/RoomsWeeklyBookingCountTests.cs). Jaki błąd w [RoomsController](../api/src/Rezerwo.Api/Rooms/RoomsController.cs) może przejść niezauważony?
2. Z `repos/rezerwo-app` uruchom pomiar. Stryker tymczasowo zmienia kod. Jeśli testy nadal przechodzą, mutant przeżył.

```sh
cd api/tests/Rezerwo.Api.Tests
dotnet tool restore
dotnet stryker --mutate "Rooms/RoomsController.cs"
```

3. Wybierz ocalałą mutację z raportu `StrykerOutput/`, która zmienia odpowiedź API dla poprawnego przypadku. Dodaj test tego przypadku w `RoomsWeeklyBookingCountTests.cs`. Mutant równoważny nie zmienia obserwowalnego zachowania. Nie pisz testu tylko po to, żeby go zabić. Nie zmieniaj kodu aplikacji.
4. Wykonaj `dotnet test` i powtórz pomiar na tym samym pliku. Zapisz liczbę ocalałych przed i po. Pokaż, który błąd wykrywa nowy test.
5. Zapisz tylko test w commicie. Wróć do `repos/rezerwo-app` przez `cd ../../..`. Dopisz wyniki do opisu tego samego PR-a. Zapisz opis i wykonaj `git push`.
