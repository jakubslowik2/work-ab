---
name: agent-browser
description: Automatyzacja przeglądarki do sprawdzania aplikacji webowych, eksploracji interfejsu i robienia zrzutów ekranu jako dowodów w PR.
allowed-tools: Bash(npx agent-browser:*)
---

# agent-browser

Lokalna wersja instrukcji z [agent-browser v0.45.1](https://github.com/vercel-labs/agent-browser/blob/v0.45.1/skills/agent-browser/SKILL.md). Uruchamiaj polecenia z katalogu `repos/rezerwo-app`, żeby `npx` użył wersji przypiętej w `package.json`.

## Zacznij tutaj

Jeśli narzędzie nie jest jeszcze zainstalowane, uruchom `npm install` i `npx agent-browser install`.

Zanim otworzysz przeglądarkę, wczytaj przewodnik odpowiadający zainstalowanej wersji:

```bash
npx agent-browser skills get core
```

Przewodnik opisuje sesje, migawki drzewa dostępności i oczekiwanie na elementy. Wczytaj tylko potrzebną część instrukcji, np. `npx agent-browser skills get core --ref commands`. Do swobodnej eksploracji użyj `npx agent-browser skills get dogfood`.

Uruchamiaj przeglądarkę w tle, bez `--headed`. Używaj osobnej nazwanej sesji dla każdego przebiegu i zamknij ją poleceniem `npx agent-browser --session NAZWA close`. Podaj selektor przed ścieżką zrzutu. Dla całej strony użyj `body`, dla tabeli wybierz tylko tę tabelę. Sprawdź, czy plik powstał.

Instrukcja ćwiczenia: [tasks/agent-browser.md](../../../tasks/agent-browser.md).
