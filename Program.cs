using System;

namespace ZgadnijLiczbe2
{
    class Program
    {
        static void Main(string[] args)
        {
            GameSettings settings = new GameSettings();
            GameEngine engine = new GameEngine(settings);
            engine.ShowWelcomeScreen();
        }
    }
}