using System;
using System.Collections.Generic;
using System.Text;
using IceBreaker;
using IceBreaker.PlayerInput;
using Microsoft.Xna.Framework;
using IceBreaker.Rendering.LevelRendering;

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
        /// The initial HP of a concrete pyramid
        /// </summary>
        private const int INITIAL_HEALTH = 10;

        /// <summary>
        /// A random number generator for randomly changing pyramids
        /// </summary>
        private Random random;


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

        protected int[] terrainHealth;

        List<IPlayer> players = new List<IPlayer>();
        List<PlayerShip> playerShips;

        List<Bullet> bullets = new List<Bullet>();

        List<Seeker> seekers = new List<Seeker>();

        GameStatus status = GameStatus.PLAYING;

        /// <summary>
        /// Generates a new random level.  It's like magic but cooler.
        /// </summary>
        /// <param name="players"></param>
        /// <returns></returns>
        public static Level GenerateRandomLevel(IPlayer[] players)
        {
            Random random = new Random();
            MusicType backgroundMusic = MusicTypeConverter.GetType(random.Next(18));

            TerrainType[] terrain = new TerrainType[LevelDescription.TOTAL_TILES];
            ObjectType[] objects = new ObjectType[LevelDescription.TOTAL_TILES];

            for (int index = 0; index < LevelDescription.TOTAL_TILES; index++)
            {
                terrain[index] = TerrainTypeConverter.getRandomType();

                if(TerrainTypeConverter.IsValid(terrain[index]))
                    objects[index] = ObjectTypeConverter.getRandomType();
            }

            TerrainType wastelandType = TerrainTypeConverter.getRandomType();

            Level level = new Level(backgroundMusic, terrain, objects, wastelandType);

            for (int playerNumber = 0; playerNumber < players.Length; playerNumber++)
            {
                level.AddPlayerShip(new PlayerShip(), players[playerNumber]);
            }

             return level;
        }

        /// <summary>
        /// Constructs a new level with supplied parameters
        /// </summary>
        public Level(MusicType backgroundMusic, 
            TerrainType[] terrain, ObjectType[] objects,
            TerrainType wastelandType)
        {
            random = new Random();
            this.backgroundMusic = backgroundMusic;
            this.terrain = terrain;
            this.objects = objects;
            this.wastelandType = wastelandType;
            playerShips = new List<PlayerShip>();

            terrainHealth = new int[LevelDescription.TOTAL_TILES];

            for (int index = 0; index < terrainHealth.Length; index++)
            {
                terrainHealth[index] = INITIAL_HEALTH;
            }
        }

        public GameStatus Status
        {
            get
            {
                return status;
            }
        }

        public void UpdateStatus()
        {
            bool isPlayerAlive = false;

            for (int index = 0; index < playerShips.Count; index++)
                if (playerShips[index].IsAlive())
                    isPlayerAlive = true;

            if (!isPlayerAlive)
                status = GameStatus.LOSS;
        }

        public void MorphTile(int tileIndex)
        {
            int randomTileTypeIndex;
            ObjectType newTileType = ObjectType.NONE;
            Random random = new Random();

            randomTileTypeIndex = random.Next(4);

            switch (randomTileTypeIndex)
            {
                case 0: newTileType = ObjectType.CONCRETE_PYRAMID; break;
                case 1: newTileType = ObjectType.BLUE_PYRAMID; break;
                case 2: newTileType = ObjectType.GREEN_PYRAMID; break;
                case 3: newTileType = ObjectType.RED_PYRAMID; break;
                case 4: newTileType = ObjectType.PURPLE_PYRAMID; break;

                //this shouldn't happen
                default: newTileType = ObjectType.NONE; break;
            }

            Console.WriteLine(randomTileTypeIndex + " => " + newTileType );

            objects[tileIndex] = newTileType;
        }

        public void AddPlayerShip(PlayerShip ship, IPlayer controller)
        {
            ship.Location = FindValidLocation();
            playerShips.Add(ship);
            players.Add(controller);
        }

        private Vector3 FindValidLocation()
        {
            bool spotFound = false;

            while (!spotFound)
            {
                int tile = random.Next(LevelDescription.TOTAL_TILES);
                // Port fix: IsValid allows slime (seekers survive it), but slime kills a
                // ship, so a ship could spawn dead. Never start a ship on slime.
                TerrainType t = terrain[tile];
                bool slime = t == TerrainType.SLIME_1 || t == TerrainType.SLIME_2 || t == TerrainType.SLIME_ANIMATED;
                if (TerrainTypeConverter.IsValid(t) && !slime)
                {
                    spotFound = true;
                    objects[tile] = ObjectType.NONE;
                    return LevelRenderer.GetLocation(tile);
                }
            }
            //actually, it won't ever get here
            return new Vector3(-100, 10, -100);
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

        public List<Bullet> Bullets
        {
            get
            {
                return bullets;
            }
        }


        public List<Seeker> Seekers
        {
            get
            {
                return seekers;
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

        public void SetObjectAt(int index, ObjectType value)
        {
            objects[index] = value;
        }

        public List<PlayerShip> PlayerShips
        {
            get
            {
                return playerShips;
            }
        }

        public List<IPlayer> Players
        {
            get
            {
                return players;
            }
        }

        internal void SetTerrainAt(int index, TerrainType terrainType)
        {
            terrain[index] = terrainType;
        }

        internal void DamageObjectAtIndex(int index)
        {
            terrainHealth[index]--;
        }

        internal int GetHealthOfObjectAt(int index)
        {
            return terrainHealth[index];
        }

        internal void ChangeRandomPyramid()
        {
            int index = random.Next(LevelDescription.TOTAL_TILES);
            if (objects[index] == ObjectType.RED_PYRAMID)
                objects[index] = ObjectType.BLUE_PYRAMID;
            else if(objects[index] == ObjectType.BLUE_PYRAMID)
                objects[index] = ObjectType.GREEN_PYRAMID;
            else if (objects[index] == ObjectType.GREEN_PYRAMID)
                objects[index] = ObjectType.RED_PYRAMID;
        }
    }
}
