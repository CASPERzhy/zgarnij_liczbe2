using System;

namespace ZgadnijLiczbe2
{
    public class ScoreEntry
    {
        public string PlayerName { get; set; }
        public int Attempts { get; set; }
        public double Seconds { get; set; }
        public bool IsNgPlus { get; set; }
        public string DifficultyKey { get; set; } // Przechowuje "Easy", "Medium" lub "Hard"

        public ScoreEntry(string playerName, int attempts, double seconds, bool isNgPlus, string difficultyKey)
        {
            PlayerName = playerName;
            Attempts = attempts;
            Seconds = seconds;
            IsNgPlus = isNgPlus;
            DifficultyKey = difficultyKey;
        }

        // Metoda formatująca wpis do wyświetlenia w konsoli na podstawie wybranego języka
        public string ToFormattedString(GameLanguage lang)
        {
            string diffName = lang.GetDifficultyName(DifficultyKey);
            string ngSuffix = IsNgPlus ? " 🌟 [NG+] 🌟" : "";
            
            if (lang.LangCode == "PL")
            {
                return $"{PlayerName} - Próby: {Attempts}, Czas: {Seconds:F2}s{ngSuffix}";
            }
            else
            {
                return $"{PlayerName} - Attempts: {Attempts}, Time: {Seconds:F2}s{ngSuffix}";
            }
        }

        // Metoda zapisu do pliku txt (używa średnika jako separatora)
        public override string ToString()
        {
            return $"{PlayerName};{Attempts};{Seconds};{IsNgPlus};{DifficultyKey}";
        }

        // Metoda odczytu struktury z pliku tekstowego
        public static ScoreEntry FromString(string line)
        {
            var parts = line.Split(';');
            if (parts.Length >= 5)
            {
                string name = parts[0];
                int att = int.Parse(parts[1]);
                double sec = double.Parse(parts[2]);
                bool ng = bool.Parse(parts[3]);
                string diff = parts[4];
                return new ScoreEntry(name, att, sec, ng, diff);
            }
            return new ScoreEntry("Unknown", 0, 0, false, "Medium");
        }
    }
}