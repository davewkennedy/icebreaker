using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Xna.Framework;
using LevelGridLibrary;
using IceBreaker.Engine.Geometry;
using System.Threading;
using IceBreaker.Engine.Physics;
using IceBreaker.Engine.Task;

namespace IceBreaker.Engine
{
    //This class would be a great place for some polymorphism

    public class PhysicsEngine
    {
        Level level;
        bool stopped = false;
        List<ServerTask> serverTasks;
        List<PhysicsTask> tasks;
        private Thread autoThread;

        public PhysicsEngine(List<PhysicsTask> physicsTasks, List<ServerTask> serverTasks )
        {
            tasks = physicsTasks;
            this.serverTasks = serverTasks;
            autoThread = new Thread(UpdateALotOfTimes);
            autoThread.IsBackground = true; // port: let the process exit with the window
        }

        public void SetLevel( Level level )
        {
            this.level = level;
        }

        public void AutoUpdate()
        {
            autoThread.Start();
        }

        protected void UpdateALotOfTimes()
        {
            // Port (2026-12): this loop ran flat out. On a 2008 PC that was a natural pace; on
            // a modern CPU it measured ~1.5 million passes a second, which starved the game
            // thread (locks on Bullets/Seekers) and broke whole-millisecond timing. It now runs
            // a steady PASS_MS per pass, sleeping in between instead of spinning.
            const double PASS_MS = 4.0;   // 250 passes a second
            var paceWatch = System.Diagnostics.Stopwatch.StartNew();
            double nextPassAt = 0;
            while (!stopped)
            {
                //Thread.Sleep(20);
#if XBOX
                Thread.CurrentThread.SetProcessorAffinity(4);
#endif
                UpdatePositions();

                HandleTasks();
                Update();

                nextPassAt += PASS_MS;
                double now = paceWatch.Elapsed.TotalMilliseconds;
                if (now > nextPassAt + 100)
                    nextPassAt = now;   // fell far behind (e.g. a debugger pause): don't sprint to catch up
                while (paceWatch.Elapsed.TotalMilliseconds < nextPassAt)
                {
                    if (nextPassAt - paceWatch.Elapsed.TotalMilliseconds > 2)
                        Thread.Sleep(1);
                    else
                        Thread.Yield();
                }
            }
        }

        private void UpdatePositions()
        {
            for (int iDidntCallItI = level.Bullets.Count - 1; iDidntCallItI >= 0; iDidntCallItI--)
            {
                Bullet bullet = level.Bullets[iDidntCallItI];

                if (bullet == null)
                    break;

                if (!bullet.IsAlive())
                {
                    lock (level.Bullets)
                    {
                        level.Bullets.RemoveAt(iDidntCallItI);
                    }
                }

                TryToMoveObject(bullet, bullet.Movement);
            }
            
        }


        protected bool HandleTasks()
        {
            PhysicsTask task = null;

            while (tasks.Count > 0)
            {
                //wtf
                lock (tasks)
                {
                    if (tasks.Count > 0)
                    {
                        task = tasks[0];
                        tasks.RemoveAt(0);//That's right.  C# sucks at synchronization...big time.
                        
                    }
                }

                if (task == null)
                    return true;

                switch (task.Type)
                {
                    case PhysicsTaskType.NEW_MOBILE_OBJECT:
                        NewMobileObjectTask newTask = (NewMobileObjectTask)task;
                        if (newTask.Object is Bullet)
                        {
                            lock (level.Bullets)
                            {
                                level.Bullets.Add((Bullet)newTask.Object);
                            }
                        }
                        else if (newTask.Object is PlayerShip)
                        {
                            lock (level.PlayerShips)
                            {
                                level.PlayerShips.Add((PlayerShip)newTask.Object);
                            }
                        }
                        else if (newTask.Object is Seeker)
                        {
                            lock (level.Seekers)
                            {
                                level.Seekers.Add((Seeker)newTask.Object);
                            }
                        }
                        break;
                    case PhysicsTaskType.MOVE_MOBILE_OBJECT:
                        MoveGameObjectTask moveTask = (MoveGameObjectTask)task;
                        if (moveTask.Object is PlayerShip)
                            TryToMoveObject(moveTask.Object, moveTask.Movement);
                        else if (moveTask.Object is Seeker)
                            TryToMoveObject(moveTask.Object, moveTask.Movement);
                        else
                            MoveObject(moveTask.Object, moveTask.Movement);
                        break;
                    default:
                        break;
                }
            }

            return false;
        }

