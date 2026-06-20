using System;
using System.Diagnostics;
using System.Text;

namespace ZgadnijLiczbe2
{
    public class GameEngine
    {
        private readonly GameSettings _settings;
        private readonly Random _random = new Random();

        public GameEngine(GameSettings settings)
        {
            _settings = settings;
        }

        public void ShowWelcomeScreen()
        {
            while (true)
            {
                GameLanguage lang = _settings.CurrentLanguage;
                Console.Clear();
                Console.WriteLine("========================================");
                Console.WriteLine(lang.WelcomeText);
                Console.WriteLine("========================================");
                Console.WriteLine($"[Settings]: Language: {lang.LangCode} | Ask for bet: {(_settings.AskForBet ? lang.BetYesResponse : lang.BetNoResponse)}");
                Console.WriteLine("----------------------------------------");
                Console.WriteLine(lang.NewGameText);
                Console.WriteLine(lang.LangSettingsText);
                Console.WriteLine(lang.ToggleBetText);
                Console.WriteLine(lang.ClearHofText);
                
                if (_settings.HasAnyGameBeenPlayed)
                {
                    Console.WriteLine(lang.ViewHofText);
                }
                
                Console.WriteLine(lang.ExitText);
                Console.WriteLine("----------------------------------------");
                Console.Write(lang.ChooseOptionText);

                char choice = Console.ReadKey(true).KeyChar;

                if (choice == '1') StartPlayFlow();
                else if (choice == '2') ToggleLanguage();
                else if (choice == '3') _settings.AskForBet = !_settings.AskForBet;
                else if (choice == '4') HallOfFame.ClearScores(_settings);
                else if (choice == '5' && _settings.HasAnyGameBeenPlayed) HallOfFame.DisplayScores(_settings);
                else if (choice == '0') break;
            }
        }

        private void ToggleLanguage()
        {
            if (_settings.CurrentLanguage is PolishLanguage)
                _settings.CurrentLanguage = new EnglishLanguage();
            else
                _settings.CurrentLanguage = new PolishLanguage();
        }

        private void StartPlayFlow()
        {
            GameLanguage lang = _settings.CurrentLanguage;
            
            bool configuring = true;
            GameMode? mode = null;
            int maxRange = 100;
            string difficultyKey = "Medium"; // Zapisujemy jako klucz neutralny językowo

            while (configuring)
            {
                // --- KROK 1: WYBÓR TRYBU GRY ---
                Console.Clear();
                Console.WriteLine(lang.ChooseModeText);
                Console.WriteLine(lang.BackToMainMenuLabel);
                Console.WriteLine("----------------------------------------");
                Console.Write(lang.ChooseOptionText);
                
                char modeChoice = Console.ReadKey(true).KeyChar;
                
                if (modeChoice == '0') return;
                else if (modeChoice == '2') mode = new NGPlusGameMode();
                else if (modeChoice == '1') mode = new StandardGameMode();
                else continue;

                // --- KROK 2: WYBÓR POZIOMU TRUDNOŚCI ---
                while (true)
                {
                    Console.Clear();
                    Console.WriteLine(lang.ChooseDiffText);
                    Console.WriteLine(lang.BackToModeLabel);
                    Console.WriteLine("----------------------------------------");
                    Console.Write(lang.ChooseOptionText);
                    
                    char diffChoice = Console.ReadKey(true).KeyChar;
                    
                    if (diffChoice == '0')
                    {
                        mode = null; 
                        break; 
                    }
                    
                    if (diffChoice == '1') { maxRange = 50; difficultyKey = "Easy"; }
                    else if (diffChoice == '3') { maxRange = 250; difficultyKey = "Hard"; }
                    else if (diffChoice == '2') { maxRange = 100; difficultyKey = "Medium"; }
                    else { continue; }
                    
                    configuring = false; 
                    break;
                }
            }

            // --- KROK 3: LOGIKA ZAKŁADU ---
            int maxBetAttempts = 0;
            bool isBetActive = false;

            if (!mode!.IsNewGamePlus && _settings.AskForBet)
            {
                Console.Clear();
                Console.WriteLine(lang.AskBetModeText);
                
                // Wyczyszczenie strumienia wejściowego z kliknięć dokonanych w menu wyboru trudności
                while (Console.KeyAvailable) 
                {
                    Console.ReadKey(true);
                }
                
                // Rygorystyczna pętla blokująca wybór zakładu
                while (true)
                {
                    ConsoleKeyInfo keyInfo = Console.ReadKey(true);
                    char betAns = char.ToUpper(keyInfo.KeyChar);

                    if (betAns == 'T' || betAns == 'Y')
                    {
                        isBetActive = true;
                        Console.WriteLine(lang.BetYesResponse);
                        break;
                    }
                    else if (betAns == 'N')
                    {
                        isBetActive = false;
                        Console.WriteLine(lang.BetNoResponse);
                        break;
                    }
                }

                // Bezpieczne pobranie cyfrowego limitu prób
                if (isBetActive)
                {
                    Console.Write(lang.EnterMaxAttemptsText);
                    while (!int.TryParse(Console.ReadLine(), out maxBetAttempts) || maxBetAttempts <= 0)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.Write(lang.InvalidAttemptsValidationError);
                        Console.ResetColor();
                    }
                }
            }

