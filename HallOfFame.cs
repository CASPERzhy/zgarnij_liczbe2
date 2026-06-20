using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace ZgadnijLiczbe2
{
    public static class HallOfFame
    {
        private const string FileName = "hall_of_fame.txt";

        public static void AddScore(ScoreEntry score)
        {
            try
            {
                List<ScoreEntry> scores = LoadScores();
                scores.Add(score);
                scores = scores.OrderBy(s => s.Attempts).ThenBy(s => s.Seconds).ToList();

                using (StreamWriter sw = new StreamWriter(FileName, false))
                {
                    foreach (var s in scores)
                    {
                        sw.WriteLine(s.ToString());
                    }
                }
            }
            catch { }
        }

        public static List<ScoreEntry> LoadScores()
        {
            List<ScoreEntry> list = new List<ScoreEntry>();
            if (!File.Exists(FileName)) return list;

            try
            {
                string[] lines = File.ReadAllLines(FileName);
                foreach (var line in lines)
                {
                    if (!string.IsNullOrWhiteSpace(line))
                    {
                        list.Add(ScoreEntry.FromString(line));
                    }
                }
            }
            catch { }
            return list;
        }

        public static void DisplayScores(GameSettings settings)
        {
            GameLanguage lang = settings.CurrentLanguage;
            Console.Clear();
            Console.WriteLine("========================================");
            Console.WriteLine(lang.LangCode == "PL" ? "🏆 TABELA WYNIKÓW (HALL OF FAME) 🏆" : "🏆 HALL OF FAME 🏆");
            Console.WriteLine("========================================");
            
            List<ScoreEntry> allScores = LoadScores();

            if (allScores.Count == 0)
            {
                Console.WriteLine(lang.LangCode == "PL" ? "Brak zapisanych wyników." : "No scores recorded yet.");
            }
            else
            {
                string[] diffKeys = { "Easy", "Medium", "Hard" };

                foreach (var key in diffKeys)
                {
                    var filteredScores = allScores
                        .Where(s => s.DifficultyKey == key)
                        .OrderBy(s => s.Attempts)
                        .ThenBy(s => s.Seconds)
                        .Take(5)
                        .ToList();

                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"\n--- {lang.GetDifficultyName(key).ToUpper()} ---");
                    Console.ResetColor();

                    if (filteredScores.Count == 0)
                    {
                        Console.ForegroundColor = ConsoleColor.DarkGray;
                        Console.WriteLine(lang.LangCode == "PL" ? "   Brak rekordów" : "   No records");
                        Console.ResetColor();
                    }
                    else
                    {
                        int index = 1;
                        foreach (var score in filteredScores)
                        {
                            Console.WriteLine($"  {index}. {score.PlayerName} - {(lang.LangCode == "PL" ? "Próby" : "Attempts")}: {score.Attempts}, {(lang.LangCode == "PL" ? "Czas" : "Time")}: {score.Seconds:F2}s{(score.IsNgPlus ? " 🌟 [NG+] 🌟" : "")}");
                            index++;
                        }
                    }
                }
            }

            Console.WriteLine("\n----------------------------------------");
            Console.WriteLine(lang.LangCode == "PL" ? "Naciśnij dowolny klawisz, aby wrócić..." : "Press any key to return...");
            Console.ReadKey(true);
        }

        public static void ClearScores(GameSettings settings)
        {
            GameLanguage lang = settings.CurrentLanguage;
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine(lang.ConfirmClearHeader);
            Console.WriteLine(lang.ConfirmClearSub);
            Console.ResetColor();

            char confirmKey = char.ToUpper(Console.ReadKey(true).KeyChar);

            if (confirmKey == 'T' || confirmKey == 'Y')
            {
                try
                {
                    if (File.Exists(FileName))
                    {
                        File.Delete(FileName);
                    }
                    settings.HasAnyGameBeenPlayed = false;
                    Console.Clear();
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine(lang.ClearSuccessText); 
                }
                catch
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Error clearing file.");
                }
            }
            else
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Gray;
                Console.WriteLine(lang.ClearCanceledText);
            }

            Console.ResetColor();
            Console.ReadKey(true);
        }
    }
}