        protected void MoveObject(GameObject gameObject, Vector3 movement)
        {
            Vector3 location = new Vector3(gameObject.Location.X, gameObject.Location.Y, gameObject.Location.Z);
            location.X = gameObject.Location.X + movement.X;
            location.Y = gameObject.Location.Y + movement.Y;
            location.Z = gameObject.Location.Z + movement.Z;
            gameObject.Location = location;
        }

        private void TryToMoveObject(GameObject gameObject, Vector3 movement)
        {
            int tileIndex;
            bool collision = false;
            Shape objectShape;
            Vector3 tileCenter;
            Vertex objectCenter = new Vertex( gameObject.BoundingSphere.Center.X + movement.X, gameObject.BoundingSphere.Center.Z + movement.Z);
            Circle boundingCircle = new Circle(objectCenter, gameObject.BoundingSphere.Radius + .01f);

            if (gameObject is PlayerShip && !((PlayerShip)gameObject).IsAlive())
                return;

            tileIndex = GridIndexTranslation.GetIndex( new Vector3( boundingCircle.Center.X, 0.0f, boundingCircle.Center.Y ) );

            if (tileIndex == -1)
            {
                MoveObject(gameObject, movement);
                return;
            }

            if(gameObject is PlayerShip)
                ShipTileInteraction((PlayerShip)gameObject, tileIndex);
            if (gameObject is Seeker)
                SeekerTileInteraction((Seeker)gameObject, tileIndex);

            tileCenter = GridIndexTranslation.GetLocation(tileIndex);

            switch (level.GetObjectAt(tileIndex))
            {
                //None
                case ObjectType.NONE:
                case ObjectType.PLAYER:
                    objectShape = null;
                    collision = false;
                    break;

                //Pyramid
                case ObjectType.BLUE_PYRAMID:      
                case ObjectType.CONCRETE_PYRAMID:
                case ObjectType.GREEN_PYRAMID:
                case ObjectType.PURPLE_PYRAMID:
                case ObjectType.RAINBOW_PYRAMID:
                case ObjectType.RED_PYRAMID:
                    objectShape = GetBaseOfPyramid(tileCenter);
                    collision = boundingCircle.Intersects( objectShape );
                    break;

                //Rock
                default:
                    objectShape = GetBaseOfRock(tileCenter);
                    collision = objectShape.Intersects( boundingCircle );
                    break;
            }


            if (!collision)
            {
                MoveObject(gameObject, movement);
                return;
            }

            if (gameObject is Bullet)
                BulletRunIntoObject((Bullet)gameObject, movement, tileIndex);
            else if (gameObject is PlayerShip)
                ShipRunIntoObject((PlayerShip)gameObject, movement, tileIndex);
            else if (gameObject is Seeker)
                SeekerRunIntoObject((Seeker)gameObject, movement, tileIndex);
                return;

        }

