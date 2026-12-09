using System;
using System.Collections.Generic;
using System.Text;

namespace LevelGridLibrary
{
    /// <summary>
    /// Stores the information necessary for creating a level.
    /// </summary>
    public class LevelDescription
    {
        /// <summary>
        /// The total number of tiles that are in each level.
        /// </summary>
        public static int TOTAL_TILES = 196;

        /// <summary>
        /// The name of the level
        /// </summary>
        protected string levelName;

        /// <summary>
        /// The description of the level
        /// </summary>
        protected string descriptionText;

        /// <summary>
        /// The background music that should be played for this level
        /// </summary>
        protected MusicType backgroundMusic;

        /// <summary>
        /// The terrain type for each tile in the level
        /// </summary>
        protected TerrainType[] terrain;

        /// <summary>
        /// The objects on each tile in the level
        /// </summary>
        protected ObjectType[] objects;

        /// <summary>
        /// The terrain type for the wasteland
        /// </summary>
        protected TerrainType wastelandType;

        /// <summary>
        /// Constructs a new level with all of the required information
        /// </summary>
        /// <param name="levelName">The name of the level</param>
        /// <param name="descriptionText">The description of the level</param>
        /// <param name="backgroundMusic">The background music to play </param>
        /// <param name="terrain">The terrain tiles for the level</param>
        /// <param name="objects">The objects in the level</param>
        /// <param name="wastelandType">The terrain type for the wasteland</param>
        public LevelDescription(
                string levelName, 
                string descriptionText, 
                MusicType backgroundMusic, 
                TerrainType[] terrain, 
                ObjectType[] objects, 
                TerrainType wastelandType)
        {
            this.levelName = levelName;
            this.descriptionText = descriptionText;
            this.backgroundMusic = backgroundMusic;
            this.terrain = terrain;
            this.objects = objects;
            this.wastelandType = wastelandType;
        }

        /// <summary>
        /// Creates a level from this level description.
        /// </summary>
        /// <returns>A level that has been generated according to this level
        /// description</returns>
        public Level CreateLevel()
        {
            Level level = new Level(backgroundMusic, terrain, objects, wastelandType);

            return level;
        }

        /// <summary>
        /// The background music that should be played for the level
        /// </summary>
        public MusicType BackgroundMusic
        {
            get
            {
                return backgroundMusic;
            }
            set
            {
                backgroundMusic = value;
            }
        }

        /// <summary>
        /// The name of the level
        /// </summary>
        public string LevelName
        {
            get
            {
                return levelName;
            }
            set
            {
                levelName = value;
            }
        }

        /// <summary>
        /// The description of the level
        /// </summary>
        public string Description
        {
            get
            {
                return descriptionText;
            }
            set
            {
                descriptionText = value;
            }
        }

        /// <summary>
        /// The terrain tiles for the level
        /// </summary>
        public TerrainType[] Terrain
        {
            get
            {
                return terrain;
            }
        }

        /// <summary>
        /// The object on each tile for the level
        /// </summary>
        public ObjectType[] Objects
        {
            get
            {
                return objects;
            }
        }

        /// <summary>
        /// The terrain type for the wasteland
        /// </summary>
        public TerrainType WastelandType
        {
            get
            {
                return wastelandType;
            }
            set
            {
                wastelandType = value;
            }
        }
    }
}
