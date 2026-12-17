# agent-browser | Pokaż wynik

Otwórz terminale w `repos/rezerwo-app`. Na Windows użyj PowerShell. Jeśli system blokuje `npm.ps1` lub `npx.ps1`, wpisz `npm.cmd` lub `npx.cmd` zamiast `npm` lub `npx`.

**Ćw. 2, terminal 1:** uruchom API na porcie 5078 z nową bazą demo. Nie usuwaj istniejącej bazy.

PowerShell:

```powershell
$db = Join-Path ([System.IO.Path]::GetTempPath()) "rezerwo-w3-$([guid]::NewGuid()).db"
dotnet run --project api/src/Rezerwo.Api -- "--ConnectionStrings:Default=Data Source=$db"
```

Bash:

```bash
db_dir="$(mktemp -d)"
dotnet run --project api/src/Rezerwo.Api -- "--ConnectionStrings:Default=Data Source=$db_dir/demo.db"
```

**Ćw. 2, terminal 2:** uruchom panel managera na porcie 3001.

PowerShell:

```powershell
$env:NEXT_PUBLIC_API_MODE = 'api'
$env:NEXT_PUBLIC_USER_ID = '7'
npm.cmd --prefix web run dev --workspace '@rezerwo/admin' -- -p 3001
```

Bash:

```bash
NEXT_PUBLIC_API_MODE=api NEXT_PUBLIC_USER_ID=7 npm --prefix web run dev --workspace @rezerwo/admin -- -p 3001
```

## REZ-206 | Panel managera

W `repos/rezerwo-app` na gałęzi `w3` uruchom `claude`. Wklej:

```text
Użyj agent-browser w nowej sesji. Otwórz http://localhost:3001 jako office manager (użytkownik ID 7) na świeżej bazie demo. Przeczytaj tickets/REZ-206.md. Wybierz Warszawę. Porównaj następny termin Wisły z tabelą rezerwacji. Oczekuję rezerwacji na jutro od 10:00 do 11:00 czasu Warszawy. Przełącz na Lizbonę. Sprawdź, czy każda sala pokazuje „brak”. Dla każdego biura zapisz zrzut tabeli „Sale biura” w .agent-browser-shots/ (warszawa.png i lizbona.png). Sprawdź, czy oba pliki powstały. Podaj kroki, wynik rzeczywisty, różnice i ścieżki zrzutów. Jeśli nie możesz wykonać kroku, podaj przyczynę. Nie zmieniaj kodu, rezerwacji ani PR-a.
```

Na GitHubie dopisz do opisu tego samego PR-a sekcję **Dowód z przeglądarki**. Podaj rolę, kroki, wynik oczekiwany i rzeczywisty. Samodzielnie przeciągnij oba obrazy do opisu. Sprawdź podgląd i zapisz opis.

## Ćw. 5 | Inne zadania z API

Uruchom API jak w ćw. 2. Użyj roli z lokalnej karty zadania. Dla panelu zmień w poleceniu `NEXT_PUBLIC_USER_ID` na `9`, jeśli potrzebujesz administratora zamiast managera. Dla widoku pracownika otwórz nowy terminal:

```powershell
$env:NEXT_PUBLIC_API_MODE = 'api'
$env:NEXT_PUBLIC_USER_ID = '1'
npm.cmd --prefix web run dev --workspace '@rezerwo/booking' -- -p 3000
```

```bash
NEXT_PUBLIC_API_MODE=api NEXT_PUBLIC_USER_ID=1 npm --prefix web run dev --workspace @rezerwo/booking -- -p 3000
```

## REZ-210 | Tytuły kart

Zatrzymaj API i panel z ćw. 2 (`Ctrl+C`). Do sprawdzenia tytułów nie potrzebujesz API. Otwórz dwa nowe terminale w `repos/rezerwo-app`. W PowerShell użyj `npm.cmd` i `npx.cmd` zamiast `npm` i `npx`. W każdym terminalu uruchom jeden widok:

```sh
npm --prefix web run dev --workspace '@rezerwo/booking' -- -p 3000
```

```sh
npm --prefix web run dev --workspace '@rezerwo/admin' -- -p 3001
```

W trzecim terminalu sprawdź tytuły przed zmianą i po niej. Jeśli port 3000 jest zajęty, użyj 3002 w poleceniach i podaj ten port Claude. Zrzut strony nie pokazuje tytułu karty.

```sh
npx agent-browser open http://localhost:3000
npx agent-browser get title
npx agent-browser open http://localhost:3001
npx agent-browser get title
npx agent-browser close
```

Po ćwiczeniu zatrzymaj serwery przez `Ctrl+C`.