            int targetNumber = _random.Next(1, maxRange + 1);
            int attemptsCount = 0;

            int[] reshuffleSequence = { 6, 7, 8 };
            int seqIdx = 0;
            int shotsSinceReshuffle = 0;

            Stopwatch stopwatch = Stopwatch.StartNew();
            Console.Clear();
            Console.WriteLine(lang.NumberDrawnText(maxRange));
            
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine(lang.SurrenderHintText);
            Console.ResetColor();

            // --- KROK 4: SAMA ROZGRYWKA ---
            while (true)
            {
                attemptsCount++;
                Console.Write($"\n[{lang.AttemptLabel} {attemptsCount}]: ");

                int? userGuess = ReadInputOrExit();

                if (userGuess == null)
                {
                    stopwatch.Stop();
                    Console.Clear();
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine(lang.SurrenderMessage(targetNumber));
                    Console.ResetColor();
                    Console.ReadKey(true);
                    return; 
                }

                if (userGuess == targetNumber)
                {
                    stopwatch.Stop();
                    double totalSeconds = stopwatch.Elapsed.TotalSeconds;

                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine(lang.WinText(attemptsCount, totalSeconds));
                    Console.ResetColor();

                    Console.Write(lang.EnterNameText);
                    string pName = Console.ReadLine() ?? "Player";

                    ScoreEntry score = new ScoreEntry(pName, attemptsCount, totalSeconds, mode.IsNewGamePlus, difficultyKey);
                    HallOfFame.AddScore(score);

                    _settings.HasAnyGameBeenPlayed = true;
                    break;
                }

                if (isBetActive && attemptsCount >= maxBetAttempts)
                {
                    stopwatch.Stop();
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine(lang.LostBetText(maxBetAttempts, targetNumber));
                    Console.ResetColor();
                    Console.ReadKey(true);
                    break;
                }

                int hintIdx = _random.Next(5);
                Console.WriteLine(userGuess < targetNumber ? lang.LowHints[hintIdx] : lang.HighHints[hintIdx]);

                mode.ExecuteAfterShot(ref targetNumber, ref shotsSinceReshuffle, ref seqIdx, reshuffleSequence, maxRange, lang);
            }
        }

        private int? ReadInputOrExit()
        {
            StringBuilder sb = new StringBuilder();
            while (true)
            {
                ConsoleKeyInfo keyInfo = Console.ReadKey(true);

                if (keyInfo.Key == ConsoleKey.Escape || (keyInfo.KeyChar == '0' && sb.Length == 0))
                {
                    return null; 
                }

                if (keyInfo.Key == ConsoleKey.Enter)
                {
                    if (sb.Length == 0) continue; 
                    Console.WriteLine(); 
                    if (int.TryParse(sb.ToString(), out int result))
                    {
                        return result;
                    }
                    sb.Clear();
                    return 0; 
                }

                if (keyInfo.Key == ConsoleKey.Backspace)
                {
                    if (sb.Length > 0)
                    {
                        sb.Remove(sb.Length - 1, 1);
                        Console.Write("\b \b"); 
                    }
                    continue;
                }

                if (char.IsDigit(keyInfo.KeyChar))
                {
                    sb.Append(keyInfo.KeyChar);
                    Console.Write(keyInfo.KeyChar); 
                }
            }
        }
    }
}