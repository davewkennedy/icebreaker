using System;
using LevelGridLibrary;
using Microsoft.Xna.Framework.Content;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using IceBreaker.Engine.Task;
using IceBreaker.PlayerInput;

/// <summary>
/// Summary description for Class1
/// </summary>
namespace IceBreaker.Engine
{
    public class ServerEngine
    {
        protected Random random;
        protected Level level;
        protected LevelGrid levelGrid;
        protected List<int> invalidIDs;
        protected List<Player> players;
        protected List<ServerTask> tasks;
        protected PhysicsEngine physicsEngine;
        protected List<PhysicsTask> physicsTasks;
        protected List<GameObject> mobileObjects;
        protected List<ServerEngineListener> listeners;


        public ServerEngine( ContentManager content )
        {
            // Port (2026-12): the port's own level set (tools/levels/capstone-levels.txt).
            // 2008: content.Load<LevelGrid>("Level Grids\\LEVEL")
            levelGrid = content.Load<LevelGrid>("Level Grids\\CAPSTONE");

            mobileObjects = new List<GameObject>();
            random = new Random();
            tasks = new List<ServerTask>();
            players = new List<Player>();

            invalidIDs = new List<int>();

            physicsTasks = new List<PhysicsTask>();

            physicsEngine = new PhysicsEngine(physicsTasks, tasks);

            // Port (2026-12): the attract-mode demo starts on the first level of the new set
            // (2008: level 56 of the original level set).
            SetLevel(0, new IPlayer[] { new AIPlayer() });

            physicsEngine.AutoUpdate();

            listeners = new List<ServerEngineListener>();          
        }

        public LevelGrid GetLevelGrid()
        {
            return levelGrid;
        }

        public void Close()
        {
            foreach (ServerEngineListener listener in listeners)
                listener.ServerClosed();

            //send everyone exit
            //stop all threads
            AdvancedConsole.WriteLine("close");
        }

        public void Exit(int id)
        {
            invalidIDs.Add(id);
            AdvancedConsole.WriteLine("exit: " + id);
        }

        public void Fire(int id)
        {
            Bullet bullet;

            if (!players[id].AbleToFire())
                return;

            if (invalidIDs.Contains(id))
                return;

            bullet = new Bullet( 
                level.PlayerShips[id].Location, 
                Vector3.Transform(new Vector3( 0.01f, 0.0f, 0.0f ), 
                Matrix.CreateRotationY(level.PlayerShips[id].Angle - MathHelper.PiOver2)) );

            NewMobileObjectTask objectCreationTask = new NewMobileObjectTask(bullet);

            physicsTasks.Add(objectCreationTask);

            players[id].FiredBullet();
            level.PlayerShips[id].Fired(bullet);
        }

        public void Move( int id, Vector3 motion )
        {
            if (invalidIDs.Contains(id))
                return;

            if (id < level.PlayerShips.Count)
            {
                MoveGameObjectTask task = new MoveGameObjectTask(level.PlayerShips[id], motion);
                physicsTasks.Add(task);
            }
        }

        public void SetLevel( int level, IPlayer[] players )
        {
            invalidIDs = new List<int>();
            CreateLevel(level, players);

            physicsEngine.SetLevel(GetLevel());

            List<PlayerShip> tempObjects = GetLevel().PlayerShips;
            foreach (GameObject ship in tempObjects)
                this.players.Add( new Player() );
        }

        public Level GetLevel()
        {
            return level;
        }

        public void CreateLevel( int currentLevel, IPlayer[] players)
        {
            if (currentLevel == -1)
                level = Level.GenerateRandomLevel(players);
            else
                level = levelGrid.Levels[currentLevel].CreateLevel(players);
        }

        //runs in thread
        public void Update()
        {
            ServerTask task = null;

            this.level.UpdateStatus();

            // If this is a bad spot for this.... fix it
            UpdateAIPlayers();
            if (random.Next(100) == 1)
                level.ChangeRandomPyramid();

            while ( tasks.Count > 0 )
            {                
                lock(tasks)
                {
                    try
                    {
                        task = tasks[0];
                        tasks.RemoveAt(0);
                    }
                    catch (IndexOutOfRangeException)
                    {
                        break;
                    }
                }

                if (task == null)
                    break;

                switch (task.Type)
                {
                    case ServerTaskType.TILE_SUCKS_YOU_IN:
                        break;
                    case ServerTaskType.TILE_TURNS_INTO_HOLE:
                        HandleTileTransformation((TurnTileIntoHoleTask)task);
                        break;
                    case ServerTaskType.SHIP_DESTROYED:
                        ShipDestroyedTask sTask = (ShipDestroyedTask)task;
                        AdvancedConsole.WriteLine( "Player " + sTask.ShipIndex + " Destroyed" );
                        invalidIDs.Add(sTask.ShipIndex);
                        break;
                    case ServerTaskType.PYRAMID_DESTROYED:
                        PyramidDestroyedTask pTask = (PyramidDestroyedTask)task;
                        level.SetObjectAt(pTask.Tile, ObjectType.NONE);
                        break;
                    case ServerTaskType.PYRAMID_DAMAGED:
                        PyramidDamagedTask jTask = (PyramidDamagedTask)task;
                        level.DamageObjectAtIndex(jTask.Tile);
                        if (level.GetHealthOfObjectAt(jTask.Tile) == 0)
                            level.SetObjectAt(jTask.Tile, ObjectType.NONE);
                        break;
                }
            }
        }

        // TODO:  Fix this
        private void HandleTileTransformation(TurnTileIntoHoleTask task)
        {
            level.SetTerrainAt(task.Tile, TerrainType.PIT_1);
        }

        private void UpdateAIPlayers()
        {
            foreach (Seeker seeker in level.Seekers)
                physicsTasks.Add(new MoveGameObjectTask(seeker, seeker.Update(level)));
        }

        public void Register( ServerEngineListener listener)
        {
            listeners.Add(listener);
        }

        internal void Stop()
        {
            physicsEngine.Stop();
        }
    }
}