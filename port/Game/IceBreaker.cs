using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using LevelGridLibrary;
using IceBreaker.Backgrounds;
using System.Threading;
using IceBreaker.Rendering;
using IceBreaker.Cursor;
using IceBreaker.Rendering.LevelRendering;
using IceBreaker.CameraController;
using IceBreaker.Engine;
using IceBreaker.Initialization;
using IceBreaker.Seekers;
using IceBreaker.PlayerInput;

namespace IceBreaker
{
    /// <summary>
    /// This is the main type for your game
    /// </summary>
    public class IceBreaker : Microsoft.Xna.Framework.Game
    {
        int totalPlayers = 1;
        string text = "start";
        ServerEngine engine;
        GraphicsDeviceManager graphics;
        SpriteBatch spriteBatch;
        GameState gameState = GameState.PRE_LOADING;
        GameType gameType = GameType.COOPERATIVE;
        Texture2D loadingImage;
        Texture2D logo;
        Texture2D mouseIcon;
        //<><><> turned this over
        CenteredSprite title;
        CenteredSprite loading;
        SpriteFont loadingFont;
        SpriteFont loadingFont2;
        Vector2 mouseLocation = new Vector2(50, 50);
        Model pyramid;
        MenuItem[] menuObjects;
        Dictionary<TerrainType, AnimatedTexture> textureDictionary;
        Dictionary<TerrainModelType, Model> terrainModelDictionary;
        Dictionary<ObjectType, AnimatedTexture> objectTextureDictionary;
        Dictionary<ObjectType, Model> objectModelDictionary;
        Dictionary<ObjectType, Effect> objectEffectDictionary;
        LevelRenderer levelRenderer;
        List<LoadingDot> loadingDots;
        Texture2D loadingDotInactive;
        Texture2D loadingDotActive;
        PlayerMonitor monitor;
        int frameCount = 0;
        int frameRate = 0;
        TimeSpan elapsedTime;

        float loadingDotFrame = 0.0f;
        int currentLevel = -1;

        Camera levelCamera;
        Camera player1Camera;
        Camera player2Camera;
        Camera player3Camera;
        Camera player4Camera;

        bool levelLoaded = false;

        OptionsActionListener optionsActionListener;
        InGameActionListener inGameActionListener;
        CreditsActionListener creditsActionListener;
        DemoActionListener demoActionListener;
        LevelGridActionListener levelGridActionListener;
        PlayerSetupActionListener playerSetupListener;
        RandomLevelActionListener randomLevelActionListener;

        Cursor.Cursor cursor;

        Scene menuScene;
        Scene creditsScene;
        Scene optionsScene;
        Scene levelGridScene;
        Scene playerSetupScene;
        Scene gameTypeScene;
        Scene demoScene;
        Scene inGameScene;
        Scene levelPreviewScene;

        private bool cycle = true;

        private KeyboardState oldKeyboardState = Keyboard.GetState();
        private GamePadState oldPlayerOneState = GamePad.GetState(PlayerIndex.One);
        private GamePadState oldPlayerTwoState = GamePad.GetState(PlayerIndex.Two);
        private GamePadState oldPlayerThreeState = GamePad.GetState(PlayerIndex.Three);
        private GamePadState oldPlayerFourState = GamePad.GetState(PlayerIndex.Four);

        private KeyboardState newKeyboardState = Keyboard.GetState();
        private GamePadState newPlayerOneState = GamePad.GetState(PlayerIndex.One);
        private GamePadState newPlayerTwoState = GamePad.GetState(PlayerIndex.Two);
        private GamePadState newPlayerThreeState = GamePad.GetState(PlayerIndex.Three);
        private GamePadState newPlayerFourState = GamePad.GetState(PlayerIndex.Four);

        public IceBreaker()
        {
            graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";

            graphics.PreparingDeviceSettings += new EventHandler<PreparingDeviceSettingsEventArgs>(graphics_PreparingDeviceSettings);

            SetupWindow();
            SetupActionListeners();
        }

        /// <summary>
        /// Sets up each of the action listeners appropriately
        /// </summary>
        private void SetupActionListeners()
        {
            optionsActionListener = new OptionsActionListener(this);
            inGameActionListener = new InGameActionListener(this);
            creditsActionListener = new CreditsActionListener(this);
            demoActionListener = new DemoActionListener(this);
            playerSetupListener = new PlayerSetupActionListener(this);
            levelGridActionListener = new LevelGridActionListener(this);
            randomLevelActionListener = new RandomLevelActionListener(this);
        }

        /// <summary>
        /// The current game state
        /// </summary>
        public GameState GameState
        {
            get
            {
                return gameState;
            }
            set
            {
                gameState = value;
            }
        }

        /// <summary>
        /// The type of game that is supposed to be used when starting a new level
        /// </summary>
        public GameType GameType
        {
            get
            {
                return gameType;
            }
            set
            {
                gameType = value;
            }
        }

        /// <summary>
        /// The total number of players that are supposed to be in the game
        /// </summary>
        public int TotalPlayers
        {
            get
            {
                return totalPlayers;
            }
            set
            {
                totalPlayers = value;
                SetupCameras();
            }
        }

        /// <summary>
        /// Sets up the current level to be the requested level, and adds players as
        /// previously set up.
        /// </summary>
        /// <param name="level">the number of the level</param>
        public void SetLevel(int level)
        {
            currentLevel = level;
            engine.SetLevel(level, monitor.GetPlayers(TotalPlayers));
            levelRenderer.Level = engine.GetLevel();
        }

        /// <summary>
        /// Sets up the current level with a requested level number and player list
        /// </summary>
        /// <param name="level"></param>
        /// <param name="players"></param>
        public void SetLevel(int level, IPlayer[] players)
        {
            currentLevel = level;
            engine.SetLevel(level, players);
            levelRenderer.Level = engine.GetLevel();
        }

        /// <summary>
        /// Port (2026-12): the number of levels in the loaded level set, so the demo mode
        /// doesn't assume the original set's 150.
        /// </summary>
        public int TotalLevels
        {
            get { return engine.GetLevelGrid().Levels.Count; }
        }

        /// <summary>
        /// The function called on the event graphics.PreparingDeviceSettings
        /// Prevents the graphics.setRenderTarget from ruining things. 
        /// </summary>
        void graphics_PreparingDeviceSettings(object sender, PreparingDeviceSettingsEventArgs e)
        {
            e.GraphicsDeviceInformation.PresentationParameters.RenderTargetUsage = RenderTargetUsage.PreserveContents;
            return;
        }