        private void ShipTileInteraction(PlayerShip ship, int tileIndex)
        {
            TerrainType type = level.GetTerrainAt(tileIndex);
            switch (type)
            {
                case TerrainType.LAVA_1:
                case TerrainType.LAVA_2:
                case TerrainType.PIT_1:
                case TerrainType.PIT_2:
                case TerrainType.PIT_3:
                case TerrainType.PIT_4:
                case TerrainType.PIT_5:
                case TerrainType.PIT_6:
                case TerrainType.PIT_7:
                case TerrainType.PIT_8:
                case TerrainType.PIT_9:
                case TerrainType.PIT_10:
                case TerrainType.PIT_11:
                case TerrainType.PIT_12:
                case TerrainType.SLIME_1:
                case TerrainType.SLIME_2:
                case TerrainType.LAVA_ANIMATED:
                case TerrainType.SLIME_ANIMATED:
                case TerrainType.PIT_ANIMATED:
                    ship.Kill();
                    serverTasks.Add(new ShipDestroyedTask(ship, level.PlayerShips.IndexOf(ship)));
                    serverTasks.Add(new TileSucksYouInTask(tileIndex, type));
                    break;
            }
        }

        private void SeekerTileInteraction(Seeker seeker, int tileIndex)
        {
            TerrainType type = level.GetTerrainAt(tileIndex);
            switch (type)
            {
                case TerrainType.LAVA_1:
                case TerrainType.LAVA_2:
                case TerrainType.PIT_1:
                case TerrainType.PIT_2:
                case TerrainType.PIT_3:
                case TerrainType.PIT_4:
                case TerrainType.PIT_5:
                case TerrainType.PIT_6:
                case TerrainType.PIT_7:
                case TerrainType.PIT_8:
                case TerrainType.PIT_9:
                case TerrainType.PIT_10:
                case TerrainType.PIT_11:
                case TerrainType.PIT_12:
                case TerrainType.LAVA_ANIMATED:
                case TerrainType.PIT_ANIMATED:
                    seeker.Kill();
                    serverTasks.Add(new SeekerDestroyedTask(seeker, level.Seekers.IndexOf(seeker)));
                    serverTasks.Add(new TileSucksYouInTask(tileIndex, type));
                    break;
            }
        }

        protected void ShipRunIntoObject( PlayerShip ship, Vector3 movement, int tileIndex )
        {
            switch (level.GetObjectAt(tileIndex))
            {
                case ObjectType.BLUE_PYRAMID:
                    serverTasks.Add(new PyramidDestroyedTask(tileIndex, ObjectType.GREEN_PYRAMID, ship));
                    MoveObject(ship, movement);
                    break;
                case ObjectType.PURPLE_PYRAMID:
                case ObjectType.RAINBOW_PYRAMID:
                case ObjectType.GREEN_PYRAMID:                    
                case ObjectType.CONCRETE_PYRAMID:
                    DeflectObject(tileIndex, GetBaseOfPyramid(GridIndexTranslation.GetLocation(tileIndex)), ship);
                    break;
                case ObjectType.RED_PYRAMID:
                    ship.Kill();
                    serverTasks.Add(new ShipDestroyedTask(ship, level.PlayerShips.IndexOf(ship)));
                    return;

                //Rock
                default:
                    DeflectObject(tileIndex, GetBaseOfRock(GridIndexTranslation.GetLocation(tileIndex)), ship);
                    return;
            }
        }

        protected void SeekerRunIntoObject(Seeker ship, Vector3 movement, int tileIndex)
        {
            switch (level.GetObjectAt(tileIndex))
            {
                case ObjectType.GREEN_PYRAMID:
                    serverTasks.Add(new PyramidDestroyedTask(tileIndex, ObjectType.GREEN_PYRAMID, ship));
                    MoveObject(ship, movement);
                    break;
                case ObjectType.BLUE_PYRAMID:
                case ObjectType.CONCRETE_PYRAMID:
                case ObjectType.RAINBOW_PYRAMID:    //i'm so crafty... TRY AND FIGURES THIS OUT!?!?!?
                case ObjectType.RED_PYRAMID:

                //Rock
                default:
                    DeflectObject(tileIndex, GetBaseOfRock(GridIndexTranslation.GetLocation(tileIndex)), ship);
                    return;
            }
        }


