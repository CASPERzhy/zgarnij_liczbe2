using System;

namespace ZgadnijLiczbe2
{
    public class GameSettings
    {
        public GameLanguage CurrentLanguage { get; set; } = new PolishLanguage();
        public bool AskForBet { get; set; } = true;
        public bool HasAnyGameBeenPlayed { get; set; } = false;
    }
}