        private void SetupObjectModelDictionary()
        {
            objectModelDictionary = new Dictionary<ObjectType, Model>();
            objectModelDictionary.Add(ObjectType.BLUE_PYRAMID, Content.Load<Model>("Models/pyramid"));
            objectModelDictionary.Add(ObjectType.CONCRETE_PYRAMID, Content.Load<Model>("Models/pyramid"));
            objectModelDictionary.Add(ObjectType.GREEN_PYRAMID, Content.Load<Model>("Models/pyramid"));
            objectModelDictionary.Add(ObjectType.PURPLE_PYRAMID, Content.Load<Model>("Models/pyramid"));
            objectModelDictionary.Add(ObjectType.RAINBOW_PYRAMID, Content.Load<Model>("Models/pyramid"));
            objectModelDictionary.Add(ObjectType.RED_PYRAMID, Content.Load<Model>("Models/pyramid"));
            objectModelDictionary.Add(ObjectType.ROCK_1, Content.Load<Model>("Models/rock"));
            objectModelDictionary.Add(ObjectType.ROCK_2, Content.Load<Model>("Models/rock"));
            objectModelDictionary.Add(ObjectType.ROCK_3, Content.Load<Model>("Models/rock"));
            objectModelDictionary.Add(ObjectType.ROCK_4, Content.Load<Model>("Models/rock"));
            objectModelDictionary.Add(ObjectType.ROCK_5, Content.Load<Model>("Models/rock"));
            objectModelDictionary.Add(ObjectType.ROCK_6, Content.Load<Model>("Models/rock"));
            objectModelDictionary.Add(ObjectType.ROCK_7, Content.Load<Model>("Models/rock"));
            objectModelDictionary.Add(ObjectType.ROCK_8, Content.Load<Model>("Models/rock"));
            objectModelDictionary.Add(ObjectType.ROCK_9, Content.Load<Model>("Models/rock"));
            objectModelDictionary.Add(ObjectType.ROCK_10, Content.Load<Model>("Models/rock"));
            objectModelDictionary.Add(ObjectType.ROCK_11, Content.Load<Model>("Models/rock"));
            objectModelDictionary.Add(ObjectType.ROCK_12, Content.Load<Model>("Models/rock"));
            objectModelDictionary.Add(ObjectType.PLAYER, Content.Load<Model>("Models/ship"));
            objectModelDictionary.Add(ObjectType.BULLET, Content.Load<Model>("Models/bullet"));
        }

        private void SetupObjectTextureDictionary()
        {
            objectTextureDictionary = new Dictionary<ObjectType, AnimatedTexture>();

            objectTextureDictionary.Add(ObjectType.BLUE_PYRAMID, new AnimatedTexture());
            objectTextureDictionary[ObjectType.BLUE_PYRAMID].Load("Images/Pyramid Textures/blue", Content);
            objectTextureDictionary.Add(ObjectType.CONCRETE_PYRAMID, new AnimatedTexture());
            objectTextureDictionary[ObjectType.CONCRETE_PYRAMID].Load("Images/Pyramid Textures/concrete", Content);
            objectTextureDictionary.Add(ObjectType.GREEN_PYRAMID, new AnimatedTexture());
            objectTextureDictionary[ObjectType.GREEN_PYRAMID].Load("Images/Pyramid Textures/green", Content);
            objectTextureDictionary.Add(ObjectType.PURPLE_PYRAMID, new AnimatedTexture());
            objectTextureDictionary[ObjectType.PURPLE_PYRAMID].Load("Images/Pyramid Textures/purple", Content);
            objectTextureDictionary.Add(ObjectType.RAINBOW_PYRAMID, new AnimatedTexture(16, 4));
            objectTextureDictionary[ObjectType.RAINBOW_PYRAMID].Load("Images/Pyramid Textures/rainbow/rainbow", Content);
            objectTextureDictionary.Add(ObjectType.RED_PYRAMID, new AnimatedTexture());
            objectTextureDictionary[ObjectType.RED_PYRAMID].Load("Images/Pyramid Textures/red", Content);
            objectTextureDictionary.Add(ObjectType.ROCK_1, new AnimatedTexture());
            objectTextureDictionary[ObjectType.ROCK_1].Load("Images/Pyramid Textures/concrete", Content);
            objectTextureDictionary.Add(ObjectType.ROCK_2, new AnimatedTexture());
            objectTextureDictionary[ObjectType.ROCK_2].Load("Images/Pyramid Textures/concrete", Content);
            objectTextureDictionary.Add(ObjectType.ROCK_3, new AnimatedTexture());
            objectTextureDictionary[ObjectType.ROCK_3].Load("Images/Pyramid Textures/concrete", Content);
            objectTextureDictionary.Add(ObjectType.ROCK_4, new AnimatedTexture());
            objectTextureDictionary[ObjectType.ROCK_4].Load("Images/Pyramid Textures/concrete", Content);
            objectTextureDictionary.Add(ObjectType.ROCK_5, new AnimatedTexture());
            objectTextureDictionary[ObjectType.ROCK_5].Load("Images/Pyramid Textures/concrete", Content);
            objectTextureDictionary.Add(ObjectType.ROCK_6, new AnimatedTexture());
            objectTextureDictionary[ObjectType.ROCK_6].Load("Images/Pyramid Textures/concrete", Content);
            objectTextureDictionary.Add(ObjectType.ROCK_7, new AnimatedTexture());
            objectTextureDictionary[ObjectType.ROCK_7].Load("Images/Pyramid Textures/concrete", Content);
            objectTextureDictionary.Add(ObjectType.ROCK_8, new AnimatedTexture());
            objectTextureDictionary[ObjectType.ROCK_8].Load("Images/Pyramid Textures/concrete", Content);
            objectTextureDictionary.Add(ObjectType.ROCK_9, new AnimatedTexture());
            objectTextureDictionary[ObjectType.ROCK_9].Load("Images/Pyramid Textures/concrete", Content);
            objectTextureDictionary.Add(ObjectType.ROCK_10, new AnimatedTexture());
            objectTextureDictionary[ObjectType.ROCK_10].Load("Images/Pyramid Textures/concrete", Content);
            objectTextureDictionary.Add(ObjectType.ROCK_11, new AnimatedTexture());
            objectTextureDictionary[ObjectType.ROCK_11].Load("Images/Pyramid Textures/concrete", Content);
            objectTextureDictionary.Add(ObjectType.ROCK_12, new AnimatedTexture());
            objectTextureDictionary[ObjectType.ROCK_12].Load("Images/Pyramid Textures/concrete", Content);
        }

        private void SetupTerrainModelDictionary()
        {
            terrainModelDictionary = new Dictionary<TerrainModelType, Model>();
            terrainModelDictionary.Add(TerrainModelType.FLAT, Content.Load<Model>("Models/Terrain Models/flat"));
            terrainModelDictionary.Add(TerrainModelType.PIT1, Content.Load<Model>("Models/Terrain Models/pit1"));
            terrainModelDictionary.Add(TerrainModelType.PIT2, Content.Load<Model>("Models/Terrain Models/pit2"));
        }

