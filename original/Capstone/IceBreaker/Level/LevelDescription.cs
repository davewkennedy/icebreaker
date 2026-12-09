using System;
using System.Collections.Generic;
using System.Text;
using IceBreaker;
using IceBreaker.PlayerInput;
using Microsoft.Xna.Framework;
using IceBreaker.Seekers;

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
        public Level CreateLevel(IPlayer[] players)
        {
            Level level = new Level(backgroundMusic, (TerrainType[])terrain.Clone(), (ObjectType[])objects.Clone(), wastelandType);

            for (int index = 0; index < players.Length; index++)
            {
                level.AddPlayerShip(new PlayerShip(), players[index]);
            }

            AddSeekers(level);

            return level;
        }

        /// <summary>
        /// Adds all necessary seekers.  Right now, this isn't being read in from the level grid
        /// file, but just putting in constant numbers
        /// </summary>
        private void AddSeekers(Level level)
        {
            level.Seekers.Add(new Yeller(new Vector3(0, 0, 50)));
            level.Seekers.Add(new Cyanide(new Vector3(1, 0, 50)));
            level.Seekers.Add(new Limey(new Vector3(2, 0, 50)));
            //level.Seekers.Add(new Lurker(new Vector3(3, 0, 50)));
            //level.Seekers.Add(new Meanie(new Vector3(4, 0, 50)));
            //level.Seekers.Add(new Pinko(new Vector3(5, 0, 50)));
            //level.Seekers.Add(new Zombie(new Vector3(6, 0, 50)));
            //level.Seekers.Add(new Chameleon(new Vector3(7, 0, 50)));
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