        protected void BulletRunIntoObject(Bullet bullet, Vector3 movement, int tileIndex)
        {
            switch (level.GetObjectAt(tileIndex))
            {
                case ObjectType.GREEN_PYRAMID:
                    lock (level.Bullets)
                    {
                        level.Bullets.Remove(bullet);
                    }
                    break;
                case ObjectType.BLUE_PYRAMID:
                    lock (level.Bullets)
                    {
                        level.Bullets.Remove(bullet);
                    }
                    break;
                case ObjectType.CONCRETE_PYRAMID:
                    serverTasks.Add( new PyramidDamagedTask( tileIndex ) );
                    //serverTasks.Add(new PyramidDestroyedTask(tileIndex, ObjectType.CONCRETE_PYRAMID, bullet));
                    lock (level.Bullets)
                    {
                        level.Bullets.Remove(bullet);
                    }
                    break;                    
                case ObjectType.PURPLE_PYRAMID:
                    lock (level.Bullets)
                    {
                        level.Bullets.Remove(bullet);
                    }
                    serverTasks.Add(new PyramidDestroyedTask(tileIndex, ObjectType.PURPLE_PYRAMID, bullet));
                    serverTasks.Add(new TurnTileIntoHoleTask( tileIndex ));
                    break;
                case ObjectType.RAINBOW_PYRAMID:
                    level.MorphTile( tileIndex );
                    BulletRunIntoObject( bullet, movement, tileIndex );
                    break;
                case ObjectType.RED_PYRAMID:
                    lock (level.Bullets)
                    {
                        level.Bullets.Remove(bullet);
                    }
                    serverTasks.Add( new PyramidDestroyedTask(tileIndex, ObjectType.RED_PYRAMID, bullet) );
                    return;

                //Rock
                default:
                    //DeflectObject(tileIndex, GetBaseOfRock(GridIndexTranslation.GetLocation(tileIndex)), bullet);
                    lock (level.Bullets)
                    {
                        level.Bullets.Remove(bullet);
                    }
                    return;
            }
        }


        public void Update()
        {
            ComputeMobileCollisionEffects();
        }