        private void SetupTextureDictionary()
        {
            textureDictionary = new Dictionary<TerrainType, AnimatedTexture>();

            textureDictionary.Add(TerrainType.DESERT_1, new AnimatedTexture());
            textureDictionary[TerrainType.DESERT_1].Load("Images/Tile Textures/desert1", Content);
            textureDictionary.Add(TerrainType.DESERT_2, new AnimatedTexture());
            textureDictionary[TerrainType.DESERT_2].Load("Images/Tile Textures/desert2", Content);
            textureDictionary.Add(TerrainType.DESERT_3, new AnimatedTexture());
            textureDictionary[TerrainType.DESERT_3].Load("Images/Tile Textures/desert3", Content);
            textureDictionary.Add(TerrainType.DESERT_4, new AnimatedTexture());
            textureDictionary[TerrainType.DESERT_4].Load("Images/Tile Textures/desert4", Content);
            textureDictionary.Add(TerrainType.DESERT_5, new AnimatedTexture());
            textureDictionary[TerrainType.DESERT_5].Load("Images/Tile Textures/desert5", Content);
            textureDictionary.Add(TerrainType.GRASSLAND_1, new AnimatedTexture());
            textureDictionary[TerrainType.GRASSLAND_1].Load("Images/Tile Textures/grasslands1", Content);
            textureDictionary.Add(TerrainType.GRASSLAND_2, new AnimatedTexture());
            textureDictionary[TerrainType.GRASSLAND_2].Load("Images/Tile Textures/grasslands2", Content);
            textureDictionary.Add(TerrainType.GRASSLAND_3, new AnimatedTexture());
            textureDictionary[TerrainType.GRASSLAND_3].Load("Images/Tile Textures/grasslands3", Content);
            textureDictionary.Add(TerrainType.GRASSLAND_4, new AnimatedTexture());
            textureDictionary[TerrainType.GRASSLAND_4].Load("Images/Tile Textures/grasslands4", Content);
            textureDictionary.Add(TerrainType.GRASSLAND_5, new AnimatedTexture());
            textureDictionary[TerrainType.GRASSLAND_5].Load("Images/Tile Textures/grasslands5", Content);
            textureDictionary.Add(TerrainType.GRASSLAND_6, new AnimatedTexture());
            textureDictionary[TerrainType.GRASSLAND_6].Load("Images/Tile Textures/grasslands6", Content);
            textureDictionary.Add(TerrainType.ICE_1, new AnimatedTexture());
            textureDictionary[TerrainType.ICE_1].Load("Images/Tile Textures/ice1", Content);
            textureDictionary.Add(TerrainType.ICE_2, new AnimatedTexture());
            textureDictionary[TerrainType.ICE_2].Load("Images/Tile Textures/ice2", Content);
            textureDictionary.Add(TerrainType.ICE_3, new AnimatedTexture());
            textureDictionary[TerrainType.ICE_3].Load("Images/Tile Textures/ice3", Content);
            textureDictionary.Add(TerrainType.ICE_4, new AnimatedTexture());
            textureDictionary[TerrainType.ICE_4].Load("Images/Tile Textures/ice4", Content);
            textureDictionary.Add(TerrainType.LAVA_1, new AnimatedTexture(16, 8));
            textureDictionary[TerrainType.LAVA_1].Load("Images/Tile Textures/lava1/lava", Content);
            textureDictionary.Add(TerrainType.LAVA_2, new AnimatedTexture(16, 8));
            textureDictionary[TerrainType.LAVA_2].Load("Images/Tile Textures/lava1/lava", Content);
            textureDictionary.Add(TerrainType.LAVA_ANIMATED, new AnimatedTexture(16, 8));
            textureDictionary[TerrainType.LAVA_ANIMATED].Load("Images/Tile Textures/lava1/lava", Content);
            textureDictionary.Add(TerrainType.PIT_ANIMATED, new AnimatedTexture());
            textureDictionary[TerrainType.PIT_ANIMATED].Load("Images/Tile Textures/pitAnimated", Content);
            textureDictionary.Add(TerrainType.SLIME_ANIMATED, new AnimatedTexture(16, 8));
            textureDictionary[TerrainType.SLIME_ANIMATED].Load("Images/Tile Textures/slimeAnimated/slime", Content);
            textureDictionary.Add(TerrainType.PIT_1, new AnimatedTexture());
            textureDictionary[TerrainType.PIT_1].Load("Images/Tile Textures/pit1", Content);
            textureDictionary.Add(TerrainType.PIT_2, new AnimatedTexture());
            textureDictionary[TerrainType.PIT_2].Load("Images/Tile Textures/pit2", Content);
            textureDictionary.Add(TerrainType.PIT_3, new AnimatedTexture());
            textureDictionary[TerrainType.PIT_3].Load("Images/Tile Textures/pit3", Content);
            textureDictionary.Add(TerrainType.PIT_4, new AnimatedTexture());
            textureDictionary[TerrainType.PIT_4].Load("Images/Tile Textures/pit4", Content);
            textureDictionary.Add(TerrainType.PIT_5, new AnimatedTexture());
            textureDictionary[TerrainType.PIT_5].Load("Images/Tile Textures/pit5", Content);
            textureDictionary.Add(TerrainType.PIT_6, new AnimatedTexture());
            textureDictionary[TerrainType.PIT_6].Load("Images/Tile Textures/pit6", Content);
            textureDictionary.Add(TerrainType.PIT_7, new AnimatedTexture());
            textureDictionary[TerrainType.PIT_7].Load("Images/Tile Textures/pit7", Content);
            textureDictionary.Add(TerrainType.PIT_8, new AnimatedTexture());
            textureDictionary[TerrainType.PIT_8].Load("Images/Tile Textures/pit8", Content);
            textureDictionary.Add(TerrainType.PIT_9, new AnimatedTexture());
            textureDictionary[TerrainType.PIT_9].Load("Images/Tile Textures/pit9", Content);
            textureDictionary.Add(TerrainType.PIT_10, new AnimatedTexture());
            textureDictionary[TerrainType.PIT_10].Load("Images/Tile Textures/pit10", Content);
            textureDictionary.Add(TerrainType.PIT_11, new AnimatedTexture());
            textureDictionary[TerrainType.PIT_11].Load("Images/Tile Textures/pit11", Content);
            textureDictionary.Add(TerrainType.PIT_12, new AnimatedTexture());
            textureDictionary[TerrainType.PIT_12].Load("Images/Tile Textures/pit12", Content);
            textureDictionary.Add(TerrainType.SLIME_1, new AnimatedTexture(16, 8));
            textureDictionary[TerrainType.SLIME_1].Load("Images/Tile Textures/slime1/slime", Content);
            textureDictionary.Add(TerrainType.SLIME_2, new AnimatedTexture(16, 8));
            textureDictionary[TerrainType.SLIME_2].Load("Images/Tile Textures/slime2/slime", Content);
            textureDictionary.Add(TerrainType.SWAMP_1, new AnimatedTexture());
            textureDictionary[TerrainType.SWAMP_1].Load("Images/Tile Textures/swamp1", Content);
            textureDictionary.Add(TerrainType.SWAMP_2, new AnimatedTexture());
            textureDictionary[TerrainType.SWAMP_2].Load("Images/Tile Textures/swamp2", Content);
            textureDictionary.Add(TerrainType.SWAMP_3, new AnimatedTexture());
            textureDictionary[TerrainType.SWAMP_3].Load("Images/Tile Textures/swamp3", Content);
            textureDictionary.Add(TerrainType.SWAMP_4, new AnimatedTexture());
            textureDictionary[TerrainType.SWAMP_4].Load("Images/Tile Textures/swamp4", Content);
            textureDictionary.Add(TerrainType.VOLCANIC_1, new AnimatedTexture());
            textureDictionary[TerrainType.VOLCANIC_1].Load("Images/Tile Textures/volcanic1", Content);
            textureDictionary.Add(TerrainType.VOLCANIC_2, new AnimatedTexture());
            textureDictionary[TerrainType.VOLCANIC_2].Load("Images/Tile Textures/volcanic2", Content);
            textureDictionary.Add(TerrainType.VOLCANIC_3, new AnimatedTexture());
            textureDictionary[TerrainType.VOLCANIC_3].Load("Images/Tile Textures/volcanic3", Content);
            textureDictionary.Add(TerrainType.VOLCANIC_4, new AnimatedTexture());
            textureDictionary[TerrainType.VOLCANIC_4].Load("Images/Tile Textures/volcanic4", Content);
            textureDictionary.Add(TerrainType.VOLCANIC_5, new AnimatedTexture());
            textureDictionary[TerrainType.VOLCANIC_5].Load("Images/Tile Textures/volcanic5", Content);
            textureDictionary.Add(TerrainType.UNDERWATER_1, new AnimatedTexture());
            textureDictionary[TerrainType.UNDERWATER_1].Load("Images/Tile Textures/water1", Content);
            textureDictionary.Add(TerrainType.UNDERWATER_2, new AnimatedTexture());
            textureDictionary[TerrainType.UNDERWATER_2].Load("Images/Tile Textures/water2", Content);
            textureDictionary.Add(TerrainType.UNDERWATER_3, new AnimatedTexture());
            textureDictionary[TerrainType.UNDERWATER_3].Load("Images/Tile Textures/water3", Content);
            textureDictionary.Add(TerrainType.UNDERWATER_4, new AnimatedTexture());
            textureDictionary[TerrainType.UNDERWATER_4].Load("Images/Tile Textures/water4", Content);
            textureDictionary.Add(TerrainType.UNDERWATER_5, new AnimatedTexture());
            textureDictionary[TerrainType.UNDERWATER_5].Load("Images/Tile Textures/water5", Content);
        }

