using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Xna.Framework.Content;
using IceBreaker.Backgrounds;
using Microsoft.Xna.Framework.Graphics;
using IceBreaker.Rendering;
using Microsoft.Xna.Framework;
using IceBreaker.ActionListeners;
using IceBreaker.PlayerInformation;
using LevelGridLibrary;
using IceBreaker.Rendering.LevelRendering;
using IceBreaker.CameraController;
using IceBreaker.PlayerInput;

namespace IceBreaker.Initialization
{
    /// <summary>
    /// This class creates each of the different scenes that are floating around in the game
    /// </summary>
    public class SceneBuilder
    {
        ContentManager Content;
        SpriteFont defaultFont;
        IceBreaker mainGame;

        public SceneBuilder(ContentManager Content, IceBreaker mainGame)
        {
            this.Content = Content;
            defaultFont = Content.Load<SpriteFont>("Fonts/menu");
            this.mainGame = mainGame;
        }

        public Scene BuildDemoScene(Cursor.Cursor cursor, LevelRenderer levelRenderer)
        {
            Color[] colors = new Color[] { 
                new Color(255, 40, 40), 
                new Color(200, 30, 30), 
                new Color(150, 20, 20), 
                new Color(100, 10, 10) };

            IBackground background = GenerateDefaultBackground(colors);

            Scene demoScene = new Scene(background, cursor);

            levelRenderer.Camera = Camera.BuildCamera();
            levelRenderer.Camera.CameraController = new RobotCameraController();
            demoScene.AddGameComponent(levelRenderer);

            return demoScene;
        }

        public Scene BuildPlayerSetupScene(Cursor.Cursor cursor, PlayerMonitor monitor)
        {
            Color[] colors = new Color[] { 
                new Color(150, 20, 200), 
                new Color(100, 15, 150), 
                new Color(50, 10, 100), 
                new Color(25, 5, 50) };

            IBackground background = GenerateDefaultBackground(colors);

            Scene playerSetupScene = new Scene(background, cursor);

            int buttonWidth = 600;
            int buttonHeight = 145;
            int buttonSpacing = 20;

            // 1 Player Button
            Texture2D onePlayerDisabled = Content.Load<Texture2D>("Images/Game Setup/1Player-disabled");
            Texture2D onePlayerEnabled = Content.Load<Texture2D>("Images/Game Setup/1Player-faded");
            Texture2D onePlayerSelected = Content.Load<Texture2D>("Images/Game Setup/1Player-full");
            Rectangle onePlayerLocation = new Rectangle(
                (GameParameters.SCREEN_WIDTH - buttonWidth) / 2, 
                buttonSpacing, buttonWidth, buttonHeight);

            ThreeStateButton onePlayerButton = new ThreeStateButton(
                onePlayerDisabled, onePlayerEnabled, onePlayerSelected, onePlayerLocation);
            playerSetupScene.AddGameComponent(onePlayerButton);
            onePlayerButton.AddActionListener(new PlayerCountChangedListener(mainGame, 1, GameState.LEVEL_GRID));


            // 2 Player Button
            Texture2D twoPlayerDisabled = Content.Load<Texture2D>("Images/Game Setup/2Player-disabled");
            Texture2D twoPlayerEnabled = Content.Load<Texture2D>("Images/Game Setup/2Player-faded");
            Texture2D twoPlayerSelected = Content.Load<Texture2D>("Images/Game Setup/2Player-full");
            Rectangle twoPlayerLocation = new Rectangle(
                (GameParameters.SCREEN_WIDTH - buttonWidth) / 2,
                buttonSpacing + 1 * (buttonSpacing + buttonHeight), buttonWidth, buttonHeight);

            ThreeStateButton twoPlayerButton = new ThreeStateButton(
                twoPlayerDisabled, twoPlayerEnabled, twoPlayerSelected, twoPlayerLocation);
            playerSetupScene.AddGameComponent(twoPlayerButton);
            twoPlayerButton.AddActionListener(new PlayerCountChangedListener(mainGame, 2, GameState.GAME_TYPE_SETUP));

            // 3 Player Button
            Texture2D threePlayerDisabled = Content.Load<Texture2D>("Images/Game Setup/3Player-disabled");
            Texture2D threePlayerEnabled = Content.Load<Texture2D>("Images/Game Setup/3Player-faded");
            Texture2D threePlayerSelected = Content.Load<Texture2D>("Images/Game Setup/3Player-full");
            Rectangle threePlayerLocation = new Rectangle(
                (GameParameters.SCREEN_WIDTH - buttonWidth) / 2,
                buttonSpacing + 2 * (buttonSpacing + buttonHeight), buttonWidth, buttonHeight);

            ThreeStateButton threePlayerButton = new ThreeStateButton(
                threePlayerDisabled, threePlayerEnabled, threePlayerSelected, threePlayerLocation);
            playerSetupScene.AddGameComponent(threePlayerButton);
            threePlayerButton.AddActionListener(new PlayerCountChangedListener(mainGame, 3, GameState.GAME_TYPE_SETUP));

            // 4 Player Button
            Texture2D fourPlayerDisabled = Content.Load<Texture2D>("Images/Game Setup/4Player-disabled");
            Texture2D fourPlayerEnabled = Content.Load<Texture2D>("Images/Game Setup/4Player-faded");
            Texture2D fourPlayerSelected = Content.Load<Texture2D>("Images/Game Setup/4Player-full");
            Rectangle fourPlayerLocation = new Rectangle(
                (GameParameters.SCREEN_WIDTH - buttonWidth) / 2,
                buttonSpacing + 3 * (buttonSpacing + buttonHeight), buttonWidth, buttonHeight);

            ThreeStateButton fourPlayerButton = new ThreeStateButton(
                fourPlayerDisabled, fourPlayerEnabled, fourPlayerSelected, fourPlayerLocation);
            playerSetupScene.AddGameComponent(fourPlayerButton);
            fourPlayerButton.AddActionListener(new PlayerCountChangedListener(mainGame, 4, GameState.GAME_TYPE_SETUP));

            new PlayerSetupListener(
                monitor, 
                onePlayerButton, 
                twoPlayerButton, 
                threePlayerButton, 
                fourPlayerButton);

            Texture2D backEnabled = Content.Load<Texture2D>("Images/Game Setup/quit-faded");
            Texture2D backSelected = Content.Load<Texture2D>("Images/Game Setup/quit-full");

            int buttonWidth2 = 275;
            int buttonHeight2 = 80;

            ThreeStateButton backButton = new ThreeStateButton(
                backEnabled, backEnabled, backSelected, new Rectangle(
                25, GameParameters.SCREEN_HEIGHT - 100, buttonWidth2, buttonHeight2));
            backButton.AddActionListener(new MainMenuActionListener(mainGame));
            playerSetupScene.AddGameComponent(backButton);


            return playerSetupScene;
        }

