using System;
using System.Collections.Generic;
using System.Text;
using IceBreaker.Backgrounds;
using Microsoft.Xna.Framework.Graphics;

namespace IceBreaker
{
    /// <summary>
    /// Used to represent each of the scenes in the game.
    /// </summary>
    public class Scene : IUpdatable, IDrawable
    {
        private List<IUpdatable> updatableItems;
        private List<IDrawable> drawableItems;
        private List<GameComponent> gameComponents;
        private List<ActionInitializer> actionInitializers;
        private IBackground background;
        private Cursor.Cursor cursor;

        public Scene(IBackground background, Cursor.Cursor cursor)
        {
            updatableItems = new List<IUpdatable>();
            drawableItems = new List<IDrawable>();
            gameComponents = new List<GameComponent>();
            actionInitializers = new List<ActionInitializer>();
            this.background = background;
            this.cursor = cursor;
        }

        public Scene(IBackground background)
        {
            updatableItems = new List<IUpdatable>();
            drawableItems = new List<IDrawable>();
            gameComponents = new List<GameComponent>();
            this.background = background;
        }

        public void AddActionInitializer(ActionInitializer initializer)
        {
            actionInitializers.Add(initializer);
        }

        public void AddUpdatableItem(IUpdatable item)
        {
            updatableItems.Add(item);
        }

        public void AddDrawableItem(IDrawable item)
        {
            drawableItems.Add(item);
        }

        public void AddGameComponent(GameComponent component)
        {
            updatableItems.Add(component);
            drawableItems.Add(component);
            gameComponents.Add(component);
        }

        public void Update()
        {
            background.Update();

            foreach (IUpdatable item in updatableItems)
                item.Update();

            if (cursor != null)
            {
                foreach (GameComponent component in gameComponents)
                {
                    if (component.Selectable)
                    {
                        component.Selected = Cursor.IsOver(component);                        
                    }
                    if (cursor.PrimaryButtonPressed)
                    {
                        if (component is ActionInitializer && Cursor.IsOver(component))
                        {
                            ((ActionInitializer)component).PerformClick(cursor.Location);
                        }
                    }
                    else
                    {
                        if (component is ActionInitializer && Cursor.IsOver(component))
                        {
                            ((ActionInitializer)component).MouseOver(cursor.Location);
                        }
                    }
                }

                foreach (ActionInitializer initializer in actionInitializers)
                {
                    
                    if (initializer is GameComponent)
                    {
                        
                        if (((GameComponent)initializer).Selectable)
                        {
                            ((GameComponent)initializer).Selected = Cursor.IsOver((GameComponent)initializer);
                        }
                        if (cursor.PrimaryButtonPressed)
                        {
                            if (cursor.IsOver((GameComponent)initializer))
                            {
                                initializer.PerformClick(cursor.Location);
                            }
                        }
                    }
                    
                   // if (cursor.PrimaryButtonPressed)
                    //{
                    //    if (component is ActionInitializer && Cursor.IsOver(component))
                     ////   {
                     //       ((ActionInitializer)component).PerformClick(cursor.Location);
                    //    }
                    //}
                    //else
                    //{
                    //    if (component is ActionInitializer && Cursor.IsOver(component))
                    //    {
                    //        ((ActionInitializer)component).MouseOver(cursor.Location);
                   //     }
                   // }
                }

                cursor.Update();
            }
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            background.Draw(spriteBatch);
            
            foreach (IDrawable item in drawableItems)
                item.Draw(spriteBatch);
            
            if(cursor != null)
                cursor.Draw(spriteBatch);
        }

        public IBackground Background
        {
            get
            {
                return background;
            }
            set
            {
                background = value;
            }
        }

        public Cursor.Cursor Cursor
        {
            get
            {
                return cursor;
            }
            set
            {
                cursor = value;
            }
        }
    }
}