        /// <summary>
        /// Sets up the window according to specified game parameters.  The title
        /// is set, as well as the size of the window.
        /// </summary>
        protected void SetupWindow()
        {
            graphics.PreferredBackBufferWidth = GameParameters.SCREEN_WIDTH;
            graphics.PreferredBackBufferHeight = GameParameters.SCREEN_HEIGHT;
            this.graphics.IsFullScreen = GameParameters.FULL_SCREEN;
            // Port (2026-12): borderless fullscreen instead of exclusive mode. Exclusive mode
            // can be refused by modern Windows (DXGI_ERROR_NOT_CURRENTLY_AVAILABLE) when the
            // window isn't in front at launch; borderless looks the same and alt-tabs cleanly.
            this.graphics.HardwareModeSwitch = false;
            Window.Title = GameParameters.TITLE;
        }

        /// <summary>
        /// Converts between cylindrical coordinates and cartesian coordinates
        /// </summary>
        /// <param name="angle">the angle to the point in radians</param>
        /// <param name="radius">the distance to the point in the xz-plane</param>
        /// <param name="y">the y coordinate of the point</param>
        /// <returns>the point converted to cartesian coordinates</returns>
        protected Vector3 ConvertToCartesian(float angle, float radius, float y)
        {
            return new Vector3(
                (float)(Math.Cos(angle) * radius),
                y,
                (float)(Math.Sin(angle) * radius));
        }

        protected void SetupMenuScene()
        {
            SetupCursor();

            IBackground background = new MultiBackground();

            ((MultiBackground)background).AddBackground(
                new MovingBackground(new Color(125, 125, 200), "Backgrounds/Full2",
                0.5f, SpriteEffects.None));
            ((MultiBackground)background).AddBackground(
                new MovingBackground(new Color(75, 75, 200), "Backgrounds/Full2",
                0.25f, SpriteEffects.None));
            ((MultiBackground)background).AddBackground(
                new MovingBackground(new Color(50, 50, 200), "Backgrounds/Full2",
                0.1f, SpriteEffects.None));
            ((MultiBackground)background).AddBackground(
                new MovingBackground(new Color(40, 40, 200), "Backgrounds/Full2",
                0.05f, SpriteEffects.None));

            background.LoadContent(Content);

            menuScene = new Scene(background, cursor);

            for (int index = 0; index < menuObjects.Length; index++)
            {
                menuObjects[index].Camera = Camera.GetDefaultCamera();
                menuObjects[index].Selectable = true;
                menuScene.AddGameComponent(menuObjects[index]);
            }

            Texture2D quitEnabled = Content.Load<Texture2D>("Images/Game Setup/quit-faded");
            Texture2D quitSelected = Content.Load<Texture2D>("Images/Game Setup/quit-full");

            int buttonWidth = 275;
            int buttonHeight = 80;

            ThreeStateButton quitButton = new ThreeStateButton(
                quitEnabled, quitEnabled, quitSelected, new Rectangle(
                GameParameters.SCREEN_WIDTH - 25 - buttonWidth, GameParameters.SCREEN_HEIGHT - 100, buttonWidth, buttonHeight));
            quitButton.AddActionListener(new ExitActionListener(this));
            menuScene.AddGameComponent(quitButton);

            menuScene.AddGameComponent(title);
        }

        private void SetupCursor()
        {
            cursor = new Cursor.Cursor(mouseIcon, new Vector2(GameParameters.SCREEN_WIDTH / 2, GameParameters.SCREEN_HEIGHT / 2));
#if !XBOX
            cursor.AddController(new Cursor.MouseController(new Point(GameParameters.SCREEN_WIDTH / 2, GameParameters.SCREEN_HEIGHT / 2)));
#endif
            cursor.AddController(new XBoxController(PlayerIndex.One, new Vector2(GameParameters.SCREEN_WIDTH / 2, GameParameters.SCREEN_HEIGHT / 2), 10));
            cursor.AddController(new XBoxController(PlayerIndex.Two, new Vector2(GameParameters.SCREEN_WIDTH / 2, GameParameters.SCREEN_HEIGHT / 2), 10));
            cursor.AddController(new XBoxController(PlayerIndex.Three, new Vector2(GameParameters.SCREEN_WIDTH / 2, GameParameters.SCREEN_HEIGHT / 2), 10));
            cursor.AddController(new XBoxController(PlayerIndex.Four, new Vector2(GameParameters.SCREEN_WIDTH / 2, GameParameters.SCREEN_HEIGHT / 2), 10));
        }

        protected void SetupScenes()
        {
            SceneBuilder sceneBuilder = new SceneBuilder(Content, this);
            SetupMenuScene();
            this.demoScene = sceneBuilder.BuildDemoScene(cursor, levelRenderer);
            this.levelGridScene = sceneBuilder.BuildLevelGridScene(cursor, engine.GetLevelGrid());
            this.playerSetupScene = sceneBuilder.BuildPlayerSetupScene(cursor, monitor);
            this.gameTypeScene = sceneBuilder.BuildGameTypeScene(cursor);
            this.optionsScene = sceneBuilder.BuildOptionsScene(cursor);
            this.creditsScene = sceneBuilder.BuildCreditsScene(cursor);
            this.levelPreviewScene = sceneBuilder.BuildLevelPreviewScene(cursor, levelRenderer);
            levelRenderer.Level = engine.GetLevel();
            this.inGameScene = sceneBuilder.BuildInGameScene(cursor);
        }

