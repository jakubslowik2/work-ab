# Stryker JS | Czy test wykryje błędną datę?

1. Poproś Claude o ocenę [testów daty](../web/apps/booking/__tests__/date-utils.test.ts). Jaki błąd w [formatDate](../web/packages/date-utils/src/index.ts) może przejść niezauważony?
2. Z `repos/rezerwo-app` uruchom pomiar. Stryker tymczasowo zmienia kod. Jeśli testy nadal przechodzą, mutant przeżył.

W PowerShell użyj `npm.cmd` zamiast `npm`, jeśli system blokuje `npm.ps1`.

```sh
cd web
npm run stryker -- --mutate packages/date-utils/src/index.ts
```

3. Wybierz ocalałą mutację z raportu `reports/mutation/`, która zmienia wynik dla poprawnych danych. Dodaj asercję dla tego przypadku w `date-utils.test.ts`. Mutant równoważny daje ten sam obserwowalny wynik. Nie pisz testu tylko po to, żeby go zabić. Nie zmieniaj kodu aplikacji.
4. Uruchom `..\check.ps1 web` w PowerShell lub `../check.sh web` w Bash. Powtórz pomiar na tym samym pliku. Porównaj liczbę ocalałych. Pokaż, który błąd wykrywa nowy test.
5. Zapisz tylko test w commicie. Wróć do `repos/rezerwo-app` przez `cd ..`. Dopisz wyniki do opisu tego samego PR-a. Zapisz opis i wykonaj `git push`.
