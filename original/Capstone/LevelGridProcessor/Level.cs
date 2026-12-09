using System;
using System.Collections.Generic;
using System.Text;

namespace LevelGridLibrary
{
    /// <summary>
    /// A representation of a level.
    /// This representation could be changing dynamically, and is the
    /// main game component.
    /// </summary>
    public class Level
    {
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
        /// Constructs a new level with supplied parameters
        /// </summary>
        public Level(MusicType backgroundMusic, 
            TerrainType[] terrain, ObjectType[] objects,
            TerrainType wastelandType)
        {
            this.backgroundMusic = backgroundMusic;
            this.terrain = terrain;
            this.objects = objects;
            this.wastelandType = wastelandType;
        }

        public TerrainType GetTerrainAt(int index)
        {
            return terrain[index];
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

        public ObjectType GetObjectAt(int index)
        {
            return objects[index];
        }
    }
}
