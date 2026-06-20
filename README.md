# 🎮 Zgadnij Liczbę 2 (Guess The Number 2)

Klasyczna, konsolowa gra tekstowa napisana w języku **C# (.NET)**, polegająca na odgadywaniu losowo wygenerowanej liczby. Projekt został w pełni zrefaktoryzowany zgodnie z zasadami czystego kodu (**Clean Code**) oraz programowania obiektowego (**OOP**), wprowadzając dynamiczny system pełnej lokalizacji (język polski oraz angielski) bez używania sztywno wpisanych tekstów w silniku gry.

---

## 🌟 Główne Funkcje Gry

* **Dwa Tryby Rozgrywki:**
    * **Standardowy:** Klasyczne odgadywanie liczby z dynamicznymi podpowiedziami (za mało / za dużo).
    * **Nowa Gra Plus (NG+):** Tryb zaawansowany, w którym poszukiwana liczba **zmienia się (przetasowuje) co kilka prób**, diametralnie podnosząc poziom trudności!
* **Trzy Poziomy Trudności:**
    * **Łatwy:** Zakres liczb od 1 do 50.
    * **Średni:** Zakres liczb od 1 do 100.
    * **Trudny:** Zakres liczb od 1 do 250.
* **Tryb Zakładu (Bet Mode):** Możliwość zdefiniowania maksymalnej liczby prób. Przekroczenie limitu skutkuje natychmiastową przegraną.
* **Pełna Dwujęzyczność (PL / EN):** Interfejs, podpowiedzi, powiadomienia oraz komunikaty błędów dopasowują się do wybranego w menu języka.
* **Tabela Wyników (Hall of Fame):** Zapisuje TOP 5 najlepszych wyników (kryterium: najmniejsza liczba prób, a następnie najkrótszy czas podany w sekundach) z podziałem na konkretne poziomy trudności oraz oznaczeniem gier ukończonych w trybie NG+.
* **System Bezpiecznego Przerwania:** Możliwość natychmiastowego poddania gry w dowolnym momencie za pomocą klawisza `[ESC]` lub `[0]`.

---

## 🛠️ Architektura i Polimorfizm

Kod został zaprojektowany z myślą o łatwej rozbudowie:
1.  **Lokalizacja (`GameLanguage`):** Klasa abstrakcyjna definiująca strukturę językową. Klasy potomne `PolishLanguage` oraz `EnglishLanguage` dostarczają gotowe stringi i metody formatujące, eliminując operatory warunkowe inline typu `? :` z silnika gry.
2.  **Tryby Gry (`GameMode`):** Zastosowanie polimorfizmu do obsługi logiki po każdym strzale (`ExecuteAfterShot`), dzięki czemu tryb `NGPlusGameMode` wstrzykuje swoją własną mechanikę losowania bez modyfikacji głównej pętli gry.
3.  **Zarządzanie Wynikami (`ScoreEntry` & `HallOfFame`):** Dane zapisywane są w pliku tekstowym `hall_of_fame.txt` przy użyciu uniwersalnych kluczy (np. `"Easy"`, `"Medium"`, `"Hard"`), które są tłumaczone w locie dopiero podczas renderowania tabeli wyników na ekranie.

---

## 🚀 Jak Uruchomić Projekt?

Wymagane środowisko: **.NET SDK** (wersja 6.0 lub nowsza).

1. Otwórz terminal (Konsolę/PowerShell) w folderze głównym projektu (tam, gdzie znajduje się plik `.csproj`).
2. Przywróć zależności i zbuduj projekt:
   ```bash
   dotnet build

## 🛠️ Wymagania i Uruchomienie
1. Upewnij się, że masz zainstalowane środowisko **.NET SDK**.
2. Otwórz terminal/konsolę w folderze projektu.
3. Uruchom grę za pomocą polecenia:
   dotnet build,
   A nastpęnie:
   dotnet run