        public Scene BuildGameTypeScene(Cursor.Cursor cursor)
        {
            Color[] colors = new Color[] { 
                new Color(150, 20, 200), 
                new Color(100, 15, 150), 
                new Color(50, 10, 100), 
                new Color(25, 5, 50) };

            IBackground background = GenerateDefaultBackground(colors);

            Scene playerSetupScene = new Scene(background, cursor);

            int buttonWidth = 600;
            int buttonHeight = 145;
            int buttonSpacing = 35;

            // Cooperative
            Texture2D cooperativeDisabled = Content.Load<Texture2D>("Images/Game Setup/cooperative-disabled");
            Texture2D cooperativeEnabled = Content.Load<Texture2D>("Images/Game Setup/cooperative-faded");
            Texture2D cooperativeSelected = Content.Load<Texture2D>("Images/Game Setup/cooperative-full");
            Rectangle cooperativeLocation = new Rectangle(
                (GameParameters.SCREEN_WIDTH - buttonWidth) / 2,
                GameParameters.SCREEN_HEIGHT / 2 - buttonHeight - buttonSpacing / 2, buttonWidth, buttonHeight);

            ThreeStateButton cooperativeButton = new ThreeStateButton(
                cooperativeDisabled, cooperativeEnabled, cooperativeSelected, cooperativeLocation);
            playerSetupScene.AddGameComponent(cooperativeButton);
            cooperativeButton.AddActionListener(
                new GameTypeChangedListener(mainGame, GameType.COOPERATIVE, GameState.LEVEL_GRID));


            // Competitive
            Texture2D competitiveDisabled = Content.Load<Texture2D>("Images/Game Setup/competitive-disabled");
            Texture2D competitiveEnabled = Content.Load<Texture2D>("Images/Game Setup/competitive-faded");
            Texture2D competitiveSelected = Content.Load<Texture2D>("Images/Game Setup/competitive-full");
            Rectangle competitiveLocation = new Rectangle(
                (GameParameters.SCREEN_WIDTH - buttonWidth) / 2,
                GameParameters.SCREEN_HEIGHT / 2 + buttonSpacing / 2, buttonWidth, buttonHeight);

            ThreeStateButton competitiveButton = new ThreeStateButton(
                competitiveDisabled, competitiveEnabled, competitiveSelected, competitiveLocation);
            playerSetupScene.AddGameComponent(competitiveButton);
            competitiveButton.AddActionListener(
                new GameTypeChangedListener(mainGame, GameType.COMPETITIVE, GameState.LEVEL_GRID));

            Texture2D backEnabled = Content.Load<Texture2D>("Images/Game Setup/quit-faded");
            Texture2D backSelected = Content.Load<Texture2D>("Images/Game Setup/quit-full");

            int buttonWidth2 = 275;
            int buttonHeight2 = 80;

            ThreeStateButton backButton = new ThreeStateButton(
                backEnabled, backEnabled, backSelected, new Rectangle(
                25, GameParameters.SCREEN_HEIGHT - 100, buttonWidth2, buttonHeight2));
            backButton.AddActionListener(new PlayerSetupActionListener(mainGame));
            playerSetupScene.AddGameComponent(backButton);

            return playerSetupScene;
        }

