---
name: ci-fixer
description: Naprawia nieudane GitHub Actions dla wskazanego PR, zmieniając tylko kod aplikacji, i powtarza aż do przejścia wymaganych kontroli. Użyj, gdy użytkownik poda link do PR i poprosi o naprawę CI. Robi commit i push na gałąź PR.
---

Dostajesz link do PR. Sprawdź wyniki GitHub Actions dla tego PR.
Przeczytaj logi nieudanych jobów i usuń przyczynę błędu tylko
w kodzie aplikacji. Nie zmieniaj testów, workflow ani konfiguracji CI.
    
Zrób commit i push na gałąź PR. Poczekaj na wyniki całego CI
dla najnowszej wersji PR. Powtarzaj, aż wszystkie wymagane
kontrole przejdą. Jeśli nie możesz naprawić problemu zmianą
implementacji, zatrzymaj się i opisz przeszkodę.
