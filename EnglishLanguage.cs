using System;

namespace ZgadnijLiczbe2
{
    public class EnglishLanguage : GameLanguage
    {
        public override string LangCode => "EN";
        public override string WelcomeText => "WELCOME TO GUESS THE NUMBER GAME!";
        public override string NewGameText => "1. New Game";
        public override string LangSettingsText => "2. Change Language (Zmień Język)";
        public override string ToggleBetText => "3. Toggle Bet Mode On/Off";
        public override string ClearHofText => "4. Clear Hall of Fame";
        public override string ViewHofText => "5. View Hall of Fame";
        public override string ExitText => "0. Exit";
        public override string ChooseOptionText => "Choose option: ";
        public override string ChooseModeText => "CHOOSE GAME MODE:\n1. Standard\n2. New Game Plus (The number shifts every few attempts!)";
        public override string BackToMainMenuLabel => "0. Back to main menu";
        public override string ChooseDiffText => "CHOOSE DIFFICULTY LEVEL:\n1. Easy (1-50)\n2. Medium (1-100)\n3. Hard (1-250)";
        public override string BackToModeLabel => "0. Back to mode selection";
        public override string AskBetModeText => "Do you want to enable bet mode? [Y/N]: ";
        public override string EnterMaxAttemptsText => "Enter maximum allowed attempts: ";
        public override string SurrenderHintText => "(Press [ESC] or [0] to INSTANTLY surrender)";
        public override string AttemptLabel => "Attempt";
        public override string EnterNameText => "Enter your name: ";
        
        public override string BetYesResponse => "YES";
        public override string BetNoResponse => "NO";
        public override string InvalidAttemptsValidationError => "Enter a valid number greater than 0: ";

        public override string ConfirmClearHeader => "ARE YOU SURE YOU WANT TO CLEAR THE RANKING?";
        public override string ConfirmClearSub => "Press [T] or [Y] - Yes  |  Press any other key - No/Cancel";
        public override string ClearCanceledText => "Clearing canceled.";
        public override string ClearSuccessText => "Hall of fame cleared successfully!";

        public override string[] LowHints => new[] { "Too low!", "Go higher!", "Missed! Target higher.", "Low!", "Too small value." };
        public override string[] HighHints => new[] { "Too high!", "Go lower!", "Over-shot! Too high.", "High!", "Too big value." };

        public override string NumberDrawnText(int maxRange) => $"A number between 1 and {maxRange} has been drawn! Try to guess it.";
        public override string SurrenderMessage(int targetNumber) => $"Instant escape! You surrendered. The number was: {targetNumber}\n\nPress any key to return to main menu...";
        public override string WinText(int attempts, double seconds) => $"CONGRATULATIONS! You guessed the number in {attempts} attempts! Time: {seconds:F2}s";
        public override string LostBetText(int maxAttempts, int targetNumber) => $"YOU LOST THE BET! You exceeded the limit of {maxAttempts} attempts. The number was: {targetNumber}";
        public override string ReshuffleText(int nextAttempt) => $"[NG+] The number has been reshuffled! Next shuffle in {nextAttempt} attempts.";

        public override string GetDifficultyName(string diffKey)
        {
            return diffKey switch
            {
                "Easy" => "Easy",
                "Medium" => "Medium",
                "Hard" => "Hard",
                _ => diffKey
            };
        }
    }
}