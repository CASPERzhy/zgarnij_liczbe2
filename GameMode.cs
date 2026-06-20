using System;

namespace ZgadnijLiczbe2
{
    public abstract class GameMode
    {
        public abstract bool IsNewGamePlus { get; }
        public abstract void ExecuteAfterShot(ref int targetNumber, ref int shotsSinceReshuffle, ref int seqIdx, int[] sequence, int maxRange, GameLanguage lang);
    }
}