# Katalog — zadanie 3.3

Aplikacja Avalonia do przeglądania katalogu, wyświetlania szczegółów pozycji i dodawania wpisów z pliku `dane/pozycje.txt`. Rekordy mają format `tytuł;rok;ocena`.

## Uruchamianie

Wymagany jest .NET SDK 10. W folderze projektu uruchom:

```powershell
dotnet run
```

W widoku listy przycisk **Policz** odczytuje plik ponownie po każdym kliknięciu i pokazuje liczbę jego wierszy.

## Weryfikacja zadania

- `AGENTS.md` znajduje się w katalogu głównym repozytorium i zawiera reguły projektu.
- Aplikacja zawiera widok listy, szczegółów i formularz dodawania; ekran listy ma przycisk `Policz`.
- `dotnet build katalog.csproj --no-restore` — poprawna kompilacja, 0 ostrzeżeń i 0 błędów. Harness potwierdził, że przy uruchomieniu z katalogu `bin` licznik rozwiązuje ścieżkę do źródłowego `dane/pozycje.txt`, który można edytować.
- 1 grudnia 2026 r. uruchomiono okno GUI i kliknięto `Policz`; wyświetliło `Pozycji w pliku: 3`, zgodnie z trzema wierszami w `dane/pozycje.txt`. Test wykonano na aktualnym pliku danych, nie edytowano go.
- Przycisk i obsługa kliknięcia zostały dodane przez asystenta; commit ma wymagany opis, ale nie dowodzi samodzielnego wykonania ćwiczenia przez ucznia.
- Wymagane dwie liczby — liczba złamanych reguł przy pierwszym i ostatnim sprawdzeniu świeżą sesją — nie zostały zapisane w dostępnej historii. Nie są zgadywane. Do pełnego wykonania zadania trzeba wykonać oba sprawdzenia i uzupełnić wyniki.
- Nie zachowano dowodu świeżych rozmów ani porównania z osobą używającą drugiego narzędzia. README nie przedstawia ich jako wykonanych.
