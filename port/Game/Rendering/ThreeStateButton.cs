using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;

namespace IceBreaker.Rendering
{
    public enum MenuButtonState
    {
        SELECTED,   // The state if the button is selected (and enabled)
        ENABLED,    // The state if the button is not selected, but enabled
        DISABLED    // The state if the button is not even enabled
    }

    public class ThreeStateButton : GameComponent2D, ActionInitializer
    {
        /// <summary>
        /// The current state of the button
        /// </summary>
        private MenuButtonState state;

        /// <summary>
        /// The texture to draw if the button is disabled
        /// </summary>
        private Texture2D disabled;

        /// <summary>
        /// The texture to draw if the button is enabled but not selected
        /// </summary>
        private Texture2D enabled;

        /// <summary>
        /// The texture to draw if the button is enabled and selected
        /// </summary>
        private Texture2D selected;

        /// <summary>
        /// The location that the button is drawn to
        /// </summary>
        private Rectangle location;

        /// <summary>
        /// The list of all action listeners subscribed to this button
        /// </summary>
        private List<ActionListener> listeners = new List<ActionListener>();

        public ThreeStateButton(Texture2D disabled, Texture2D enabled, Texture2D selected, Rectangle location)
        {
            this.Selectable = true;

            state = MenuButtonState.ENABLED;

            this.disabled = disabled;
            this.enabled = enabled;
            this.selected = selected;
            this.location = location;
        }

        /// <summary>
        /// gets or sets the current button state
        /// </summary>
        public MenuButtonState State
        {
            get
            {
                return state;
            }
            set
            {
                state = value;
            }
        }

        public override Rectangle BoundingRectangle
        {
            get 
            {
                return location;
            }
        }

        // See IUpdatable::Update()
        public override void Update()
        {
            if (state != MenuButtonState.DISABLED)
            {
                state = MenuButtonState.ENABLED;
            }
        }

        // See IDrawable::Draw(SpriteBatch spriteBatch)
        public override void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Begin(SpriteBlendMode.AlphaBlend, SpriteSortMode.Immediate, SaveStateMode.SaveState);

            switch (state)
            {
                case MenuButtonState.ENABLED:
                    spriteBatch.Draw(enabled, location, Color.White);
                    break;
                case MenuButtonState.DISABLED:
                    spriteBatch.Draw(disabled, location, Color.White);
                    break;
                case MenuButtonState.SELECTED:
                    spriteBatch.Draw(selected, location, Color.White);
                    break;
                default:
                    break;
            }

            spriteBatch.EndRestore();
        }

        #region ActionInitializer Members

        public void AddActionListener(ActionListener listener)
        {
            listeners.Add(listener);
        }

        public void MouseOver(Point location)
        {
            if (state != MenuButtonState.DISABLED)
            {
                state = MenuButtonState.SELECTED;
            }
        }

        public void PerformClick(Point location)
        {
            if (state != MenuButtonState.DISABLED)
            {
                foreach (ActionListener listener in listeners)
                {
                    listener.ActionPerformed();
                }
            }
        }

        #endregion
    }
}
