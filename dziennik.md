# Dziennik weryfikacji — Minutnik

## 2026-12-03 — sprawdzenie pięciu zdań „Kiedy …, to …” z `docs/co-mial-robic.md`

- Sprawdzone: z pięciu zdań „Kiedy …, to …” **trzy (zdania 1, 2 i 3)** dało się sprawdzić od razu w kilka sekund przez uruchomienie programu (`dotnet run`), natomiast **dwóch (zdań 4 i 5)** nie dało się sprawdzić od razu na domyślnych 25 minutach, ponieważ wymagałyby czekania 25 minut w czasie rzeczywistym (można je sprawdzić szybciej dopiero po ręcznym zmniejszeniu długości pracy w oknie, np. do `0,05` minuty, czyli 3 sekund).
- Sprawdzone: `dotnet build` → 0 błędów, 0 ostrzeżeń.
- Nie wiadomo: jak zachowa się wyświetlacz `mm:ss`, jeśli ktoś wpisze bardzo dużą wartość (np. `1000` minut), bo testowałem tylko małe liczby.
