using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace IceBreaker.Rendering
{
    public class BottomMenu : GameComponent2D
    {
        CenteredSprite backdrop;
        FancyMenuItem[] menuItems;
        private Vector2[] locations = new Vector2[] { new Vector2(-300, -5), new Vector2(-100, 10), new Vector2(150, -5) };

        public BottomMenu(ContentManager Content, MenuOptions[] menuOptions, ActionListener[] listeners)
        {
            backdrop = new CenteredSprite(
                new Vector2(GameParameters.SCREEN_WIDTH / 2,
                GameParameters.SCREEN_HEIGHT - 75),
                Content.Load<Texture2D>("Images/bottom-menu"));

            
            
            Texture2D particleTexture = Content.Load<Texture2D>("Images/particle");
            SpriteFont font = Content.Load<SpriteFont>("Fonts/levelgrid");

            menuItems = new FancyMenuItem[3];

            for (int index = 0; index < menuItems.Length; index++)
            {
                menuItems[index] = new FancyMenuItem(
                    locations[index] + new Vector2(GameParameters.SCREEN_WIDTH / 2, GameParameters.SCREEN_HEIGHT - 75),
                    GetInactiveTexture(menuOptions[index], Content),
                    GetActiveTexture(menuOptions[index], Content),
                    particleTexture,
                    GetText(menuOptions[index], Content),
                    font,
                    GetColor(menuOptions[index]));

                menuItems[index].AddActionListener(listeners[index]);
            }
        }

        public FancyMenuItem[] GetMenuItems()
        {
            return menuItems;
        }

        private Color GetColor(MenuOptions menuOptions)
        {
            switch (menuOptions)
            {
                case MenuOptions.EXIT:
                    return new Color(255, 25, 25);
                case MenuOptions.LEVEL_GRID:
                    return new Color(255, 255, 10);
                case MenuOptions.LEVEL_INFO:
                    return new Color(255, 100, 100);
                case MenuOptions.MAIN_MENU:
                    return new Color(10, 10, 255);
                case MenuOptions.OPTIONS:
                    return new Color(10, 127, 10);
                case MenuOptions.PLAY:
                    return new Color(255, 125, 10);
                case MenuOptions.PLAY_AGAIN:
                    return new Color(255, 125, 10);
                case MenuOptions.PLAY_NEXT:
                    return new Color(255, 125, 10);
                case MenuOptions.SAVE_LOAD:
                    return new Color(200, 10, 255);
                default:
                    return new Color(200, 200, 200);
            }
        }

        private string GetText(MenuOptions menuOptions, ContentManager Content)
        {
            switch (menuOptions)
            {
                case MenuOptions.EXIT:
                    return "Exit";
                case MenuOptions.LEVEL_GRID:
                    return "Level Grid";
                case MenuOptions.LEVEL_INFO:
                    return "Level Info";
                case MenuOptions.MAIN_MENU:
                    return  "Main Menu";
                case MenuOptions.OPTIONS:
                    return "Options";
                case MenuOptions.PLAY:
                    return "Play";
                case MenuOptions.PLAY_AGAIN:
                    return "Play Again";
                case MenuOptions.PLAY_NEXT:
                    return "Play Next";
                case MenuOptions.SAVE_LOAD:
                    return "Load/Save";
                default:
                    return "Cheesy Monkey";// This shouldn't ever get called.
            }
        }

        private Texture2D GetActiveTexture(MenuOptions menuOptions, ContentManager Content)
        {
            switch (menuOptions)
            {
                case MenuOptions.EXIT:
                    return Content.Load<Texture2D>("Images/Menu/transparent");
                case MenuOptions.LEVEL_GRID:
                    return Content.Load<Texture2D>("Images/Menu/transparent");
                case MenuOptions.LEVEL_INFO:
                    return Content.Load<Texture2D>("Images/Menu/transparent");
                case MenuOptions.MAIN_MENU:
                    return Content.Load<Texture2D>("Images/Menu/transparent");
                case MenuOptions.OPTIONS:
                    return Content.Load<Texture2D>("Images/Menu/transparent");
                case MenuOptions.PLAY:
                    return Content.Load<Texture2D>("Images/Menu/transparent");
                case MenuOptions.PLAY_AGAIN:
                    return Content.Load<Texture2D>("Images/Menu/transparent");
                case MenuOptions.PLAY_NEXT:
                    return Content.Load<Texture2D>("Images/Menu/transparent");
                case MenuOptions.SAVE_LOAD:
                    return Content.Load<Texture2D>("Images/Menu/transparent");
                default:
                    return null;// This shouldn't ever get called.
            }
        }

        private Texture2D GetInactiveTexture(MenuOptions menuOptions, ContentManager Content)
        {
            switch (menuOptions)
            {
                case MenuOptions.EXIT:
                    return Content.Load<Texture2D>("Images/Menu/red");
                case MenuOptions.LEVEL_GRID:
                    return Content.Load<Texture2D>("Images/Menu/yellow");
                case MenuOptions.LEVEL_INFO:
                    return Content.Load<Texture2D>("Images/Menu/red");
                case MenuOptions.MAIN_MENU:
                    return Content.Load<Texture2D>("Images/Menu/blue");
                case MenuOptions.OPTIONS:
                    return Content.Load<Texture2D>("Images/Menu/green");
                case MenuOptions.PLAY:
                    return Content.Load<Texture2D>("Images/Menu/orange");
                case MenuOptions.PLAY_AGAIN:
                    return Content.Load<Texture2D>("Images/Menu/orange");
                case MenuOptions.PLAY_NEXT:
                    return Content.Load<Texture2D>("Images/Menu/orange");
                case MenuOptions.SAVE_LOAD:
                    return Content.Load<Texture2D>("Images/Menu/purple");
                default:
                    return null;// This shouldn't ever get called.
            }
        }

        public override Microsoft.Xna.Framework.Rectangle BoundingRectangle
        {
            get 
            {
                return backdrop.BoundingRectangle;
            }
        }

        public override void Update()
        {
            foreach (FancyMenuItem item in menuItems)
                item.Update();
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            backdrop.Draw(spriteBatch);

            foreach (FancyMenuItem item in menuItems)
                item.Draw(spriteBatch);
        }

    }
}