        protected void ComputeMobileCollisionEffects()
        {
            int shipIndex = 0;
            Bullet bullet, bulletA, bulletB;
            PlayerShip ship, shipA, shipB;
            Seeker seekerA, seekerB;

            //for (int i = 0; i < level.PlayerShips.Count; i++)
            //{
            //    ship = level.PlayerShips[i];

            //    if (ship == null)
            //        break;

            //    for (int j = 0; j < level.Bullets.Count; j++ )
            //    {
            //        lock (level.Bullets)
            //        {
            //            bullet = level.Bullets[j];
            //        }

            //        if (bullet == null)
            //            return;

            //        if (ship.IsAlive() && !ship.Owns(bullet) && ship.BoundingSphere.Intersects(bullet.BoundingSphere))
            //        {
            //            ship.Kill();
            //            lock (level.Bullets)
            //            {
            //                level.Bullets.Remove(bullet);
            //            }
            //            serverTasks.Add(new ShipDestroyedTask(ship, shipIndex));
            //        }
            //    }

            //    shipIndex++;
            //}


            shipIndex = 0;

            for (int i = 0; i < level.PlayerShips.Count; i++)
            {
                ship = level.PlayerShips[i];

                if (ship == null)
                    break;

                lock (level.Seekers)
                {
                    for ( int j = 0; j < level.Seekers.Count; j++ )
                    {
                        Seeker seeker = level.Seekers[j];

                        if (seeker == null)
                            return;

                        if (ship.IsAlive() && ship.BoundingSphere.Intersects(seeker.BoundingSphere))
                        {
                            ship.Kill();
                            serverTasks.Add(new ShipDestroyedTask(ship, shipIndex));
                        }
                    }
                }
                shipIndex++;
            }

            for ( int i = 0; i < level.Bullets.Count; i++ )
            {
                bullet = level.Bullets[i];

                if (bullet == null)
                    break;

                int seekerIndex = 0;
                
                for ( int j = 0; j < level.Seekers.Count; j++ )
                {
                    Seeker seeker = level.Seekers[j];

                    if (seeker == null)
                        break;

                    //float distance = ((Vector3)(bullet.BoundingSphere.Center - seeker.BoundingSphere.Center)).Length();
                    //if ( distance < 0.5f )
                    if(bullet.BoundingSphere.Intersects(seeker.BoundingSphere))
                    {
                        seeker.Kill();
                        lock (level.Bullets)
                        {
                            level.Bullets.Remove(bullet);
                        }
                        
                        serverTasks.Add(new SeekerDestroyedTask(seeker, seekerIndex));
                    }
                    seekerIndex++;
                }
            }
            

            for (int i = 0; i < level.Bullets.Count; i++)
            {

                for (int j = i + 1; j < level.Bullets.Count; j++)
                {
                    bulletA = level.Bullets[i];
                    bulletB = level.Bullets[j];

                    if (bulletA != null && bulletB != null && bulletA != bulletB && bulletA.BoundingSphere.Intersects(bulletB.BoundingSphere))
                    {
                        //Collide(bulletA, bulletB);
                    }
                }
            }

            for (int i = 0; i < level.PlayerShips.Count; i++)
            {
                for (int j = i + 1; j < level.PlayerShips.Count; j++)
                {
                    shipA = level.PlayerShips[i];
                    shipB = level.PlayerShips[j];

                    if ( shipA != null && shipB != null && shipA.IsAlive() && shipB.IsAlive() && shipA != shipB && shipA.BoundingSphere.Intersects(shipB.BoundingSphere))
                    {
                        Collide(shipA, shipB);
                    }
                }
            }

            for (int i = 0; i < level.Seekers.Count; i++)
            {
                for (int j = i + 1; j < level.Seekers.Count; j++)
                {
                    seekerA = level.Seekers[i];
                    seekerB = level.Seekers[j];

                    if (seekerA != null && seekerB != null && seekerA != seekerB && seekerA.BoundingSphere.Intersects(seekerB.BoundingSphere))
                    {
                        Collide(seekerA, seekerB);
                    }
                }
            }

        }



        private void DeflectObject(int tileIndex, Shape objectShape, GameObject ship)
        {
            Vector3 deflectVector;
            float xdeflect = 0.01f;
            float zdeflect = 0.01f;

            if (ship.Location.X < objectShape.GetBoundingCircle().Center.X)
                xdeflect *= -1;
            if (ship.Location.Z < objectShape.GetBoundingCircle().Center.Y)
                zdeflect *= -1;

            deflectVector = new Vector3(xdeflect, 0, zdeflect);

            ship.Location += deflectVector;

            /*
            Edge edge;
            float lengthFactor;
            Vertex newShipCenter;
            Shape shipShape = GetCircleAroundShip(ship);
            Vertex shipCenter = shipShape.GetBoundingCircle().Center;
            Vertex objectCenter = objectShape.GetBoundingCircle().Center;

            edge = new Edge(shipCenter, objectCenter );

            lengthFactor = (shipShape.GetBoundingCircle().Radius + objectShape.GetBoundingCircle().Radius)/edge.Length;

            newShipCenter = new Vertex();

            if (0.001f * lengthFactor > objectShape.GetBoundingCircle().Radius)
            {
                newShipCenter.X = objectCenter.X + (lengthFactor * (shipCenter.X - objectCenter.X));
                newShipCenter.Y = objectCenter.Y + (lengthFactor * (shipCenter.Y - objectCenter.Y));
            }
            else
            {
                newShipCenter.X = objectCenter.X - objectShape.GetBoundingCircle().Radius;
                newShipCenter.Y = objectCenter.Y - objectShape.GetBoundingCircle().Radius;
            }

            ship.Location = new Vector3(newShipCenter.X, 0.0f, newShipCenter.Y);
            */
        }

        protected Circle GetCircleAroundShip( GameObject ship )
        {
            Vertex center = new Vertex(ship.BoundingSphere.Center.X, ship.BoundingSphere.Center.Z);

            return new Circle( center, ship.BoundingSphere.Radius);
        }

