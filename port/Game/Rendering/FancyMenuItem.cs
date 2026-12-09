using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;

namespace IceBreaker.Rendering
{
    public class FancyMenuItem : GameComponent2D, ActionInitializer
    {
        private Texture2D inactiveTexture;
        private Texture2D activeTexture;
        private String text;
        private SpriteFont font;
        private ParticleEngine engine;
        private Vector2 location;
        private Rectangle buttonRectangle;
        private List<ActionListener> listeners = new List<ActionListener>();

        public FancyMenuItem(Vector2 location, 
            Texture2D inactiveTexture, 
            Texture2D activeTexture, 
            Texture2D particleTexture, 
            String text, 
            SpriteFont font, 
            Color color)
        {
            this.Selectable = true;
            this.location = location;
            this.inactiveTexture = inactiveTexture;
            this.activeTexture = activeTexture;
            this.text = text;
            this.font = font;
            int size = 50;
            this.buttonRectangle = new Rectangle((int)location.X - 25, (int)location.Y - 25, size, size);

            engine = new ParticleEngine(location, color, particleTexture);
        }

        public override Microsoft.Xna.Framework.Rectangle BoundingRectangle
        {
            get 
            {
                return buttonRectangle;
            }
        }

        public override void Update()
        {
            if (this.Selected)
                engine.Start();
            else
                engine.Stop();

            engine.Update();
        }

        public override void Draw(Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch)
        {
            engine.Draw(spriteBatch);
            
            spriteBatch.Begin(SpriteBlendMode.AlphaBlend, SpriteSortMode.Immediate, SaveStateMode.SaveState);
            if (this.Selected)
                spriteBatch.Draw(activeTexture, buttonRectangle, Color.White);
            else
                spriteBatch.Draw(inactiveTexture, buttonRectangle, Color.White);

            spriteBatch.DrawString(font, text, this.location + new Vector2(30, -15), Color.White);
            spriteBatch.EndRestore();

        }

        #region ActionInitializer Members

        public void AddActionListener(ActionListener listener)
        {
            listeners.Add(listener);
        }

        public void MouseOver(Point location)
        {
            this.Selected = true;
        }

        public void PerformClick(Point location)
        {
            foreach (ActionListener listener in listeners)
                listener.ActionPerformed();
        }

        #endregion
    }
}
