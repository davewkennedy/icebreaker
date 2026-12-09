using System;
using System.Collections.Generic;
using System.Text;

namespace LevelGridLibrary
{
    /// <summary>
    /// Represents a level grid
    /// </summary>
    public class LevelGrid
    {
        /// <summary>
        /// The levels in this level grid
        /// </summary>
        List<LevelDescription> levels;

        /// <summary>
        /// Creates a new empty level grid
        /// </summary>
        public LevelGrid()
        {
            levels = new List<LevelDescription>();
        }

        /// <summary>
        /// Adds a new level to the level grid
        /// </summary>
        /// <param name="level">The new level to add</param>
        public void AddLevel(LevelDescription level)
        {
            levels.Add(level);
        }

        /// <summary>
        /// The total number of levels in this level grid
        /// </summary>
        public int TotalLevels
        {
            get
            {
                return levels.Count;
            }
        }

        /// <summary>
        /// All of the levels in the level grid
        /// </summary>
        public List<LevelDescription> Levels
        {
            get
            {
                return levels;
            }
        }
    }
}
