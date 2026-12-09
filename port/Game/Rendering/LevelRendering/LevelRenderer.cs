using System;
using System.Collections.Generic;
using System.Text;
using LevelGridLibrary;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using IceBreaker.Seekers;

namespace IceBreaker.Rendering.LevelRendering
{
    public class TileMovementInformation
    {
        public Vector3 Location;
        public Vector3 Movement;

        public TileMovementInformation(Vector3 location, Vector3 movement)
        {
            Location = location;
            Movement = movement;
        }
    }

    public class LevelRenderer : GameComponent3D
    {
        Level level;
        Camera viewpoint;
        Dictionary<TerrainType, AnimatedTexture> textureDictionary;
        Dictionary<TerrainModelType, Model> terrainModelDictionary;
        Dictionary<ObjectType, AnimatedTexture> objectTextureDictionary;
        Dictionary<ObjectType, Model> objectModelDictionary;
        Dictionary<SeekerType, Model> seekerModelDictionary;
        Dictionary<SeekerType, AnimatedTexture> seekerTextureDictionary;

        Point[] permanentWastelandTiles;
        List<Point> transientWastelandTiles = new List<Point>();
        Dictionary<Point, TileMovementInformation> tiles = new Dictionary<Point, TileMovementInformation>();
        Dictionary<ObjectType, Effect> objectEffects;
        //Model bulletModel;

        public LevelRenderer(
            Dictionary<TerrainType, AnimatedTexture> textureDictionary,
            Dictionary<TerrainModelType, Model> terrainModelDictionary,
            Dictionary<ObjectType, AnimatedTexture> objectTextureDictionary,
            Dictionary<ObjectType, Model> objectModelDictionary,
            Dictionary<ObjectType, Effect> objectEffects,
            Dictionary<SeekerType, Model> seekerModelDictionary,
            Dictionary<SeekerType, AnimatedTexture> seekerTextureDictionary
            //, Model bulletModel
            )
        {
            this.textureDictionary = textureDictionary;
            this.terrainModelDictionary = terrainModelDictionary;
            this.objectTextureDictionary = objectTextureDictionary;
            this.objectModelDictionary = objectModelDictionary;
            this.objectEffects = objectEffects;
            this.seekerModelDictionary = seekerModelDictionary;
            this.seekerTextureDictionary = seekerTextureDictionary;
            //this.bulletModel = bulletModel;

            GeneratePermanentWastelandLocations();
        }

        private void GeneratePermanentWastelandLocations()
        {
            int totalRows = 14;
            int totalColumns = 14;

            List<Point> locations = new List<Point>();

            locations.Add(new Point(-1, -2));
            locations.Add(new Point(-1, -1));
            locations.Add(new Point(-1, 0));
            locations.Add(new Point(-1, +1));
            locations.Add(new Point(-1, +2));
            locations.Add(new Point(-1, +3));
            locations.Add(new Point(-1, +4));
            locations.Add(new Point(-1, +5));
            locations.Add(new Point(-1, +6));
            locations.Add(new Point(-1, +7));
            locations.Add(new Point(-1, +8));
            locations.Add(new Point(-1, +9));
            locations.Add(new Point(-1, +10));
            locations.Add(new Point(-1, +11));
            locations.Add(new Point(-1, +12));
            locations.Add(new Point(-1, +13));
            locations.Add(new Point(-1, +14));
            locations.Add(new Point(-1, +15));


            for (int row = 0; row < totalRows; row++)
            {
                locations.Add(new Point(row, -2));
                locations.Add(new Point(row, -1));
                locations.Add(new Point(row, totalColumns));
                locations.Add(new Point(row, totalColumns + 1));
            }

            locations.Add(new Point(14, -2));
            locations.Add(new Point(14, -1));
            locations.Add(new Point(14, 0));
            locations.Add(new Point(14, +1));
            locations.Add(new Point(14, +2));
            locations.Add(new Point(14, +3));
            locations.Add(new Point(14, +4));
            locations.Add(new Point(14, +5));
            locations.Add(new Point(14, +6));
            locations.Add(new Point(14, +7));
            locations.Add(new Point(14, +8));
            locations.Add(new Point(14, +9));
            locations.Add(new Point(14, +10));
            locations.Add(new Point(14, +11));
            locations.Add(new Point(14, +12));
            locations.Add(new Point(14, +13));
            locations.Add(new Point(14, +14));
            locations.Add(new Point(14, +15));



            permanentWastelandTiles = locations.ToArray();
        }

        public Camera Camera
        {
            get
            {
                return viewpoint;
            }
            set
            {
                viewpoint = value;
            }
        }

        public Level Level
        {
            get
            {
                return level;
            }
            set
            {
                this.level = value;
            }
        }

