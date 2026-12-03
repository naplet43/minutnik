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

---

## Zadanie 4.1 — Rozbiór promptu z pokazu (lekcja 2a: aplikacja „Fiszki”)

Klasyfikacja każdego punktu z pliku `prompt.txt` z pokazu na trzy rodzaje: **CO** (co ma powstać), **JAK** (język, biblioteka, lokalizacja, zasady pracy) oraz **PO CZYM POZNAĆ** (po czym poznać, że skończone):

| Lp. | Linia / punkt z `prompt.txt` | Rodzaj |
| --- | --- | --- |
| 1 | `Build a desktop flashcard application called "Fiszki" for learning vocabulary.` | **CO** |
| 2 | `- C# on .NET 8, WPF, Windows.` | **JAK** |
| 3 | `- Create the project in the current directory (it is already created and empty). The project name is Fiszki.` | **JAK** |
| 4 | `- No external NuGet packages unless you decide one is truly necessary. If you add one, record why in DECISIONS.md.` | **JAK** |
| 5 | `1. The user can create decks (for example "Angielski — unit 3") and delete them. In the Polish UI a deck is called "zestaw" (plural "zestawy") — do not use the word "talia".` | **CO** |
| 6 | `2. Inside a deck the user can add, edit and delete cards. A card has a front (question) and a back (answer).` | **CO** |
| 7 | `3. Review mode: the app shows the front of a card and a text box where the user types the answer. Next to it is a "Sprawdź" button, which is disabled until the user has typed something. After "Sprawdź" the app shows the correct back and says whether the typed answer matched... Then the user marks the card "Umiem" or "Nie umiem". Cards marked "Nie umiem" must come back sooner than cards marked "Umiem".` | **CO** |
| 8 | `4. Everything persists between runs of the application. Storage format and location — you decide.` | **CO** |
| 9 | `5. The list of decks shows, for each deck, how many cards are due for review today.` | **CO** |
| 10 | `6. On first run the app must not start empty: create three example decks, each pre-filled with a few sample cards... Seed them only when no saved data exists yet.` | **CO** |
| 11 | `7. The app has an "Instrukcja" button. It shows, in Polish, a short guide: how to use the app and how the review scheduling logic works...` | **CO** |
| 12 | `8. All UI text is in Polish, with correct diacritics (ą ć ę ł ń ó ś ź ż), wherever Polish spelling requires them.` | **CO** |
| 13 | `- Do not ask questions. When something is unspecified, decide yourself and record the decision in DECISIONS.md in the project directory — one line per decision, each naming the alternative you rejected.` | **JAK** |
| 14 | `- The task is done when dotnet build finishes with no errors and dotnet run starts the application. Verify this yourself before you finish; you may close the window afterwards.` | **PO CZYM POZNAĆ** |
| 15 | `- At the end, write README.md in Polish: how to run the application, and what you did not manage to do.` | **JAK** |

* **Podsumowanie liczb:** **CO:** `9` | **JAK:** `5` | **PO CZYM POZNAĆ:** `1`
* **Wniosek:** Zdecydowanie najmniej jest kategorii **PO CZYM POZNAĆ** (zaledwie 1 punkt) — sprawdza ona jedynie, czy aplikacja się buduje i uruchamia, ale nie definiuje żadnego kryterium weryfikacji ośmiu wymagań funkcjonalnych.

## Decyzja o resecie w środku przerwy

* **Co robi program dzisiaj:** sprawdziłem kod w `MainWindow.axaml.cs` (metoda `OnResetClick`, linie 67–81) — naciśnięcie przycisku **Reset** w środku przerwy zatrzymuje timer, przełącza fazę z powrotem na „Praca” i ustawia zegar na długość pracy, ale **zostawia licznik `_completedCycles` oraz listę `_history` bez zmian** (nie zeruje ich).
* **Czyja to była decyzja:** była to **decyzja modelu**, ponieważ w siedmiu zasadach z lekcji 3a nigdzie nie określono, czy „Reset” ma zerować wyłącznie bieżący czas, czy również licznik ukończonych cykli.
* **Moja decyzja (jak powinno być):** licznik skończonych cykli oraz historia **powinny pozostać bez zmian** po resecie w środku przerwy, ponieważ użytkownik zdążył już ukończyć poprzedni cykl pracy, a przerywa jedynie odpoczynek.
