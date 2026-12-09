using System;

namespace IceBreaker
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        static void Main(string[] args)
        {
            using (IceBreaker game = new IceBreaker())
            {
                game.Run();
            }
        }
    }
}