        public void RenderLevel(Level level, int playerNumber)
        {
            viewpoint.Target = level.PlayerShips[playerNumber];

            Random random = new Random();
            for (int index = 0; index < LevelDescription.TOTAL_TILES; index++)
            {
                TerrainType terrain = level.GetTerrainAt(index);
                Model model = terrainModelDictionary[GetType(terrain)];
                Vector3 location = GetLocation(index);
                AnimatedTexture texture = textureDictionary[terrain];

                RenderTile(model, texture, location, viewpoint);

                ObjectType objectType = level.GetObjectAt(index);

                if (objectType == ObjectType.NONE)
                    continue;

                Model objectModel = objectModelDictionary[objectType];
                Vector3 objectLocation = GetLocation(index);
                AnimatedTexture objectTexture = objectTextureDictionary[objectType];

                RenderObject(objectModel, objectTexture, objectLocation, viewpoint);
            }

            Effect playerEffect = objectEffects[ObjectType.PLAYER];
            for (int playerIndex = 0; playerIndex < level.PlayerShips.Count; playerIndex++)
            {
                if (!level.PlayerShips[playerIndex].IsAlive())
                    continue;
                RenderPlayer(objectModelDictionary[ObjectType.PLAYER],
                    
                    objectTextureDictionary[ObjectType.PURPLE_PYRAMID],
                    level.PlayerShips[playerIndex].Location,
                    viewpoint,
                    level.PlayerShips[playerIndex].Angle);
            }

            RenderWasteland(level, viewpoint);
            RenderBullets(level, viewpoint);
            RenderSeekers(level, viewpoint);
        }

        private void RenderSeekers(Level level, Camera viewpoint)
        {
            lock (level.Seekers)
            {
                foreach (Seeker seeker in level.Seekers)
                {
                    RenderSeeker(seekerModelDictionary[seeker.Type], seekerTextureDictionary[seeker.Type], seeker.Location, viewpoint, seeker.Angle);
                }
            }
        }

        public void RenderSeeker(Model model, AnimatedTexture texture, Vector3 location, Camera camera, float angle)
        {
            foreach (ModelMesh mesh in model.Meshes)
            {
                foreach (BasicEffect effect in mesh.Effects)
                {
                    effect.Texture = texture.GetCurrentTexture();
                    effect.TextureEnabled = Xna2Compat.HasTextureCoordinates(mesh);   // port: was true (see Xna2Compat)
                    EnableLighting(effect);
                    effect.World = Matrix.CreateRotationY(angle + MathHelper.Pi) * Matrix.CreateTranslation(location);
                    effect.View = camera.ViewMatrix;
                    effect.Projection = camera.ProjectionMatrix;
                }
                mesh.Draw();
            }
        }
        

        private void RenderBullets(Level level, Camera viewpoint)
        {
            lock (level.Bullets)
            {
                foreach (Bullet bullet in level.Bullets)
                {
                    RenderBullet(objectModelDictionary[ObjectType.BULLET], bullet.Location, viewpoint);
                }
            }
        }

        private void RenderWasteland(Level level, Camera viewpoint)
        {
            float cellSize = 2;
            float distance = (float)(cellSize * Math.Sqrt(2));
            TerrainType type = level.WastelandType;

            Model objectModel = terrainModelDictionary[GetType(type)];
            AnimatedTexture objectTexture = textureDictionary[type];

            foreach (Point point in permanentWastelandTiles)
            {
                Vector3 location = GetLocation(distance, point.X, point.Y);

                RenderTile(objectModel, objectTexture, location, viewpoint);
            }

            transientWastelandTiles = new List<Point>();
            foreach(GameObject gameObject in level.PlayerShips)
                transientWastelandTiles.AddRange(CollectWastelandTiles(level, gameObject));
            

            List<Point> temp = new List<Point>();

            foreach (Point point in transientWastelandTiles)
            {
                if (point.X < -1 || point.X >= 15 || point.Y < -2 || point.Y >= 16)
                    temp.Add(point);
            }

            transientWastelandTiles = temp;

            for (int index = 0; index < transientWastelandTiles.Count; index++)
            {
                float steps = 20 + random.Next(10);
                Vector3 initialOffset = GenerateStartingVector();
                Vector3 movement = -initialOffset / steps;

                Vector3 location = GetLocation(distance, transientWastelandTiles[index].X, transientWastelandTiles[index].Y) + initialOffset;

                if (!tiles.ContainsKey(transientWastelandTiles[index]))
                    tiles.Add(transientWastelandTiles[index],
                        new TileMovementInformation(location, movement));
            }

            Dictionary<Point, TileMovementInformation> fixes = new Dictionary<Point, TileMovementInformation>();

            foreach (Point point in tiles.Keys)
            {
                if (transientWastelandTiles.Contains(point))
                {
                    fixes[point] = new TileMovementInformation(tiles[point].Location + tiles[point].Movement, tiles[point].Movement);
                    if (fixes[point].Location.Y > 0)
                        fixes[point] = new TileMovementInformation(GetLocation(distance, point.X, point.Y), tiles[point].Movement);
                }
                else
                {
                    fixes[point] = new TileMovementInformation(tiles[point].Location - tiles[point].Movement, tiles[point].Movement);
                }
            }

            tiles = fixes;
            List<Point> removed = new List<Point>();

            foreach (Point point in tiles.Keys)
            {
                if (tiles[point].Location.Y < -10)
                    removed.Add(point);
            }

            foreach (Point point in removed)
            {
                tiles.Remove(point);
            }

            foreach (TileMovementInformation location in tiles.Values)
            {
                RenderTile(objectModel, objectTexture, location.Location, viewpoint);
            }

        }

