using System;

namespace ZgadnijLiczbe2
{
    public class StandardGameMode : GameMode
    {
        public override bool IsNewGamePlus => false;

        public override void ExecuteAfterShot(ref int targetNumber, ref int shotsSinceReshuffle, ref int seqIdx, int[] sequence, int maxRange, GameLanguage lang)
        {
        }
    }
}