        public Scene BuildLevelGridScene(Cursor.Cursor cursor, LevelGrid levelGrid)
        {
            Color[] colors = new Color[] { 
                new Color(150, 20, 200), 
                new Color(100, 15, 150), 
                new Color(50, 10, 100), 
                new Color(25, 5, 50) };

            IBackground background = GenerateDefaultBackground(colors);

            Scene levelGridScene = new Scene(background, cursor);

            Texture2D cellTexture = Content.Load<Texture2D>("Images/LevelGridCell");
            Texture2D cellOutline = Content.Load<Texture2D>("Images/LevelGridOutline");
            Texture2D selected = Content.Load<Texture2D>("Images/LevelGridSelected");
            SpriteFont font = Content.Load<SpriteFont>("Fonts/levelgrid");
            LevelGridRenderer levelGridRenderer = new LevelGridRenderer(new Point(100, 100), 50, 40, 40, 
                cellTexture, cellOutline, selected, new PlayerLevelData(), levelGrid, font);
            levelGridRenderer.AddActionListener(new LevelSelectedActionListener(mainGame, levelGridRenderer));
            levelGridScene.AddGameComponent(levelGridRenderer);

            BottomMenu bottomMenu = new BottomMenu(Content,
                new MenuOptions[3] { MenuOptions.MAIN_MENU, MenuOptions.OPTIONS, MenuOptions.SAVE_LOAD },
                new ActionListener[3] { new MainMenuActionListener(mainGame), new OptionsActionListener(mainGame), new LevelGridActionListener(mainGame) });

            foreach (FancyMenuItem item in bottomMenu.GetMenuItems())
            {
                levelGridScene.AddActionInitializer(item);
            }

            levelGridScene.AddGameComponent(bottomMenu);

            return levelGridScene;
        }

        public Scene BuildOptionsScene(Cursor.Cursor cursor)
        {
            Color[] colors = new Color[] { 
                new Color(40, 40, 255), 
                new Color(30, 30, 200), 
                new Color(20, 20, 150), 
                new Color(10, 10, 100) };

            IBackground background = GenerateDefaultBackground(colors);

            Scene optionsScene = new Scene(background, cursor);

            BottomMenu bottomMenu = new BottomMenu(Content,
                    new MenuOptions[3] { MenuOptions.MAIN_MENU, MenuOptions.EXIT, MenuOptions.LEVEL_GRID },
                    new ActionListener[3] { new MainMenuActionListener(mainGame), new OptionsActionListener(mainGame), new LevelGridActionListener(mainGame) });

            foreach (FancyMenuItem item in bottomMenu.GetMenuItems())
            {
                optionsScene.AddActionInitializer(item);
            }

            optionsScene.AddGameComponent(bottomMenu);

            return optionsScene;
        }