        protected void SetupMenuObjects()
        {
            SpriteFont menuFont = Content.Load<SpriteFont>("Fonts/menu");
            float distance = 4;
            menuObjects = new MenuItem[6];

            float angle = -(float)Math.PI / 2;
            menuObjects[0] = new MenuItem(ConvertToCartesian(angle, distance, 0), pyramid,
                new GlowingLabel(
                    "[ Tutorial ]",
                    Vector2.Zero,
                    menuFont));
            menuObjects[0].Texture = Content.Load<Texture2D>("Images/Pyramid Textures/blue");




            angle += (float)(Math.PI * 2 / 5);
            menuObjects[1] = new MenuItem(ConvertToCartesian(angle, distance, 0), pyramid,
                new GlowingLabel(
                    "[ Options ]",
                   Vector2.Zero,
                menuFont));
            menuObjects[1].Texture = Content.Load<Texture2D>("Images/Pyramid Textures/red");
            menuObjects[1].AddActionListener(optionsActionListener);

            angle += (float)(Math.PI * 2 / 5);
            menuObjects[2] = new MenuItem(
                ConvertToCartesian(angle, distance, 0), pyramid,
                new GlowingLabel(
                "[ Demo Mode ]",
                Vector2.Zero,
                menuFont));
            menuObjects[2].Texture = Content.Load<Texture2D>("Images/Pyramid Textures/green");
            menuObjects[2].AddActionListener(demoActionListener);


            angle += (float)(Math.PI * 2 / 5);
            menuObjects[3] = new MenuItem(ConvertToCartesian(angle, distance, 0), pyramid,
                new GlowingLabel(
                "[ Random Level ]",
                Vector2.Zero,
                menuFont));
            menuObjects[3].Texture = Content.Load<Texture2D>("Images/Pyramid Textures/yellow");
            menuObjects[3].AddActionListener(randomLevelActionListener);

            angle += (float)(Math.PI * 2 / 5);
            menuObjects[4] = new MenuItem(ConvertToCartesian(angle, distance, 0), pyramid,
                new GlowingLabel(
                "[ Level Grid ]",
                Vector2.Zero,
                menuFont));
            menuObjects[4].Texture = Content.Load<Texture2D>("Images/Pyramid Textures/purple");
            menuObjects[4].AddActionListener(inGameActionListener);
            menuObjects[4].AddActionListener(playerSetupListener);

            angle += (float)(Math.PI * 2 / 5);
            menuObjects[5] = new MenuItem(new Vector3(0, 0, 0), pyramid);
            menuObjects[5].Texture = Content.Load<Texture2D>("Images/Pyramid Textures/white");
            menuObjects[5].AddActionListener(inGameActionListener);

        }

        /// <summary>
        /// Allows the game to perform any initialization it needs to before starting to run.
        /// This is where it can query for any required services and load any non-graphic
        /// related content.  Calling base.Initialize will enumerate through any components
        /// and initialize them as well.
        /// </summary>
        protected override void Initialize()
        {
            // TODO: Add your initialization logic here
            MyRandom.PrepareDefaultMyRandom();
            Camera.PrepareDefaultCamera(graphics);
            AdvancedConsole.PrePare(Content, graphics);
            base.Initialize();
            VirtualScreen.Initialize(GraphicsDevice, Window); // port: fixed 1040x768 screen, scaled to fit
        }

        // Port: never leave the pointer clipped after the game closes.
        protected override void OnExiting(object sender, ExitingEventArgs args)
        {
            VirtualScreen.ReleaseCursor();
            base.OnExiting(sender, args);
        }

        /// <summary>
        /// LoadContent will be called once per game and is the place to load
        /// all of your content.
        /// </summary>
        protected override void LoadContent()
        {
            ThreadStart threadStarter = delegate
            {
                //Thread.CurrentThread.SetProcessorAffinity(4);
                gameState = GameState.PRE_LOADING;
                LoadInitialContent();
                gameState = GameState.LOADING;
                LoadAllContent();
                gameState = GameState.MAIN_MENU;
            };

            Thread contentThread = new Thread(threadStarter);
            contentThread.IsBackground = true; // port
            contentThread.Start();
        }



        private void LoadInitialContent()
        {
            // Create a new SpriteBatch, which can be used to draw textures.
            spriteBatch = new SpriteBatch(GraphicsDevice);
            loadingImage = Content.Load<Texture2D>("Images/logo");
            loadingFont = Content.Load<SpriteFont>("Fonts/icecaps100");
            loadingFont2 = Content.Load<SpriteFont>("Fonts/arial");
            //<><><>
            title = new CenteredSprite(new Vector2(GameParameters.SCREEN_WIDTH / 2, 100), Content.Load<Texture2D>("Images/title2"));
            loading = new CenteredSprite(new Vector2(GameParameters.SCREEN_WIDTH / 2, 300), Content.Load<Texture2D>("Images/loading2"));

            int totalNumberOfLoadingDots = 13;
            loadingDotInactive = Content.Load<Texture2D>("Images/loading-dot-inactive");
            loadingDotActive = Content.Load<Texture2D>("Images/loading-dot-active");
            loadingDots = new List<LoadingDot>();

            for (int i = 0; i < totalNumberOfLoadingDots; i++)
                loadingDots.Add(new LoadingDot(loadingDotActive, loadingDotInactive, i, totalNumberOfLoadingDots));
        }

        private void LoadAllContent()
        {
            int sleepTime = 00;
            int currentDot = 0;
            text = "logo";
            loadingDots[currentDot++].Active = true;
            Thread.Sleep(sleepTime);
            logo = Content.Load<Texture2D>("Images/logo");
            text = "level grid";
            loadingDots[currentDot++].Active = true;
            Thread.Sleep(sleepTime);
            text = "pyramid model";
            loadingDots[currentDot++].Active = true;
            Thread.Sleep(sleepTime);
            pyramid = Content.Load<Model>("Models/pyramid");
            text = "cursor";
            loadingDots[currentDot++].Active = true;
            Thread.Sleep(sleepTime);
            mouseIcon = Content.Load<Texture2D>("Images/mouse");
            text = "vector converter";
            loadingDots[currentDot++].Active = true;
            Thread.Sleep(sleepTime);
            VectorConverter.PrepareDefaultVectorConverter(graphics);
            text = "setup menu objects";
            loadingDots[currentDot++].Active = true;
            Thread.Sleep(sleepTime);
            SetupMenuObjects();
            text = "terrain model dictionary";
            SetupTerrainModelDictionary();
            text = "texture dictionary";
            loadingDots[currentDot++].Active = true;
            Thread.Sleep(sleepTime);
            SetupTextureDictionary();
            text = "object model dictionary";
            loadingDots[currentDot++].Active = true;
            Thread.Sleep(sleepTime);
            SetupObjectModelDictionary();
            text = "object texture dictionary";
            loadingDots[currentDot++].Active = true;
            SetupObjectTextureDictionary();
            Thread.Sleep(sleepTime);

            text = "seeker model dictionary";
            SetupSeekerModelDictionary();

            text = "seeker model dictionary";
            Dictionary<SeekerType, Model> seekerModelDictionary = SetupSeekerModelDictionary();

            text = "seeker texture dictionary";
            Dictionary<SeekerType, AnimatedTexture> seekerTextureDictionary = SetupSeekerTextureDictionary();


            text = "object effect dictionary";
            loadingDots[currentDot++].Active = true;
            Thread.Sleep(sleepTime);
            SetupObjectEffectDictionary();
            //<><>
            text = "setting up level renderer";
            loadingDots[currentDot++].Active = true;
            Thread.Sleep(500);
            //Model bulletModel = Content.Load<Model>("Models/bullet"); <---- This is loaded up above
            levelRenderer = new LevelRenderer(textureDictionary,
                terrainModelDictionary, objectTextureDictionary,
                objectModelDictionary, objectEffectDictionary,
                seekerModelDictionary, seekerTextureDictionary);
            levelCamera = Camera.BuildCamera();
            levelCamera.CameraController = new PadOrMouseCameraController(PlayerIndex.One); // port: mouse when no controller
            text = "defining models";
            loadingDots[currentDot++].Active = true;
            PlayerShip.SetModel(Content.Load<Model>("Models/ship"));
            PlayerShip.SetTexture(Content.Load<Texture2D>("Images/Pyramid Textures/white"));
            
            text = "initializing engine";
            engine = new ServerEngine(Content);

            text = "setting up controller daemon";
            monitor = new PlayerMonitor();
            monitor.Start();
            
            text = "initializing scenes";
            loadingDots[currentDot++].Active = true;
            Thread.Sleep(sleepTime);
            SetupScenes();
            text = "done";
            levelLoaded = true;

            SetupCameras();
        }

