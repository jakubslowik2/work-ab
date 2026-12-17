# W3 | Wznów od wybranego ćwiczenia

Zostań na swojej gałęzi `w3`. Zachowaj własne zmiany, commity i opis PR-a. Nie resetuj gałęzi i nie otwieraj drugiego PR-a. Użyj tylko tych kroków, których ci brakuje.

| Zaczynasz od | Uzupełnij, jeśli brakuje |
| --- | --- |
| **2. Pokaż zmianę** | Zmianę REZ-206, lokalny opis i szkic PR-a. |
| **3. Sprawdź testy** | Jak wyżej, a następnie własny dowód z przeglądarki. |
| **4. Kto musi sprawdzić PR?** | Jak wyżej, a następnie jeden wariant Strykera. Samo ćwiczenie 4 jest na papierze. |
| **5. Powtórz cały przebieg** | Jak wyżej. Wybierz inne, nieukończone zadanie REZ-201 do REZ-211. Dopisz wynik do tego samego PR-a. |

### REZ-206 i szkic PR-a

Jeśli brakuje całej zmiany REZ-206, sprawdź i nałóż [patch REZ-206](w3-01-rez-206.patch):

W PowerShell lub Bash wykonaj polecenia po kolei. Jeśli `git status` pokazuje zmiany lub `--check` zgłasza błąd, zatrzymaj się przed ostatnim poleceniem.

```sh
cd "$(git rev-parse --show-toplevel)"
git status --short
git apply --check backup/w3-01-rez-206.patch
git apply backup/w3-01-rez-206.patch
```

Jeśli masz już część zmiany lub `git apply --check` zwróci błąd, otwórz patch i przenieś ręcznie tylko brakujące fragmenty. Nie nadpisuj działającego rozwiązania. W `repos/rezerwo-app` uruchom `.\check.ps1 all` w PowerShell lub `./check.sh all` w Bash. Zapisz brakujące zmiany w commicie.

Jeśli nie masz jeszcze szkicu ani pliku `repos/rezerwo-app/pr-opis-REZ-206.md`, utwórz ten plik w edytorze. Wpisz, co zmienia się w tabeli „Sale biura”, wynik **twojego** sprawdzenia i czego nie sprawdzono. Nie zastępuj istniejącego pliku. Przeczytaj opis i skorzystaj z [publikacji](../README.md#publikacja) tylko wtedy, gdy nie masz jeszcze szkicu. Jeśli szkic już istnieje, wypchnij tylko ewentualne nowe commity na tę samą gałąź.

### Dowód z przeglądarki

Wykonaj [sprawdzenie REZ-206](../repos/rezerwo-app/tasks/agent-browser.md#rez-206--panel-managera). Porównaj Wisłę z tabelą rezerwacji i sprawdź, czy w Lizbonie każda sala pokazuje „brak”. Dodaj własny wynik i oba własne zrzuty do opisu tego samego szkicu na GitHubie.

[Warszawa](w3-02-warszawa.png) i [Lizbona](w3-02-lizbona.png) to zrzuty z próby na świeżej bazie, nie dowód z twojego uruchomienia. W Warszawie zrzut pokazuje Wisłę o 10:00–11:00 czasu biura; w Lizbonie wszystkie trzy sale pokazują „brak”. Dzień w Warszawie zależy od daty danych demo. Nie wklejaj tych zrzutów jako własnych.

### Stryker - .NET lub JS

Zacznij od [.NET](../repos/rezerwo-app/tasks/stryker-dotnet.md). Jeśli nie możesz uruchomić Strykera .NET, użyj [JS](../repos/rezerwo-app/tasks/stryker-js.md). Zrób pomiar **przed** zmianą testu. Jeśli brakuje ci testu, możesz użyć jednego z patchy poniżej. Patch JS korzysta z testów już uzupełnionych przez REZ-206. Jeśli rozwiązałeś REZ-206 inaczej, przenieś w razie potrzeby tylko import `formatDate` i test formatu daty do swojego pliku.

Dla JS zamień `dotnet` na `js` w obu poleceniach. Jeśli `--check` zgłosi błąd, nie wykonuj ostatniego polecenia.

```sh
cd "$(git rev-parse --show-toplevel)"
git apply --check backup/w3-03-stryker-dotnet.patch
git apply backup/w3-03-stryker-dotnet.patch
```

Powtórz pomiar na tym samym pliku. Przykład kontrolny: [test JS](w3-03-stryker-js.patch) po REZ-206 zmniejszył liczbę ocalałych mutantów z 6 do 4, wykrywając brak wyniku lub utratę długiej nazwy miesiąca. [Testy .NET](w3-03-stryker-dotnet.patch) sprawdzają wyposażenie sal oraz granicę początku dnia przy sprawdzaniu dostępności. Liczby z próby nie zastępują twojego pomiaru.

Zapisz w commicie tylko zmiany w testach z tego ćwiczenia. Dopisz własne wyniki w sekcji **Stryker** tego samego PR-a. Zapisz opis i wykonaj `git push`. To wynik ćwiczenia, nie dowód działania REZ-206.

### Ćwiczenia 4 i 5

W ćwiczeniu 4 zapisz decyzje na papierze. Porównaj je z [regułami](../.github/triage-rules.md) i etykietami Jev. Nie zmieniaj reguł w repozytorium i nie twórz commita.

Do [ćwiczenia 5](../README.md#5-powtórz-cały-przebieg) przejdź na tej samej gałęzi. Jeżeli po wykonaniu wybranego zadania brakuje `repos/rezerwo-app/pr-opis-REZ-<numer>.md`, utwórz ten plik. Zapisz zmianę, wynik sprawdzeń i czego nie sprawdzono. Dla REZ-210 podaj rzeczywiste tytuły obu kart. Dopisz sekcję do opisu na GitHubie. Zachowaj wcześniejszą treść i zrzuty. Zapisz opis i wykonaj `git push`.

## W2 | Pliki zapasowe

- **2. LSP:** [plan](02-plan.md) i [lista zmian](../repos/rezerwo-app/.plans/REZ-101-changes.md).
- **3. Fan-out:** [poprawiony plan](03-plan.md) i [lista zmian](03-zmiany.md).
- **4. Orkiestrator:** [plan](03-plan.md), [lista zmian](03-zmiany.md) i [mapa wpływu](04-wplyw.md).
- **5. CI Fixer:** użyj linku do swojego PR. Nie musisz kończyć API. Jeśli CI już przechodzi, dołącz do osoby, która nadal ma błędy.

W `repos/rezerwo-app` zapisz plan jako `.plans/REZ-101.md`, listę zmian jako `.plans/REZ-101-changes.md`, a mapę jako `REZ-101-impact.md`.