        protected Shape GetBaseOfPyramid(Vector3 centerOfTile)
        {
            Vertex center = new Vertex(centerOfTile.X, centerOfTile.Z);

            float radius = .275f;//.375f;

            return new Circle(center, radius);



            /*List<Vertex> vertices = new List<Vertex>();

            vertices.Add(new Vertex(centerOfTile.X + 1.0f, centerOfTile.Z - 1.0f ));
            vertices.Add(new Vertex(centerOfTile.X + 1.0f, centerOfTile.Z + 1.0f));
            vertices.Add(new Vertex(centerOfTile.X - 1.0f, centerOfTile.Z + 1.0f));            
            vertices.Add(new Vertex(centerOfTile.X - 1.0f, centerOfTile.Z - 1.0f));

            //vertices.Add(new Vertex(0.0f + centerOfTile.X, -0.5f + centerOfTile.Z));
            //vertices.Add(new Vertex(0.5f + centerOfTile.X, 0.0f + centerOfTile.Z));
            //vertices.Add(new Vertex(0.0f + centerOfTile.X, 0.5f + centerOfTile.Z));
            //vertices.Add(new Vertex(-0.5f + centerOfTile.X, 0.0f + centerOfTile.Z));
            
            return new Polygon( vertices );*/
        }

        protected Shape GetBaseOfRock(Vector3 centerOfTile)
        {
            Vertex center = new Vertex(centerOfTile.X, centerOfTile.Z);

            float radius = .75f;

            return new Circle(center, radius);


/*
            Polygon polygon1, polygon2;
            ComplexShape baseOfRock;
            List<Vertex> vertices1, vertices2;

            vertices1 = new List<Vertex>();
            vertices2 = new List<Vertex>();

            vertices1.Add(new Vertex(0.0f + centerOfTile.X, -0.866f + centerOfTile.Z));
            vertices1.Add(new Vertex(0.866f + centerOfTile.X, 0.0f + centerOfTile.Z));
            vertices1.Add(new Vertex(0.0f + centerOfTile.X, 0.866f + centerOfTile.Z));
            vertices1.Add(new Vertex(-0.866f + centerOfTile.X, 0.0f + centerOfTile.Z));

            polygon1 = new Polygon(vertices1);

            vertices2.Add(new Vertex(-.433f + centerOfTile.X, -0.433f + centerOfTile.Z));
            vertices2.Add(new Vertex(0.433f + centerOfTile.X, -0.433f + centerOfTile.Z));
            vertices2.Add(new Vertex(0.433f + centerOfTile.X, 0.433f + centerOfTile.Z));
            vertices2.Add(new Vertex(-0.433f + centerOfTile.X, 0.433f + centerOfTile.Z));

            polygon2 = new Polygon(vertices2);

            baseOfRock = new ComplexShape(polygon1);

            baseOfRock.And(polygon2);

            return polygon1;
 */ 
        }


        //This should make them bounce
        protected void Collide(GameObject ship1, GameObject ship2)
        {
            // Port: safety net. MonoGame treats NaN positions as overlapping (XNA didn't), and
            // this loop then never ended, freezing the physics thread. Cap it.
            int guard = 0;
            while (((ship1 != null && ship1 != null) && (ship1.BoundingSphere.Intersects(ship2.BoundingSphere))))
            {
                if (++guard > 5000)
                    break;
                float xdeflect = 0.01f;
                float zdeflect = 0.01f;

                if (ship1.Location.X < ship2.Location.X)
                    xdeflect *= -1;
                if (ship1.Location.Z < ship2.Location.Z)
                    zdeflect *= -1;

                Vector3 deflectVector = new Vector3(xdeflect, 0, zdeflect);
                ship1.Location += deflectVector;
                ship2.Location += -deflectVector;
            }
        }


        internal void Stop()
        {
            this.stopped = true;
        }
    }
}