        private Dictionary<SeekerType, AnimatedTexture> SetupSeekerTextureDictionary()
        {
            Dictionary<SeekerType, AnimatedTexture> dictionary = new Dictionary<SeekerType, AnimatedTexture>();

            dictionary.Add(SeekerType.CHAMELEON, new AnimatedTexture());
            dictionary[SeekerType.CHAMELEON].Load("Images/Pyramid Textures/green", Content);

            dictionary.Add(SeekerType.CYANIDE, new AnimatedTexture());
            dictionary[SeekerType.CYANIDE].Load("Images/Pyramid Textures/cyan", Content);

            dictionary.Add(SeekerType.LIMEY, new AnimatedTexture());
            dictionary[SeekerType.LIMEY].Load("Images/Pyramid Textures/lime", Content);

            dictionary.Add(SeekerType.LURKER, new AnimatedTexture());
            dictionary[SeekerType.LURKER].Load("Images/Pyramid Textures/white", Content);

            dictionary.Add(SeekerType.MEANIE, new AnimatedTexture());
            dictionary[SeekerType.MEANIE].Load("Images/Pyramid Textures/orange", Content);

            dictionary.Add(SeekerType.PINKO, new AnimatedTexture());
            dictionary[SeekerType.PINKO].Load("Images/Pyramid Textures/pink", Content);

            dictionary.Add(SeekerType.YELLER, new AnimatedTexture());
            dictionary[SeekerType.YELLER].Load("Images/Pyramid Textures/yellow", Content);

            dictionary.Add(SeekerType.ZOMBIE, new AnimatedTexture());
            dictionary[SeekerType.ZOMBIE].Load("Images/Pyramid Textures/zombie", Content);


            return dictionary;
        }

        private Dictionary<SeekerType, Model> SetupSeekerModelDictionary()
        {
            Dictionary<SeekerType, Model> dictionary = new Dictionary<SeekerType, Model>();

            dictionary.Add(SeekerType.CHAMELEON, Content.Load<Model>("Models/pyramid"));
            dictionary.Add(SeekerType.CYANIDE, Content.Load<Model>("Models/pyramid"));
            dictionary.Add(SeekerType.LIMEY, Content.Load<Model>("Models/pyramid"));
            dictionary.Add(SeekerType.LURKER, Content.Load<Model>("Models/pyramid"));
            dictionary.Add(SeekerType.MEANIE, Content.Load<Model>("Models/pyramid"));
            dictionary.Add(SeekerType.PINKO, Content.Load<Model>("Models/pyramid"));
            dictionary.Add(SeekerType.YELLER, Content.Load<Model>("Models/pyramid"));
            dictionary.Add(SeekerType.ZOMBIE, Content.Load<Model>("Models/pyramid"));

            return dictionary;
        }

        private void SetupCameras()
        {
            int totalPlayers = this.totalPlayers;//engine.GetLevel().PlayerShips.Count;

            player1Camera = Camera.BuildCamera();
            player1Camera.ProjectionMatrix =
                Matrix.CreatePerspectiveFieldOfView(
                    MathHelper.ToRadians(45),
                    ViewportConstants.GetViewport(totalPlayers, 0).AspectRatio,
                    1f,
                    100f);

            player2Camera = Camera.BuildCamera();
            player2Camera.ProjectionMatrix =
                Matrix.CreatePerspectiveFieldOfView(
                    MathHelper.ToRadians(45),
                    ViewportConstants.GetViewport(totalPlayers, 1).AspectRatio,
                    1f,
                    100f);

            player3Camera = Camera.BuildCamera();
            player3Camera.ProjectionMatrix =
                Matrix.CreatePerspectiveFieldOfView(
                    MathHelper.ToRadians(45),
                    ViewportConstants.GetViewport(totalPlayers, 2).AspectRatio,
                    1f,
                    100f);

            player4Camera = Camera.BuildCamera();
            player4Camera.ProjectionMatrix =
                Matrix.CreatePerspectiveFieldOfView(
                    MathHelper.ToRadians(45),
                    ViewportConstants.GetViewport(totalPlayers, 3).AspectRatio,
                    1f,
                    100f);

#if !XBOX
            player1Camera.CameraController = new PadOrMouseCameraController(PlayerIndex.One); // port: mouse when no controller
            player2Camera.CameraController = new MouseCameraController();
            player3Camera.CameraController = new MouseCameraController();
            player4Camera.CameraController = new MouseCameraController();
#else
            player1Camera.CameraController = new XBoxCameraController(PlayerIndex.One);
            player2Camera.CameraController = new XBoxCameraController(PlayerIndex.Two);
            player3Camera.CameraController = new XBoxCameraController(PlayerIndex.Three);
            player4Camera.CameraController = new XBoxCameraController(PlayerIndex.Four);
#endif
        }

        private void SetupObjectEffectDictionary()
        {
            objectEffectDictionary = new Dictionary<ObjectType, Effect>();
            Effect bumpEffect = Content.Load<Effect>("Effects/bump");

            objectEffectDictionary.Add(ObjectType.PLAYER, bumpEffect);
        }

        /// <summary>
        /// UnloadContent will be called once per game and is the place to unload
        /// all content.
        /// </summary>
        protected override void UnloadContent()
        {
            // TODO: Unload any non ContentManager content here
        }

