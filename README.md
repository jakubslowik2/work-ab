# W3 A | Od zadania do decyzji o PR-ze

Pracujesz samodzielnie. Masz 240 minut. **Jedna gałąź `w3`, jeden szkic PR-a przez cały warsztat.** Kontynuuj od wyniku poprzedniego ćwiczenia. Jeśli czegoś brakuje, uzupełnij tylko ten krok z [backup/](backup/README.md). Nie scalaj PR-a.

- [`backup/`](backup/README.md) - brakujące kroki.
- [`repos/rezerwo-app/`](repos/rezerwo-app) - aplikacja. Tu uruchamiaj polecenia warsztatu i Claude.
- [`tickets/`](repos/rezerwo-app/tickets) - lokalne opisy REZ-201 do REZ-211.
- [`.claude/workflows/`](repos/rezerwo-app/.claude/workflows) - workflow `/zadanie-do-pr`.

## Start

**Windows:** otwórz PowerShell w krótkiej ścieżce, np. `C:\dev`. Zainstaluj Git for Windows z Git Bash. Nie potrzebujesz WSL. **macOS/Linux:** użyj Bash.

Potrzebujesz GitHub CLI (`gh`), `jq`, Node.js 24 z npm, .NET SDK 10 i Claude Code z [Dynamic workflows](https://code.claude.com/docs/en/workflows). Na planie Pro włącz tę opcję w `/config`.

[Utwórz fork](https://github.com/jploskonka/work-a/fork) albo użyj forka z W2. Jeśli masz już fork `work-ab`, podaj `work-ab.git` zamiast `work-a.git` tylko w `git clone`. Pobierz stan warsztatu bez zmiany swojej gałęzi `main`:

Wykonaj raz w PowerShell lub Bash:

```sh
gh auth login
gh auth setup-git
git clone "https://github.com/$(gh api user --jq .login)/work-a.git" work-a-w3
cd work-a-w3
git fetch https://github.com/jploskonka/work-a.git main
git switch -c w3 FETCH_HEAD
cd repos/rezerwo-app
```

**Windows (PowerShell):**

```powershell
npm.cmd ci
npm.cmd --prefix web ci
npx.cmd agent-browser install
.\check.ps1 all
```

**macOS/Linux lub Git Bash:**

```bash
npm ci
npm --prefix web ci
npx agent-browser install
./check.sh all
```

Jeśli polityka firmy blokuje pliki `.ps1`, użyj Git Bash w tym samym katalogu. Nie zmieniaj polityki systemu. Jeśli Rollup zgłasza brak biblioteki DLL, poproś IT o [Visual C++ Redistributable](https://learn.microsoft.com/en-us/cpp/windows/latest-supported-vc-redist) dla architektury Node.js (`node -p process.arch`).

**Zanim uruchomisz `claude`, sprawdź oba wyniki:**

```sh
pwd
git branch --show-current
```

Ścieżka musi kończyć się na `repos/rezerwo-app` (Windows: `repos\rezerwo-app`), a gałąź to `w3`, nie `main`. W każdym terminalu użyj tego samego katalogu. Nie klonuj ponownie.

## 1. Otwórz szkic PR-a

Przeczytaj [REZ-206](https://github.com/jploskonka/work-a/issues/66). Uruchom `claude` w terminalu. Wpisz `/zadanie-do-pr REZ-206`. Sprawdź przebieg w `/workflows`. Zatwierdzaj tylko polecenia, które rozumiesz.

**Jeśli workflow się zatrzyma:** sprawdź `git status` i `git diff HEAD`. Dokończ zadanie z Claude lub skorzystaj z [backup/](backup/README.md). Powtórz testy z sekcji [Start](#start). Po sukcesie zapisz zmiany w commicie. W `pr-opis-REZ-206.md` opisz zmianę, wynik testów i to, czego nie sprawdzono. W ćw. 5 użyj numeru wybranego zadania w nazwie pliku.

### Publikacja

Sprawdź ostatni commit, wyniki testów i opis.

```sh
git status --short
git show HEAD
```

Otwórz `pr-opis-REZ-206.md` w edytorze.

Opublikuj szkic **tylko raz**. Zachowaj jego adres.

```sh
git push -u origin HEAD
gh pr create --draft --repo jploskonka/work-a --base main --head "$(gh api user --jq .login):$(git branch --show-current)" --title "W3: Rezerwo" --body-file pr-opis-REZ-206.md
```

Przeczytaj opis własnego PR-a jak recenzent. Zapisz, jakiego dowodu brakuje do zatwierdzenia zmiany.

## 2. Pokaż zmianę

[Sprawdź panel managera w agent-browser](repos/rezerwo-app/tasks/agent-browser.md). Dodaj wyniki dla Warszawy i Lizbony do opisu PR-a. Zatrzymaj serwery przed testami.

## 3. Sprawdź testy

1. Zacznij od [.NET](repos/rezerwo-app/tasks/stryker-dotnet.md). Jeśli Stryker nie działa, wybierz [JS](repos/rezerwo-app/tasks/stryker-js.md). Jeśli oba warianty są niedostępne, wskaż test wykrywający zmianę `a > b` na `a >= b`. Nie raportuj pomiaru, którego nie było.
2. Zmień tylko testy. Porównaj dwa pomiary na tym samym pliku. Mutant równoważny nie zmienia zachowania. Nie oznacza luki w testach.
3. Zapisz testy w commicie. Dopisz do opisu PR-a sekcję **Stryker**: plik, wynik przed i po, wykryty błąd. Zapisz opis, potem wykonaj `git push`. To push uruchamia triaż, nie sama edycja opisu.

## 4. Kto musi sprawdzić PR?

Oceń trzy zmiany ze slajdu bez podglądania etykiet. Dla każdej zapisz poziom ryzyka i liczbę recenzentów.

Dopiero teraz otwórz [A](https://github.com/jploskonka/work-a/pull/59), [B](https://github.com/jploskonka/work-a/pull/60) i [C](https://github.com/jploskonka/work-a/pull/57). Porównaj swoje decyzje z [regułami](.github/triage-rules.md) i etykietami Jev. Zmień jedną regułę na papierze. Czy zmienia ona ocenę twojego PR-a?

Po warsztacie: [jak zespół Claude Code dobiera review do ryzyka](https://claude.dev/blog/solving-code-review-at-anthropic/).

## 5. Powtórz cały przebieg

1. Kontynuuj od wyniku poprzedniego ćwiczenia albo uzupełnij brakujący krok z [backup/](backup/README.md). Zostań na `w3`. `git status --short` nie może pokazywać zmian.
2. Wybierz inne, nieukończone [zadanie z puli](https://github.com/jploskonka/work-a/issues). Przeczytaj jego [lokalną kartę](repos/rezerwo-app/tickets).
   - Szybki wariant: [REZ-210](https://github.com/jploskonka/work-a/issues/70). Uruchom [oba widoki bez API](repos/rezerwo-app/tasks/agent-browser.md#rez-210--tytuły-kart). W Claude wpisz `/zadanie-do-pr REZ-210 pelny`.
   - Inne zadanie: podstaw jego numer w poleceniu. Jeśli potrzebujesz [widoków z API](repos/rezerwo-app/tasks/agent-browser.md#ćw-5--inne-zadania-z-api), użyj danych i roli z lokalnej karty. Sprawdź kryteria zadania.
3. Sprawdź `git show HEAD` i `pr-opis-REZ-<numer>.md`. Na GitHubie **dopisz** treść pliku i własne dowody na końcu opisu tego samego PR-a. Zachowaj poprzednie wyniki i zrzuty.
4. Zapisz opis. Dopiero teraz wykonaj `git push`.
5. Sprawdź **Checks**, `triage:*` i `review:*` dla całego PR-a. Czy decyzja Jev się zmieniła? Jeśli CI czeka na zgodę, zgłoś to prowadzącemu. Nie włączaj Actions na forku.

Opcjonalnie powtórz przebieg poza warsztatem, w osobnym repozytorium, do którego masz uprawnienia. Nie używaj wewnętrznych danych. Nie dodawaj tego wyniku do warsztatowego PR-a.