        private List<Point> CollectWastelandTiles(Level level, GameObject gameObject)
        {
            List<Point> tiles = new List<Point>();
            Point pos = GetRowAndColumn(gameObject.Location);

            if ((pos.Y >= 0 && pos.Y % 2 == 1))
            {
                tiles.Add(new Point(pos.X - 0, pos.Y - 2));
                tiles.Add(new Point(pos.X - 1, pos.Y - 1));
                tiles.Add(new Point(pos.X - 1, pos.Y + 0));
                tiles.Add(new Point(pos.X - 1, pos.Y + 1));
                tiles.Add(new Point(pos.X - 0, pos.Y - 1));
                tiles.Add(new Point(pos.X - 0, pos.Y + 0));
                tiles.Add(new Point(pos.X + 0, pos.Y + 1));
                tiles.Add(new Point(pos.X + 0, pos.Y + 2));
                tiles.Add(new Point(pos.X + 1, pos.Y + 0));
            }
            else if (pos.Y >= 0)
            {
                tiles.Add(new Point(pos.X - 1, pos.Y - 0));
                tiles.Add(new Point(pos.X - 0, pos.Y - 1));
                tiles.Add(new Point(pos.X - 0, pos.Y + 0));
                tiles.Add(new Point(pos.X - 0, pos.Y + 1));
                tiles.Add(new Point(pos.X - 0, pos.Y + 2));
                tiles.Add(new Point(pos.X - 0, pos.Y - 2));
                tiles.Add(new Point(pos.X + 1, pos.Y - 1));
                tiles.Add(new Point(pos.X + 1, pos.Y + 0));
                tiles.Add(new Point(pos.X + 1, pos.Y + 1));
            }
            else if (pos.Y % 2 == 0)
            {
                tiles.Add(new Point(pos.X - 1, pos.Y - 0));
                tiles.Add(new Point(pos.X - 0, pos.Y - 1));
                tiles.Add(new Point(pos.X - 0, pos.Y + 0));
                tiles.Add(new Point(pos.X - 0, pos.Y + 1));
                tiles.Add(new Point(pos.X - 0, pos.Y + 2));
                tiles.Add(new Point(pos.X - 0, pos.Y - 2));
                tiles.Add(new Point(pos.X + 1, pos.Y - 1));
                tiles.Add(new Point(pos.X + 1, pos.Y + 0));
                tiles.Add(new Point(pos.X + 1, pos.Y + 1));
            }
            else
            {
                tiles.Add(new Point(pos.X - 1, pos.Y - 0));
                tiles.Add(new Point(pos.X - 0, pos.Y - 1));
                tiles.Add(new Point(pos.X - 0, pos.Y + 0));
                tiles.Add(new Point(pos.X - 0, pos.Y + 1));
                tiles.Add(new Point(pos.X - 0, pos.Y + 2));
                tiles.Add(new Point(pos.X - 0, pos.Y - 2));
                tiles.Add(new Point(pos.X - 1, pos.Y - 1));
                tiles.Add(new Point(pos.X + 1, pos.Y + 0));
                tiles.Add(new Point(pos.X - 1, pos.Y + 1));
            }

            return tiles;
        }

        private Random random = new Random();

        private Vector3 GenerateStartingVector()
        {
            float range = 5;
            return new Vector3(
                MathHelper.Lerp(-range, range, (float)random.NextDouble()),
                -10,
                MathHelper.Lerp(-range, range, (float)random.NextDouble()));
        }

        private TerrainModelType GetType(TerrainType terrain)
        {
            switch (terrain)
            {
                case TerrainType.PIT_1:
                case TerrainType.PIT_2:
                case TerrainType.PIT_3:
                case TerrainType.PIT_4:
                case TerrainType.PIT_5:
                case TerrainType.PIT_6:
                case TerrainType.PIT_7:
                case TerrainType.PIT_8:
                case TerrainType.PIT_9:
                    return TerrainModelType.PIT1;
                case TerrainType.PIT_10:
                case TerrainType.PIT_11:
                case TerrainType.PIT_12:
                case TerrainType.PIT_ANIMATED:
                    return TerrainModelType.PIT2;
                default:
                    return TerrainModelType.FLAT;
            }
        }

