# Minutnik — co miał robić

## Co robi

1. Program pokazuje aktualną fazę odliczania („Praca” albo „Przerwa”).
2. Program pokazuje pozostały czas w formacie `mm:ss`.
3. Program pozwala zmienić długość pracy (domyślnie 25 minut) i długość przerwy (domyślnie 5 minut) bezpośrednio w polach tekstowych okna.
4. Program pozwala uruchomić, zatrzymać (zapauzować) i wznowić odliczanie jednym przyciskiem („Start” / „Pauza” / „Wznów”).
5. Program pozwala zresetować bieżące odliczanie drugim przyciskiem („Reset”).
6. Program po zakończeniu czasu pracy automatycznie przechodzi do fazy przerwy i od razu zaczyna ją odliczać.
7. Program pokazuje licznik skończonych cykli pracy („Skończone cykle: N”).
8. Program pokazuje listę historii skończonych cykli z godziną zakończenia każdego cyklu.
9. Program wyświetla cały interfejs użytkownika po polsku.

## Czego nie robi

- Nie zapisuje historii cykli ani ustawień długości pracy/przerwy do pliku po zamknięciu okna.
- Nie odtwarza żadnego dźwięku ani alarmu po zakończeniu pracy lub przerwy.
- Nie wysyła powiadomień systemowych ani nie minimalizuje się do zasobnika (tray).
- Nie pozwala osobno wyzerować licznika cykli bez zamknięcia programu.

## Po czym poznam

1. Kiedy uruchomię program i wpiszę w pole „Praca (min)” wartość `10`, a potem kliknę „Reset”, to zegar pokaże `10:00` i fazę `Praca`.
2. Kiedy kliknę „Start”, to przycisk zmieni napis na „Pauza”, a po kliknięciu „Pauza” zegar zatrzyma się i przycisk pokaże „Wznów”.
3. Kiedy wpiszę w pole „Praca (min)” wartość `25.5` (z kropką) i kliknę „Start”, to program nie uruchomi zegara i wyświetli komunikat o nieprawidłowej długości pracy.
4. Kiedy skończy się 25 minut pracy, to przerwa zacznie się bez klikania, a etykieta fazy zmieni się na „Przerwa”.
5. Kiedy skończy się cykl pracy, to licznik „Skończone cykle” wzrośnie o 1, a na liście historii pojawi się nowy wpis z aktualną godziną i numerem cyklu.

## Do ustalenia

- Co ma się stać z licznikiem skończonych cykli i historią po kliknięciu „Reset” w trakcie przerwy (czy mają zostać, czy się wyzerować)?
- Czy zmiana liczby w polu „Praca (min)” lub „Przerwa (min)” podczas pauzy ma zmienić już rozpoczętą sesję, czy dopiero kolejną?
- Co ma się stać po zakończeniu przerwy — czy kolejna praca ma ruszać automatycznie, czy czekać na kliknięcie „Start”?
- Czy w polach długości powinny być akceptowane ułamki z kropką (`25.5`), czy wyłącznie z przecinkiem (`25,5`)?

## Porównanie z siedmioma zasadami z lekcji 3a

- **Ile zasad udało się odtworzyć z pamięci i z klikania aplikacji:** **5 w całości i 1 w połowie (razem 5,5 z 7)**. W pełni odtworzyłem zasady 1–5 (praca 25 min / przerwa 5 min do zmiany w oknie, jeden przycisk start/pauza i drugi reset, widoczny licznik skończonych cykli, automatyczny start przerwy po pracy, format `mm:ss`) oraz pierwszą połowę zasady 6 (interfejs po polsku).
- **Czego zabrakło w pierwszym zapisie (i dlaczego):** zabrakło drugiej połowy zasady 6 (*nazwy w kodzie po angielsku*) oraz całej zasady 7 (*żadnych dodatkowych bibliotek*), ponieważ obie dotyczą wyłącznie kodu i pliku `.csproj`, więc nie da się ich zauważyć przez samo uruchamianie i klikanie okna.
- **Co program robi w sytuacjach, o których żadna z siedmiu zasad nie mówiła:**
  - Po kliknięciu **Reset** w środku przerwy zegar zatrzymuje się, faza wraca do „Praca”, a czas wraca do długości pracy, ale **licznik `_completedCycles` i lista historii `_history` zostają nietknięte**.
  - Po zakończeniu fazy przerwy program **samoczynnie przechodzi z powrotem do fazy pracy i odlicza dalej** bez czekania na kliknięcie „Start”.
  - Po kliknięciu **Pauza** napis na przycisku zmienia się na „Wznów” zamiast pozostać „Start”.
  - Wpisanie wartości ułamkowej z przecinkiem (`25,5`) działa (`25:30`), natomiast z kropką (`25.5`) albo wartości ujemnej/pustej blokuje start i pokazuje czerwony komunikat błędu w `StatusText`.