        /// <summary>
        /// Allows the game to run logic such as updating the world,
        /// checking for collisions, gathering input, and playing audio.
        /// </summary>
        /// <param name="gameTime">Provides a snapshot of timing values.</param>
        protected override void Update(GameTime gameTime)
        {
            VirtualScreen.UpdateCursorClip(IsActive); // port: keep the pointer in the game
            elapsedTime += gameTime.ElapsedGameTime;

            if (elapsedTime > TimeSpan.FromSeconds(1))
            {
                elapsedTime -= TimeSpan.FromSeconds(1);
                frameRate = frameCount;
                frameCount = 0;
            }

            if (gameState == GameState.MAIN_MENU)
            {
                menuScene.Update();
            }
            if (gameState == GameState.DEMO_MODE)
            {
                inGameScene.Update();

                if (engine.GetLevel().Status == GameStatus.LOSS)
                    gameState = GameState.MAIN_MENU;
            }
            if (gameState == GameState.IN_GAME)
            {
                inGameScene.Update();

                if (engine.GetLevel().Status == GameStatus.LOSS)
                    gameState = GameState.LEVEL_GRID;

            }
            if (gameState == GameState.LEVEL_GRID)
            {
                levelGridScene.Update();
            }
            if (gameState == GameState.PLAYER_SETUP)
            {
                playerSetupScene.Update();
            }
            if (gameState == GameState.GAME_TYPE_SETUP)
            {
                gameTypeScene.Update();
            }
            if (gameState == GameState.OPTIONS)
            {
                optionsScene.Update();
            }
            if (gameState == GameState.LEVEL_PREVIEW)
                levelPreviewScene.Update();

            if (levelLoaded)
                engine.Update();

            oldKeyboardState = newKeyboardState;
            oldPlayerOneState = newPlayerOneState;
            oldPlayerTwoState = newPlayerTwoState;
            oldPlayerThreeState = newPlayerThreeState;
            oldPlayerFourState = newPlayerFourState;

            newKeyboardState = Keyboard.GetState();
            newPlayerOneState = GamePad.GetState(PlayerIndex.One);
            newPlayerTwoState = GamePad.GetState(PlayerIndex.Two);
            newPlayerThreeState = GamePad.GetState(PlayerIndex.Three);
            newPlayerFourState = GamePad.GetState(PlayerIndex.Four);

            //----------------------------------------------------------
            // Later, move this chunk of code into the Interface class.
            if (Keyboard.GetState().IsKeyDown(Keys.Escape) && oldKeyboardState.IsKeyUp(Keys.Escape) ||
                GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed && oldPlayerOneState.Buttons.Back == ButtonState.Released ||
                GamePad.GetState(PlayerIndex.Two).Buttons.Back == ButtonState.Pressed && oldPlayerTwoState.Buttons.Back == ButtonState.Released ||
                GamePad.GetState(PlayerIndex.Three).Buttons.Back == ButtonState.Pressed && oldPlayerThreeState.Buttons.Back == ButtonState.Released ||
                GamePad.GetState(PlayerIndex.Four).Buttons.Back == ButtonState.Pressed && oldPlayerFourState.Buttons.Back == ButtonState.Released)
            {
                switch (gameState)
                {
                    case GameState.IN_GAME:
                        gameState = GameState.LEVEL_GRID;
                        break;
                    case GameState.LEVEL_GRID:
                    case GameState.PLAYER_SETUP:
                    case GameState.DEMO_MODE:
                        gameState = GameState.MAIN_MENU;
                        break;
                    case GameState.GAME_TYPE_SETUP:
                        gameState = GameState.PLAYER_SETUP;
                        break;
                    default:
                        break;                        
                }
            }
            if (Keyboard.GetState().IsKeyDown(Keys.OemTilde) && cycle)
            {
                cycle = false;
                AdvancedConsole.CycleView();
            }
            if (Keyboard.GetState().IsKeyUp(Keys.OemTilde))
                cycle = true;
            //----------------------------------------------------------

            //if (levelLoaded)
            //    engine.Move(0, new Vector3(x, 0, z));

            //----------------------------------------------------------
            // Added by Jared, this updates the animations of the Level
            if (gameState == GameState.IN_GAME || gameState == GameState.DEMO_MODE)
            {
                foreach (AnimatedTexture texture in textureDictionary.Values)
                {
                    texture.Update();
                }
                foreach (AnimatedTexture texture in objectTextureDictionary.Values)
                {
                    texture.Update();
                }

                levelCamera.Update();
                player1Camera.Update();
                player2Camera.Update();
                player3Camera.Update();
                player4Camera.Update();

                UpdatePlayers(engine);
            }
            //----------------------------------------------------------

            base.Update(gameTime);
        }

        private void UpdatePlayers(ServerEngine engine)
        {
            Camera[] cameras = new Camera[] { player1Camera, player2Camera, player3Camera, player4Camera };
            for (int playerIndex = 0; playerIndex < engine.GetLevel().Players.Count; playerIndex++)
            {
                if (engine.GetLevel().Players[playerIndex].IsFiring)
                    engine.Fire(playerIndex);

                engine.GetLevel().Players[playerIndex].Update();
                float maxSpeed = 0.05f;
                Vector3 motionVector = new Vector3(0, 0, maxSpeed * engine.GetLevel().Players[playerIndex].Speed);
                float angle = engine.GetLevel().Players[playerIndex].Rotation - cameras[playerIndex].CameraController.Theta;
                motionVector = Vector3.Transform(motionVector, Matrix.CreateRotationY(angle));
                engine.Move(playerIndex, motionVector);
                engine.GetLevel().PlayerShips[playerIndex].Angle = angle;
            }
        }

        /// <summary>
        /// This is called when the game should draw itself.
        /// </summary>
        /// <param name="gameTime">Provides a snapshot of timing values.</param>
        protected override void Draw(GameTime gameTime)
        {
            VirtualScreen.BeginFrame(graphics.GraphicsDevice); // port
            if (gameState == GameState.IN_GAME || gameState == GameState.DEMO_MODE)
            {
                AdvancedConsole.WriteLine("FrameRate: " + frameRate);
                frameCount++;
            }

            graphics.GraphicsDevice.Clear(Color.Black);

            switch (gameState)
            {
                case GameState.PRE_LOADING:
                    DrawPreLoading();
                    break;
                case GameState.LOADING:
                    DrawLoading();
                    break;
                case GameState.MAIN_MENU:
                    menuScene.Draw(spriteBatch);
                    break;
                case GameState.IN_GAME:
                    DrawGame();
                    break;
                case GameState.LEVEL_PREVIEW:
                    levelPreviewScene.Draw(spriteBatch);
                    break;
                case GameState.PLAYER_SETUP:
                    playerSetupScene.Draw(spriteBatch);
                    break;
                case GameState.GAME_TYPE_SETUP:
                    gameTypeScene.Draw(spriteBatch);
                    break;
                case GameState.CREDITS:
                    creditsScene.Draw(spriteBatch);
                    break;
                case GameState.DEMO_MODE:
                    DrawGame();
                    break;
                case GameState.OPTIONS:
                    optionsScene.Draw(spriteBatch);
                    break;
                case GameState.LEVEL_GRID:
                    levelGridScene.Draw(spriteBatch);
                    break;
                case GameState.RANDOM_LEVEL:
                    DrawGame();
                    break;
            }
            AdvancedConsole.Draw();
            base.Draw(gameTime);
            VirtualScreen.EndFrame(graphics.GraphicsDevice); // port
        }

        private void DrawPreLoading()
        {
            // Doesn't need to do anything
        }

