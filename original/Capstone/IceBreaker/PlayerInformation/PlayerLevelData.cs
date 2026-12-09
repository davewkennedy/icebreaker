using System;
using System.Collections.Generic;
using System.Text;

namespace IceBreaker.PlayerInformation
{
    public class PlayerLevelData
    {
        private const int TOTAL_LEVELS = 150;
        private const int TOTAL_DIFFICULTY_LEVELS = 4;

        public const int INSANE = 3;
        public const int HARD = 2;
        public const int MEDIUM = 1;
        public const int EASY = 0;
        public const int UNBEATEN = -1;

        /// <summary>
        /// Returns whether the player has beaten a level by level number and difficulty
        /// </summary>
        bool[,] beatenLevel;

        /// <summary>
        /// Creates a new player level data
        /// </summary>
        public PlayerLevelData()
        {
            beatenLevel = new bool[TOTAL_LEVELS, TOTAL_DIFFICULTY_LEVELS];

            for (int levelNumber = 0; levelNumber < TOTAL_LEVELS; levelNumber++)
            {
                for (int difficulty = 0; difficulty < TOTAL_DIFFICULTY_LEVELS; difficulty++)
                {
                    beatenLevel[levelNumber, difficulty] = false;
                }
            }

            Random random = new Random();
            for (int i = 0; i < 20; i++)
            {
                int level = random.Next(150);
                int difficulty = random.Next(4);

                beatenLevel[level, difficulty] = true;
            }
        }

        public bool BeatenLevelAtDifficulty(int levelNumber, int difficulty)
        {
            return beatenLevel[levelNumber, difficulty];
        }

        public int GetHighestDifficultyBeaten(int levelNumber)
        {
            if (beatenLevel[levelNumber, INSANE]) return INSANE;
            if (beatenLevel[levelNumber, HARD]) return HARD;
            if (beatenLevel[levelNumber, MEDIUM]) return MEDIUM;
            if (beatenLevel[levelNumber, EASY]) return EASY;
            return UNBEATEN;
        }
    }
}
