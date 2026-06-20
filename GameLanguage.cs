using System;

namespace ZgadnijLiczbe2
{
    public abstract class GameLanguage
    {
        public abstract string LangCode { get; }
        public abstract string WelcomeText { get; }
        public abstract string NewGameText { get; }
        public abstract string LangSettingsText { get; }
        public abstract string ToggleBetText { get; }
        public abstract string ClearHofText { get; }
        public abstract string ViewHofText { get; }
        public abstract string ExitText { get; }
        public abstract string ChooseOptionText { get; }
        public abstract string ChooseModeText { get; }
        public abstract string BackToMainMenuLabel { get; }
        public abstract string ChooseDiffText { get; }
        public abstract string BackToModeLabel { get; }
        public abstract string AskBetModeText { get; }
        public abstract string EnterMaxAttemptsText { get; }
        public abstract string SurrenderHintText { get; }
        public abstract string AttemptLabel { get; }
        public abstract string EnterNameText { get; }
        
        public abstract string BetYesResponse { get; }
        public abstract string BetNoResponse { get; }
        public abstract string InvalidAttemptsValidationError { get; }

        // Blok potwierdzenia czyszczenia rankingu 
        public abstract string ConfirmClearHeader { get; }
        public abstract string ConfirmClearSub { get; }
        public abstract string ClearCanceledText { get; }
        public abstract string ClearSuccessText { get; }

        // Tablice podpowiedzi
        public abstract string[] LowHints { get; }
        public abstract string[] HighHints { get; }

        // Dynamiczne metody tekstowe
        public abstract string NumberDrawnText(int maxRange);
        public abstract string SurrenderMessage(int targetNumber);
        public abstract string WinText(int attempts, double seconds);
        public abstract string LostBetText(int maxAttempts, int targetNumber);
        public abstract string ReshuffleText(int nextAttempt);

        // Tłumaczenie nazw poziomów trudności
        public abstract string GetDifficultyName(string diffKey);
    }
}