        private void DrawLoading()
        {
            spriteBatch.Begin(SpriteBlendMode.None, SpriteSortMode.Immediate, SaveStateMode.SaveState);

            spriteBatch.Draw(loadingImage, new Rectangle(0, 0, GameParameters.SCREEN_WIDTH, GameParameters.SCREEN_HEIGHT), Color.White);

            spriteBatch.EndRestore();

            //<><><>
            title.Draw(spriteBatch);
            loading.Draw(spriteBatch);

            spriteBatch.Begin(SpriteBlendMode.AlphaBlend, SpriteSortMode.Immediate, SaveStateMode.SaveState);

            spriteBatch.DrawString(loadingFont2, text, new Vector2(100, 650), Color.White);

            loadingDotFrame += 0.5f;
            if (loadingDotFrame > 30)
                loadingDotFrame = 0;
            foreach (LoadingDot dot in loadingDots)
            {
                dot.Draw(spriteBatch, (int)loadingDotFrame);
            }

            spriteBatch.EndRestore();

        }


#if !XBOX
        Microsoft.Xna.Framework.Input.
        MouseState oldState = VirtualScreen.GetMouseState();
#endif
#if XBOX
        GamePadState oldState = GamePad.GetState(PlayerIndex.One);
#endif

        public void DrawGame()
        {
            int totalPlayers = engine.GetLevel().PlayerShips.Count;
            if (!levelLoaded)
                return;

            if (totalPlayers == 1)
            {
                levelRenderer.Camera = levelCamera;
                levelRenderer.RenderLevel(engine.GetLevel(), 0);
            }
            if (totalPlayers == 2)
            {
                Viewport defaultViewport = graphics.GraphicsDevice.Viewport;

                Viewport viewport = defaultViewport;
                viewport.X = 0;
                viewport.Y = 0;
                viewport.Width = GameParameters.SCREEN_WIDTH;
                viewport.Height = GameParameters.SCREEN_HEIGHT / 2;
                graphics.GraphicsDevice.Viewport = viewport;
                levelRenderer.Camera = player1Camera;
                levelRenderer.RenderLevel(engine.GetLevel(), 0);

                viewport = defaultViewport;
                viewport.X = 0;
                viewport.Y = GameParameters.SCREEN_HEIGHT / 2;
                viewport.Width = GameParameters.SCREEN_WIDTH;
                viewport.Height = GameParameters.SCREEN_HEIGHT / 2;
                graphics.GraphicsDevice.Viewport = viewport;
                levelRenderer.Camera = player2Camera;
                levelRenderer.RenderLevel(engine.GetLevel(), 1);

                graphics.GraphicsDevice.Viewport = defaultViewport;

            }
            if (totalPlayers == 3)
            {
                Viewport defaultViewport = graphics.GraphicsDevice.Viewport;

                Viewport viewport = defaultViewport;
                viewport.X = 0;//GameParameters.SCREEN_WIDTH/4;
                viewport.Y = 0;
                viewport.Width = GameParameters.SCREEN_WIDTH/1;
                viewport.Height = GameParameters.SCREEN_HEIGHT / 2;
                graphics.GraphicsDevice.Viewport = viewport;
                levelRenderer.Camera = player1Camera;
                levelRenderer.RenderLevel(engine.GetLevel(), 0);

                viewport = defaultViewport;
                viewport.X = 0;
                viewport.Y = GameParameters.SCREEN_HEIGHT / 2;
                viewport.Width = GameParameters.SCREEN_WIDTH/2;
                viewport.Height = GameParameters.SCREEN_HEIGHT / 2;
                graphics.GraphicsDevice.Viewport = viewport;
                levelRenderer.Camera = player2Camera;
                levelRenderer.RenderLevel(engine.GetLevel(), 1);

                viewport = defaultViewport;
                viewport.X = GameParameters.SCREEN_WIDTH / 2;;
                viewport.Y = GameParameters.SCREEN_HEIGHT / 2;
                viewport.Width = GameParameters.SCREEN_WIDTH/2;
                viewport.Height = GameParameters.SCREEN_HEIGHT / 2;
                graphics.GraphicsDevice.Viewport = viewport;
                levelRenderer.Camera = player3Camera;
                levelRenderer.RenderLevel(engine.GetLevel(), 2);

                graphics.GraphicsDevice.Viewport = defaultViewport;
            }
            if (totalPlayers == 4)
            {
                Viewport defaultViewport = graphics.GraphicsDevice.Viewport;

                Viewport viewport = defaultViewport;
                viewport.X = 0;
                viewport.Y = 0;
                viewport.Width = GameParameters.SCREEN_WIDTH / 2;
                viewport.Height = GameParameters.SCREEN_HEIGHT / 2;
                graphics.GraphicsDevice.Viewport = viewport;
                levelRenderer.Camera = player1Camera;
                levelRenderer.RenderLevel(engine.GetLevel(), 0);

                viewport = defaultViewport;
                viewport.X = GameParameters.SCREEN_WIDTH / 2; ;
                viewport.Y = 0;
                viewport.Width = GameParameters.SCREEN_WIDTH / 2;
                viewport.Height = GameParameters.SCREEN_HEIGHT / 2;
                graphics.GraphicsDevice.Viewport = viewport;
                levelRenderer.Camera = player2Camera;
                levelRenderer.RenderLevel(engine.GetLevel(), 1);

                viewport = defaultViewport;
                viewport.X = 0 ;
                viewport.Y = GameParameters.SCREEN_HEIGHT / 2;
                viewport.Width = GameParameters.SCREEN_WIDTH / 2;
                viewport.Height = GameParameters.SCREEN_HEIGHT / 2;
                graphics.GraphicsDevice.Viewport = viewport;
                levelRenderer.Camera = player3Camera;
                levelRenderer.RenderLevel(engine.GetLevel(), 2);

                viewport = defaultViewport;
                viewport.X = GameParameters.SCREEN_WIDTH / 2;
                viewport.Y = GameParameters.SCREEN_HEIGHT / 2;
                viewport.Width = GameParameters.SCREEN_WIDTH / 2;
                viewport.Height = GameParameters.SCREEN_HEIGHT / 2;
                graphics.GraphicsDevice.Viewport = viewport;
                levelRenderer.Camera = player4Camera;
                levelRenderer.RenderLevel(engine.GetLevel(), 3);

                graphics.GraphicsDevice.Viewport = defaultViewport;
            }
        }

        internal void PerformExit()
        {
            engine.Stop();
            monitor.Stop();
            this.Exit();
        }
    }

    public class ResetMyGraphics
    {
        private static GraphicsDeviceContainer container;
        public static void PrePare(GraphicsDeviceManager graphicsDeviceManager)
        {
            container = new GraphicsDeviceContainer(graphicsDeviceManager);
        }

        public static void Reset()
        {
            container.Reset();
        }

    }

    class GraphicsDeviceContainer
    {
        private GraphicsDeviceManager graphics;

        public GraphicsDeviceContainer(GraphicsDeviceManager graphicsDeviceManager)
        {
            this.graphics = graphicsDeviceManager;
        }

        public void Reset()
        {
            // XNA 2.0 render states -> XNA 4.0 / MonoGame state objects (port, 2026-12):
            // DepthBufferEnable = true; AlphaBlendEnable = false; AlphaTestEnable = false;
            // sampler 0 AddressU/V = Wrap.
            graphics.GraphicsDevice.DepthStencilState = DepthStencilState.Default;
            graphics.GraphicsDevice.BlendState = BlendState.Opaque;
            graphics.GraphicsDevice.SamplerStates[0] = SamplerState.LinearWrap;
        }
    }
}