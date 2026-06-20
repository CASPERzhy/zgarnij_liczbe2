using System;

namespace ZgadnijLiczbe2
{
    public class NGPlusGameMode : GameMode
    {
        public override bool IsNewGamePlus => true;

        public override void ExecuteAfterShot(ref int targetNumber, ref int shotsSinceReshuffle, ref int seqIdx, int[] sequence, int maxRange, GameLanguage lang)
        {
            shotsSinceReshuffle++;

            if (shotsSinceReshuffle >= sequence[seqIdx])
            {
                targetNumber = new Random().Next(1, maxRange + 1);
                shotsSinceReshuffle = 0;
                
                // Obliczanie wartości dla kolejnego kroku
                int nextTargetShuffleValue = sequence[seqIdx];
                seqIdx = (seqIdx + 1) % sequence.Length;

                Console.ForegroundColor = ConsoleColor.Cyan;
                // Wywołanie poprawnej metody językowej przekazującej parametr liczbowy
                Console.WriteLine(lang.ReshuffleText(nextTargetShuffleValue));
                Console.ResetColor();
            }
        }
    }
}