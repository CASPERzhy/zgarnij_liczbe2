using System;

namespace ZgadnijLiczbe2
{
    public class PolishLanguage : GameLanguage
    {
        public override string LangCode => "PL";
        public override string WelcomeText => "WITAJ W GRZE ZGADNIJ LICZBĘ!";
        public override string NewGameText => "1. Nowa Gra";
        public override string LangSettingsText => "2. Zmień Język (Change Language)";
        public override string ToggleBetText => "3. Włącz/Wyłącz Tryb Zakładu";
        public override string ClearHofText => "4. Wyczyść Tabelę Wyników";
        public override string ViewHofText => "5. Zobacz Tabelę Wyników";
        public override string ExitText => "0. Wyjście";
        public override string ChooseOptionText => "Wybierz opcję: ";
        public override string ChooseModeText => "WYBIERZ TRYB GRY:\n1. Standardowy\n2. Nowa Gra Plus (Liczba zmienia się co kilka prób!)";
        public override string BackToMainMenuLabel => "0. Powrót do menu głównego";
        public override string ChooseDiffText => "WYBIERZ POZIOM TRUDNOŚCI:\n1. Łatwy (1-50)\n2. Średni (1-100)\n3. Trudny (1-250)";
        public override string BackToModeLabel => "0. Powrót do wyboru trybu";
        public override string AskBetModeText => "Czy chcesz uruchomić tryb zakładu? [T/N]: ";
        public override string EnterMaxAttemptsText => "Podaj maksymalną liczbę prób: ";
        public override string SurrenderHintText => "(Naciśnij [ESC] lub [0], aby NATYCHMIAST poddać grę)";
        public override string AttemptLabel => "Próba";
        public override string EnterNameText => "Wpisz swoje imię: ";
        
        public override string BetYesResponse => "TAK";
        public override string BetNoResponse => "NIE";
        public override string InvalidAttemptsValidationError => "Podaj poprawną liczbę większą od 0: ";

        public override string ConfirmClearHeader => "CZY NA PEWNO CHCESZ WYCZYŚCIĆ RANKING?";
        public override string ConfirmClearSub => "Naciśnij [T] lub [Y] - Tak  |  Naciśnij inny klawisz - Nie/Anuluj";
        public override string ClearCanceledText => "Anulowano czyszczenie rankingu.";
        public override string ClearSuccessText => "Tabela wyników została wyczyszczona!";

        public override string[] LowHints => new[] { "Za mało!", "Musisz dać więcej!", "Pudło! Celuj wyżej.", "Nisko!", "Za mała wartość." };
        public override string[] HighHints => new[] { "Za dużo!", "Celuj niżej!", "Przesadziłeś! Za wysoko.", "Wysoko!", "Za duża wartość." };

        public override string NumberDrawnText(int maxRange) => $"Wylosowano liczbę od 1 do {maxRange}! Spróbuj ją odgadnąć.";
        public override string SurrenderMessage(int targetNumber) => $"Błyskawiczna ewakuacja! Poddałeś się. Liczba to: {targetNumber}\n\nNaciśnij dowolny klawisz, aby wrócić do menu...";
        public override string WinText(int attempts, double seconds) => $"GRATULACJE! Odgadłeś liczbę w {attempts} próbach! Czas: {seconds:F2}s";
        public override string LostBetText(int maxAttempts, int targetNumber) => $"PRZEGRAŁEŚ ZAKŁAD! Przekroczyłeś limit {maxAttempts} prób. Poszukiwana liczba to: {targetNumber}";
        public override string ReshuffleText(int nextAttempt) => $"[NG+] Liczba została zmieniona! Następne przetasowanie za {nextAttempt} prób.";

        public override string GetDifficultyName(string diffKey)
        {
            return diffKey switch
            {
                "Easy" => "Łatwy",
                "Medium" => "Średni",
                "Hard" => "Trudny",
                _ => diffKey
            };
        }
    }
}