        public Scene BuildLevelPreviewScene(Cursor.Cursor cursor, LevelRenderer levelRenderer)
        {
            Color[] colors = new Color[] { 
                new Color(255, 40, 40), 
                new Color(200, 30, 30), 
                new Color(150, 20, 20), 
                new Color(100, 10, 10) };

            IBackground background = GenerateDefaultBackground(colors);

            Scene levelPreviewScene = new Scene(background, cursor);

            levelRenderer.Camera = Camera.BuildCamera();
            levelRenderer.Camera.CameraController = new RobotCameraController();
            levelPreviewScene.AddGameComponent(levelRenderer);

            BottomMenu bottomMenu = new BottomMenu(Content,
                        new MenuOptions[3] { MenuOptions.MAIN_MENU, MenuOptions.OPTIONS, MenuOptions.LEVEL_GRID },
                        new ActionListener[3] { new MainMenuActionListener(mainGame), new OptionsActionListener(mainGame), new LevelGridActionListener(mainGame) });

            foreach (FancyMenuItem item in bottomMenu.GetMenuItems())
            {
                levelPreviewScene.AddActionInitializer(item);
            }

            levelPreviewScene.AddGameComponent(bottomMenu);

            Texture2D playEnabled = Content.Load<Texture2D>("Images/Game Setup/play-faded");
            Texture2D playSelected = Content.Load<Texture2D>("Images/Game Setup/play-full");

            int buttonWidth = 275;
            int buttonHeight = 80;

            ThreeStateButton playButton = new ThreeStateButton(
                playEnabled, playEnabled, playSelected, new Rectangle(
                (GameParameters.SCREEN_WIDTH - buttonWidth) / 2, GameParameters.SCREEN_HEIGHT - 200, buttonWidth, buttonHeight));
            playButton.AddActionListener(new InGameActionListener(mainGame));
            levelPreviewScene.AddGameComponent(playButton);

            return levelPreviewScene;
        }

        /// <summary>
        /// Creates the credits scene... which isn't even really used yet
        /// </summary>
        /// <param name="cursor"></param>
        /// <returns></returns>
        public Scene BuildCreditsScene(Cursor.Cursor cursor)
        {
            Color[] colors = new Color[] { 
                new Color(0, 255, 0), 
                new Color(0, 200, 0), 
                new Color(0, 150, 0), 
                new Color(0, 100, 0) };

            IBackground background = GenerateDefaultBackground(colors);

            Scene creditsScene = new Scene(background, cursor);
            creditsScene.AddDrawableItem(new GlowingLabel("credits", new Vector2(100, 100), defaultFont));

            SelectableText backButton = new SelectableText("back", new Vector2(400, 400), defaultFont);
            backButton.AddActionListener(new MainMenuActionListener(mainGame));
            creditsScene.AddGameComponent(backButton);

            return creditsScene;
        }

        public Scene BuildInGameScene(Cursor.Cursor cursor)
        {
            Color[] colors = new Color[] { 
                new Color(0, 255, 0), 
                new Color(0, 200, 0), 
                new Color(0, 150, 0), 
                new Color(0, 100, 0) };

            IBackground background = GenerateDefaultBackground(colors);

            Scene inGameScene = new Scene(background, cursor);
            inGameScene.AddDrawableItem(new GlowingLabel("in game", new Vector2(100, 100), defaultFont));

            SelectableText backButton = new SelectableText("back", new Vector2(400, 400), defaultFont);
            backButton.AddActionListener(new MainMenuActionListener(mainGame));
            inGameScene.AddGameComponent(backButton);

            return inGameScene;
        }
        
        private IBackground GenerateDefaultBackground(Color[] colors)
        {
            IBackground background = new MultiBackground();

            ((MultiBackground)background).AddBackground(
                new MovingBackground(colors[0], "Backgrounds/Full2",
                0.5f, SpriteEffects.None));
            ((MultiBackground)background).AddBackground(
                new MovingBackground(colors[1], "Backgrounds/Full2",
                0.2f, SpriteEffects.None));
            ((MultiBackground)background).AddBackground(
                new MovingBackground(colors[2], "Backgrounds/Full2",
                0.1f, SpriteEffects.None));
            ((MultiBackground)background).AddBackground(
                new MovingBackground(colors[3], "Backgrounds/Full2",
                1f, SpriteEffects.None));

            background.LoadContent(Content);
            return background;
        }
    }
        
}
