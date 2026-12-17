# Reguły triażu PR - ćwiczenie 4

W ćwiczeniu 4 zaproponuj zmianę jednej reguły. Oceń PR przed zmianą i po niej. Nie musisz edytować pliku. Automat czyta reguły z `main`.

| Poziom | Kiedy stosować | Co jest wymagane przed merge |
| --- | --- | --- |
| Niskie `triage:low` | Tekst, dokumentacja lub zmiana za flagą. | Zielone CI i review AI. Jeśli zmienia się UI, dołącz zrzut ekranu. |
| Średnie `triage:medium` | Zwykła zmiana zachowania w jednym obszarze. | Review 1 osoby, test zmienionego zachowania oraz scenariusz, który przechodzi w agent-browser. |
| Wysokie `triage:high` | Dostęp, rozliczenia, CI lub zmiana obejmująca kilka modułów. | Review 2 osób, Stryker na zmienionym pliku i scenariusz błędu sprawdzony w przeglądarce. |

Jeśli PR łączy zmiany o różnych poziomach ryzyka, wybierz najwyższy poziom. Zmiana i jej testy nie stanowią kilku modułów.

## Jak czytać wynik

1. Jev ocenia, czy PR wymaga człowieka. Od 50% obowiązuje `review:human`.
2. Jev osobno wybiera poziom ryzyka. Wymagania z tabeli mają pierwszeństwo. Przy średnim i wysokim ryzyku zawsze potrzebujesz człowieka.
3. `review:ai` nie oznacza zatwierdzenia. Jeśli Jev nie odpowie, automat wymaga dwóch osób i oznacza PR jako `triage:high`.

Źródło inspiracji: [Solving code review at Anthropic](https://claude.dev/blog/solving-code-review-at-anthropic).
