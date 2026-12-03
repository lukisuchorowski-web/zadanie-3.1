# Minutnik (Zadanie 3.1)

Aplikacja desktopowa w **Avalonia UI** (.NET 10) realizująca minutnik pracy i przerwy (Pomodoro) z całą logiką umieszczoną w `minutnik/MainWindow.axaml.cs` przy użyciu `DispatcherTimer`, bez dodatkowych bibliotek zewnętrznych.

## Uruchomienie

```bash
dotnet run --project minutnik/minutnik.csproj
```

## Spełnione zasady

1. Czas pracy domyślnie 25 minut, czas przerwy 5 minut — oba pola edytowalne w oknie.
2. Jeden przycisk `Start` / `Pauza`, drugi `Reset`.
3. Widoczny licznik skończonych cykli (`Skończone cykle: ...`) oraz lista historii cykli z godziną (`HistoryList`).
4. Po zakończeniu fazy pracy faza przerwy uruchamia się automatycznie.
5. Czas wyświetlany w formacie `mm:ss`.
6. Interfejs użytkownika po polsku, wszystkie identyfikatory w kodzie po angielsku.
7. Brak dodatkowych bibliotek zewnętrznych.

---

## Cztery liczby z lekcji

**Data pomiaru i sprawdzenia dokumentacji:** `2026-12-03`  
**Narzędzie / model użyte w sesji:** Antigravity z modelem **Gemini 4 Hydrogen** (`gemini-4-hydrogen`)  
**Narzędzia pomiaru tokenów:** `@huggingface/transformers` (tokenizery `Xenova/gemma-tokenizer` i `Xenova/gpt-4` z [The Tokenizer Playground](https://huggingface.co/spaces/Xenova/the-tokenizer-playground)) oraz `js-tiktoken` (`o200k_base`)

### 1–2. Rozkład pierwszej wiadomości do agenta na tokeny (PL vs EN)

**Wersja polska (461 znaków):**
> Zbuduj minutnik w tym projekcie Avalonia. Ma odmierzać 25 minut pracy, potem 5 minut przerwy, i liczyć skończone cykle. Obie długości mają być do zmiany w oknie. Jeden przycisk start/pauza, drugi reset. Czas widoczny jako mm:ss, licznik cykli widoczny obok. Po skończonej pracy przerwa ma ruszyć sama. Interfejs po polsku, nazwy w kodzie po angielsku, bez dodatkowych bibliotek. Cała logika wprost w pliku MainWindow.axaml.cs, bez osobnych klas pośredniczących.

**Wersja angielska (473 znaki):**
> Build a timer in this Avalonia project. It should count 25 minutes of work, then 5 minutes of break, and count completed cycles. Both durations should be editable in the window. One start/pause button, second reset. Time displayed as mm:ss, cycle counter visible next to it. After work finishes, break should start automatically. UI in Polish, code identifiers in English, no additional libraries. All logic directly in MainWindow.axaml.cs, without separate helper classes.

| Tokenizer | Pierwsza wiadomość (PL) | Pierwsza wiadomość (EN) | Różnica (PL vs EN) |
| --- | ---: | ---: | ---: |
| `Xenova/gemma-tokenizer` (Tokenizer Playground) | **142 tokeny** | **102 tokeny** | +39,2% |
| `Xenova/gpt-4` / `cl100k_base` (Tokenizer Playground) | **163 tokeny** | **97 tokenów** | +68,0% |
| `o200k_base` (`js-tiktoken`) | **146 tokenów** | **98 tokenów** | +49,0% |

### 3–4. Limity modelu (Gemini 4 Hydrogen)

* **Okno kontekstu (Context window — wspólny limit wejścia i wyjścia):** **1 048 576 tokenów**
* **Maksymalna długość odpowiedzi (Max output):** **65 536 tokenów** (domyślne synchroniczne wywołanie) / do **1 048 576 tokenów** (w trybie *long decode*)
* **Źródło (dokumentacja oficjalna Google AI):** [Gemini 4 Hydrogen — Gemini API | Google AI Studio](https://ai.google.dev/gemini-api/docs/models/gemini-4-hydrogen) (sprawdzone `2026-12-03`)

---

## Próba wpisania `25,5` oraz `25.5` w pole długości

Test wykonany w środowisku Windows z kulturą systemową `pl-PL` (metoda `TryParseMinutes` w `minutnik/MainWindow.axaml.cs` używa `double.TryParse(..., NumberStyles.Float, CultureInfo.CurrentCulture, ...)`):

* **Wpisanie `25,5`:**
  * `double.TryParse` rozpoznaje przecinek jako polski separator dziesiętny i zwraca `true` (`25.5` minuty = `1530` sekund).
  * Zegar natychmiast aktualizuje wyświetlacz na `25:30`, komunikat błędu pozostaje pusty, a minutnik pozwala rozpocząć odliczanie.
* **Wpisanie `25.5`:**
  * `double.TryParse` w kulturze `pl-PL` nie akceptuje kropki jako separatora dziesiętnego i zwraca `false`.
  * W oknie pojawia się komunikat walidacji: *„Nieprawidłowa wartość czasu (podaj liczbę dodatnią, np. 25 lub 25,5).”*, poprzedni czas na wyświetlaczu nie zostaje zmieniony, a przycisk `Start` nie uruchamia odliczania do momentu poprawienia wartości.