        // There's probably a better way to do this, rather than calculating
        // this every time.  Perhaps I'll put it in a dictionary as well.
        // Aren't dictionaries fun?
        public static Vector3 GetLocation(int index)
        {
            float cellSize = 2;
            float distance = (float)(cellSize * Math.Sqrt(2));
            int row = index / 14;
            int column = index % 14;

            return GetLocation(distance, row, column);
        }

        private static Vector3 GetLocation(float distance, int row, int column)
        {
            Vector3 location = new Vector3();

            if (column % 2 == 0)
            {
                location.X = column * distance / 2;
                location.Z = row * distance;
            }
            else
            {
                location.X = distance / 2 + ((column - 1) * distance / 2);
                location.Z = distance / 2 + ((row - 1) * distance);
            }

            return location;
        }

        private Point GetRowAndColumn(Vector3 location)
        {
            float cellSize = 2;
            float distance = (float)(cellSize * Math.Sqrt(2));
            float halfDistance = distance / 2f;

            int column = (int)(location.X / halfDistance);

            if (column % 2 == 0)
            {
                return new Point((int)(Math.Round(location.Z / distance)), (int)(location.X / halfDistance + (location.X > 0 ? 0.5f : -0.5f)));
            }
            else
            {
                return new Point((int)(Math.Round(location.Z / distance + 0.5f)), (int)(location.X / halfDistance + (location.X > 0 ? 0.5f : -0.5f)));
            }
        }


        public void RenderTile(Model model, AnimatedTexture texture, Vector3 location, Camera camera)
        {
            foreach (ModelMesh mesh in model.Meshes)
            {
                foreach (BasicEffect effect in mesh.Effects)
                {
                    effect.Texture = texture.GetCurrentTexture();
                    EnableLighting(effect);
                    effect.World = Matrix.CreateRotationY(MathHelper.ToRadians(45)) * Matrix.CreateTranslation(location);
                    effect.View = camera.ViewMatrix;
                    effect.Projection = camera.ProjectionMatrix;
                }
                mesh.Draw();
            }
        }

        public void RenderPlayer(Model model, AnimatedTexture texture, Vector3 location, Camera camera, float angle)
        {
            foreach (ModelMesh mesh in model.Meshes)
            {
                foreach (BasicEffect effect in mesh.Effects)
                {
                    effect.Texture = texture.GetCurrentTexture();
                    effect.TextureEnabled = Xna2Compat.HasTextureCoordinates(mesh);   // port: was true (see Xna2Compat)
                    EnableLighting(effect);
                    effect.World = Matrix.CreateRotationY(angle + MathHelper.Pi) * Matrix.CreateTranslation(location);
                    effect.View = camera.ViewMatrix;
                    effect.Projection = camera.ProjectionMatrix;
                }
                mesh.Draw();
            }
        }

        public void RenderObject(Model model, AnimatedTexture texture, Vector3 location, Camera camera)
        {
            foreach (ModelMesh mesh in model.Meshes)
            {
                foreach (BasicEffect effect in mesh.Effects)
                {
                    effect.Texture = texture.GetCurrentTexture();
                    effect.TextureEnabled = Xna2Compat.HasTextureCoordinates(mesh);   // port: was true (see Xna2Compat)
                    EnableLighting(effect);
                    effect.World = Matrix.CreateTranslation(location);
                    effect.View = camera.ViewMatrix;
                    effect.Projection = camera.ProjectionMatrix;
                }
                mesh.Draw();
            }
        }

        public void RenderBullet(Model model, Vector3 location, Camera camera)
        {
            foreach (ModelMesh mesh in model.Meshes)
            {
                foreach (BasicEffect effect in mesh.Effects)
                {
                    effect.TextureEnabled = Xna2Compat.HasTextureCoordinates(mesh);   // port: was true (see Xna2Compat)
                    EnableLighting(effect);
                    effect.World = Matrix.CreateTranslation(location);
                    effect.View = camera.ViewMatrix;
                    effect.Projection = camera.ProjectionMatrix;
                }
                mesh.Draw();
            }
        }

        private void EnableLighting(BasicEffect effect)
        {
            effect.EnableDefaultLighting();
            effect.SpecularColor = new Color(50, 50, 50).ToVector3();
        }

        public override void Update()
        {
            this.Camera.Update();
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            RenderLevel(level, 0);
        }

        public override BoundingSphere[] Spheres
        {
            get 
            {
                return new BoundingSphere[0];
            }
        }
    }
}
