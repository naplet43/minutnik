# Minutnik (Zadanie 3.1)

Aplikacja desktopowa w Avalonia UI spełniająca wszystkie siedem zasad naraz (praca 25 min, przerwa 5 min, edycja długości w oknie, jeden przycisk Start/Pauza i drugi Reset, licznik skończonych cykli, automatyczny start przerwy po pracy, format `mm:ss`, polski interfejs i angielskie nazwy w kodzie, brak dodatkowych bibliotek, logika w `MainWindow.axaml.cs`) wraz z historią skończonych cykli dopisaną własną ręką.

## Cztery liczby z lekcji

* **Data pomiaru i sprawdzenia:** 2026-12-03
* **Narzędzie do zliczania tokenów:** `gpt-tokenizer` (kodowanie `o200k_base` / `cl100k_base`, zgodne z The Tokenizer Playground)
* **Narzędzie / model agenta:** Antigravity IDE — rodzina modeli Gemini

### Pierwsza wiadomość do agenta (PL)
> Zbuduj minutnik w tym projekcie Avalonia. Ma odmierzać 25 minut pracy, potem 5 minut przerwy, i liczyć skończone cykle. Obie długości mają być do zmiany w oknie. Jeden przycisk start/pauza, drugi reset. Czas widoczny jako mm:ss, licznik cykli widoczny obok. Po skończonej pracy przerwa ma ruszyć sama. Interfejs po polsku, nazwy w kodzie po angielsku, bez dodatkowych bibliotek. Cała logika wprost w pliku MainWindow.axaml.cs, bez osobnych klas pośredniczących.

* **Liczba tokenów (po polsku):** **146 tokenów** (461 znaków)

### Pierwsza wiadomość do agenta (EN)
> Build a timer in this Avalonia project. It should count down 25 minutes of work, then 5 minutes of break, and count completed cycles. Both durations should be editable in the window. One start/pause button, a second reset button. Time shown as mm:ss, cycle counter visible next to it. After work finishes, the break should start automatically. UI in Polish, code names in English, no extra libraries. All logic directly in MainWindow.axaml.cs, without separate intermediate classes.

* **Liczba tokenów (po angielsku):** **102 tokeny** (482 znaki)

### Limity modelu
* **Okno kontekstu (context window):** **1 048 576 tokenów (1M)** — źródło: https://ai.google.dev/gemini-api/docs/gemini-3
* **Maksymalna długość odpowiedzi (max output tokens):** **65 536 tokenów (64 tys.)** — źródło: https://ai.google.dev/gemini-api/docs/gemini-3

## Wynik próby: `25,5` oraz `25.5` w polu długości

Test wykonany w systemie Windows z ustawieniami regionalnymi `pl-PL` (aplikacja parsuje wpis za pomocą `double.TryParse` w bieżącej kulturze systemu):

1. **Wpisanie `25,5`:** wartość została poprawnie sparsowana jako `25,5` minuty (`1530` sekund). Po kliknięciu **Start** minutnik ustawił czas na **`25:30`** i rozpoczął odliczanie.
2. **Wpisanie `25.5`:** metoda `double.TryParse` odrzuciła wpis (zwróciła `false`), ponieważ w kulturze `pl-PL` separatorem dziesiętnym jest przecinek, a nie kropka. Minutnik nie uruchomił odliczania i pokazał komunikat: `Nieprawidłowa długość pracy. Użyj liczby (np. 25 lub 25,5).`.
